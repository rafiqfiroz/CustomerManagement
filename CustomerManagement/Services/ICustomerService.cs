using CustomerManagement.DTOs;

namespace CustomerManagement.Services
{
    public interface ICustomerService
    {
        // Basic CRUD operations
        Task<CustomerListDto> GetCustomersAsync(string searchTerm, int page, int pageSize = 5);
        Task<CustomerDto> GetCustomerByIdAsync(int id);
        Task<bool> CreateCustomerAsync(CreateCustomerDto model);
        Task<bool> UpdateCustomerAsync(UpdateCustomerDto model);
        Task<bool> DeleteCustomerAsync(int id);

        // Download methods
        Task<byte[]> DownloadCustomerProfileAsPdfAsync(int id);
        Task<byte[]> DownloadCustomerProfileAsCsvAsync(int id);
        Task<byte[]> DownloadAllCustomersAsCsvAsync(string searchTerm = null);
        Task<string> GenerateCustomerProfileHtmlAsync(int id);
    }
}