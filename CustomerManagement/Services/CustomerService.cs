using AutoMapper;
using CustomerManagement.DTOs;
using CustomerManagement.Models;
using CustomerManagement.UnitOfWork;
using System.Linq.Expressions;
using System.Text;

namespace CustomerManagement.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CustomerService(IUnitOfWork unitOfWork, IMapper mapper, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<CustomerListDto> GetCustomersAsync(string searchTerm, int page, int pageSize = 5)
        {
            try
            {
                // Build predicate for search
                Expression<Func<Customer, bool>> predicate = null;

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    predicate = c => c.Name.Contains(searchTerm) ||
                                    c.Email.Contains(searchTerm) ||
                                    c.Phone.Contains(searchTerm);
                }

                // Get total count for pagination
                var totalCount = await _unitOfWork.Customers.CountAsync(predicate);
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // Get paged customers ordered by CreatedAt descending (newest first)
                var customers = await _unitOfWork.Customers.GetPagedAsync(
                    page,
                    pageSize,
                    predicate,
                    q => q.OrderByDescending(c => c.CreatedAt)
                );

                // FIX: Map customers to DTOs using AutoMapper
                var customerDtos = _mapper.Map<IEnumerable<CustomerDto>>(customers);

                return new CustomerListDto
                {
                    Customers = customerDtos,
                    SearchTerm = searchTerm,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting customers: {ex.Message}");
            }
        }

        public async Task<CustomerDto> GetCustomerByIdAsync(int id)
        {
            try
            {
                var customer = await _unitOfWork.Customers.GetByIdAsync(id);

                if (customer == null)
                    return null;

                return _mapper.Map<CustomerDto>(customer);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting customer: {ex.Message}");
            }
        }

        public async Task<bool> CreateCustomerAsync(CreateCustomerDto model)
        {
            try
            {
                var customer = _mapper.Map<Customer>(model);
                customer.CreatedAt = DateTime.Now;

                await _unitOfWork.Customers.AddAsync(customer);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating customer: {ex.Message}");
            }
        }

        public async Task<bool> UpdateCustomerAsync(UpdateCustomerDto model)
        {
            try
            {
                var customer = await _unitOfWork.Customers.GetByIdAsync(model.Id);

                if (customer == null)
                    return false;

                // Update customer properties manually or use AutoMapper
                customer.Name = model.Name;
                customer.Email = model.Email;
                customer.Phone = model.Phone;
                customer.Address = model.Address;

                _unitOfWork.Customers.Update(customer);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating customer: {ex.Message}");
            }
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            try
            {
                var customer = await _unitOfWork.Customers.GetByIdAsync(id);

                if (customer == null)
                    return false;

                _unitOfWork.Customers.Delete(customer);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting customer: {ex.Message}");
            }
        }

        // ... rest of your methods (download methods etc.)

        public async Task<string> GenerateCustomerProfileHtmlAsync(int id)
        {
            var customer = await GetCustomerByIdAsync(id);
            if (customer == null)
                return null;

            var html = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <title>Customer Profile - {customer.Name}</title>
                <style>
                    body {{ font-family: Arial, sans-serif; margin: 40px; }}
                    .container {{ max-width: 800px; margin: 0 auto; border: 1px solid #ddd; padding: 20px; }}
                    .header {{ text-align: center; border-bottom: 2px solid #4CAF50; padding-bottom: 20px; }}
                    .info-row {{ margin: 15px 0; padding: 10px; background: #f9f9f9; }}
                    .label {{ font-weight: bold; display: inline-block; width: 120px; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>Customer Profile</h1>
                        <p>Generated on {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
                    </div>
                    <div class='info-row'><span class='label'>Customer ID:</span> #{customer.Id}</div>
                    <div class='info-row'><span class='label'>Full Name:</span> {customer.Name}</div>
                    <div class='info-row'><span class='label'>Email:</span> {customer.Email}</div>
                    <div class='info-row'><span class='label'>Phone:</span> {customer.Phone}</div>
                    <div class='info-row'><span class='label'>Address:</span> {customer.Address ?? "Not provided"}</div>
                    <div class='info-row'><span class='label'>Member Since:</span> {customer.CreatedAt:MMMM dd, yyyy}</div>
                </div>
            </body>
            </html>";

            return html;
        }

        public async Task<byte[]> DownloadCustomerProfileAsPdfAsync(int id)
        {
            var csvBytes = await DownloadCustomerProfileAsCsvAsync(id);
            return csvBytes;
        }

        public async Task<byte[]> DownloadCustomerProfileAsCsvAsync(int id)
        {
            var customer = await GetCustomerByIdAsync(id);
            if (customer == null)
                return null;

            var csv = new StringBuilder();
            csv.AppendLine("Field,Value");
            csv.AppendLine($"Customer ID,{customer.Id}");
            csv.AppendLine($"Name,{EscapeCsvField(customer.Name)}");
            csv.AppendLine($"Email,{EscapeCsvField(customer.Email)}");
            csv.AppendLine($"Phone,{EscapeCsvField(customer.Phone)}");
            csv.AppendLine($"Address,{EscapeCsvField(customer.Address)}");
            csv.AppendLine($"Created At,{customer.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            csv.AppendLine($"Download Date,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> DownloadAllCustomersAsCsvAsync(string searchTerm = null)
        {
            Expression<Func<Customer, bool>> predicate = null;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                predicate = c => c.Name.Contains(searchTerm) ||
                                c.Email.Contains(searchTerm) ||
                                c.Phone.Contains(searchTerm);
            }

            var customers = await _unitOfWork.Customers.GetPagedAsync(1, int.MaxValue, predicate, q => q.OrderByDescending(c => c.CreatedAt));

            var csv = new StringBuilder();
            csv.AppendLine("ID,Name,Email,Phone,Address,Created At");

            foreach (var customer in customers)
            {
                csv.AppendLine($"\"{customer.Id}\",\"{EscapeCsvField(customer.Name)}\",\"{EscapeCsvField(customer.Email)}\",\"{EscapeCsvField(customer.Phone)}\",\"{EscapeCsvField(customer.Address)}\",\"{customer.CreatedAt:yyyy-MM-dd HH:mm:ss}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return field.Replace("\"", "\"\"");
            }

            return field;
        }
    }
}