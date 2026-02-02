using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.FileService;
using Application.Services.Service.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Service
{
    public class ServicesService : IServicesService
    {
        private readonly IGenericRepository<Domain.Entittes.Service> _serviceRepo;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileService _fileService;
        public ServicesService(IGenericRepository<Domain.Entittes.Service> serviceRepo, ICurrentUserService currentUserService, IFileService fileService)
        {
            _serviceRepo = serviceRepo;
            _currentUserService = currentUserService;
            _fileService = fileService;
        }

        public async Task CreateService(SaveServiceRequest request)
        {
            var service = new Domain.Entittes.Service
            {
                Name = request.Name,
                ServiceProviderId = _currentUserService.ServiceProviderId.Value,
                Duration = request.Duration,
                Price = request.Price,
                Description = request.Description,
                Image = await _fileService.SaveFileAsync(request.Image, "Services")
            };

            await _serviceRepo.InsertAsync(service);
            await _serviceRepo.SaveChangesAsync();
        }

        public async Task DeleteService(int id)
        {
            var service = await _serviceRepo.GetByIdAsync(id);

            if (service == null)
            {
                throw new Exception("Service not exist");
            }

            _fileService.DeleteFile(service.Image);
            _serviceRepo.Delete(service);
            await _serviceRepo.SaveChangesAsync();
        }

        public async Task<PaginationResponse<GetServicesResponse>> GetMyServices(PaginationRequest request)
        {
            var serviceProviderId = _currentUserService.ServiceProviderId.Value;

            var qurey = _serviceRepo.GetAll().OrderByDescending(x => x.Id)
                .Where(x => x.ServiceProviderId == serviceProviderId);

            var count = await qurey.CountAsync();

            var result = await qurey
                .Skip(request.PageSize * request.PageIndex)
                .Take(request.PageSize)
                .Select(x => new GetServicesResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Duration = x.Duration,
                    Price = x.Price,
                    Image = x.Image
                }).ToListAsync();

            return new PaginationResponse<GetServicesResponse>
            {
                Items = result,
                Count = count
            };
        }

        public async Task<PaginationResponse<GetServicesResponse>> GetAllServices(GetServicesRequest request)
        {
            var qurey = _serviceRepo.GetAll()
                .Include(x => x.ServiceProvider)
                .ThenInclude(x => x.User).AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                qurey = qurey.Where(x => x.Name.Contains(request.SearchTerm) || x.Description.Contains(request.SearchTerm));
            }

            var count = await qurey.CountAsync();

            var result = await qurey.OrderByDescending(x => x.Id)
                .Skip(request.PageSize * request.PageIndex)
                .Take(request.PageSize)
                .Select(x => new GetServicesResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Duration = x.Duration,
                    Price = x.Price,
                    Image = x.Image,
                    ServiceProviderName = x.ServiceProvider.User.Name
                }).ToListAsync();

            return new PaginationResponse<GetServicesResponse>
            {
                Items = result,
                Count = count
            };
        }


        public async Task<PaginationResponse<GetServicesByCategoryIdRequest>>
        GetServicesByCategoryId(int categoryId, PaginationRequest request)
        {
            var query = _serviceRepo.GetAll()

                .Where(x =>
            x.ServiceProvider != null &&
            x.ServiceProvider.ServiceCategoryId == categoryId)
                .OrderByDescending(x => x.Name);

            var count = await query.CountAsync();

            var result = await query
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new GetServicesByCategoryIdRequest
                {
                    Id = x.Id,
                    Name = x.Name,
                    Price = x.Price,
                    Image = x.Image,

                })
                .ToListAsync();

            return new PaginationResponse<GetServicesByCategoryIdRequest>
            {
                Items = result,
                Count = count
            };
        }

        public async Task UpdateService(int id, SaveServiceRequest request)
        {
            var service = await _serviceRepo.GetByIdAsync(id);

            service.Name = request.Name;
            service.Price = request.Price;
            service.Description = request.Description;
            service.Duration = request.Duration;

            if (request.DeleteImage)
            {
                _fileService.DeleteFile(service.Image);
                service.Image = null;
            }

            if (request.Image != null)
            {
                _fileService.DeleteFile(service.Image);
                service.Image = await _fileService.SaveFileAsync(request.Image, "Services");
            }

            _serviceRepo.Update(service);
            await _serviceRepo.SaveChangesAsync();
        }


    }
}
