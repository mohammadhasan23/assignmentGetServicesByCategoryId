using Application.Generic_DTOs;
using Application.Services.Service.DTOs;

namespace Application.Services.Service
{
    public interface IServicesService
    {
        Task<PaginationResponse<GetServicesByCategoryIdRequest>>GetServicesByCategoryId(int categoryId, PaginationRequest request);
        Task<PaginationResponse<GetServicesResponse>> GetMyServices(PaginationRequest request);
        Task<PaginationResponse<GetServicesResponse>> GetAllServices(GetServicesRequest request);
        Task CreateService(SaveServiceRequest request);
        Task UpdateService(int id, SaveServiceRequest request);
        Task DeleteService(int id);
    }
}
