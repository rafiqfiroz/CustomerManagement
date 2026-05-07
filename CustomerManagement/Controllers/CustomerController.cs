using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Services;
using CustomerManagement.DTOs;
using CustomerManagement.Filters;

namespace CustomerManagement.Controllers
{
    [Authorize] // Require authentication for all actions
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: Customer/Index
        public async Task<IActionResult> Index(string searchTerm, int page = 1)
        {
            var model = await _customerService.GetCustomersAsync(searchTerm, page, 5);
            return View(model);
        }

        // Only Admin can create, edit, delete
        [Authorize("Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCustomerDto model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _customerService.CreateCustomerAsync(model);
                    TempData["Success"] = "Customer created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(model);
        }

        // All authenticated users can view details
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        [Authorize("Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var updateModel = new UpdateCustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address
            };

            return View(updateModel);
        }

        [Authorize("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCustomerDto model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _customerService.UpdateCustomerAsync(model);
                    TempData["Success"] = "Customer updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(model);
        }

        [Authorize("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        [Authorize("Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _customerService.DeleteCustomerAsync(id);
                TempData["Success"] = "Customer deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting customer: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Download methods (available to all authenticated users)
        public async Task<IActionResult> DownloadProfilePdf(int id)
        {
            try
            {
                var pdfBytes = await _customerService.DownloadCustomerProfileAsPdfAsync(id);
                if (pdfBytes == null)
                {
                    return NotFound();
                }

                var customer = await _customerService.GetCustomerByIdAsync(id);
                return File(pdfBytes, "application/pdf", $"Customer_{customer.Name}_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating PDF: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        public async Task<IActionResult> DownloadProfileCsv(int id)
        {
            try
            {
                var csvBytes = await _customerService.DownloadCustomerProfileAsCsvAsync(id);
                if (csvBytes == null)
                {
                    return NotFound();
                }

                var customer = await _customerService.GetCustomerByIdAsync(id);
                return File(csvBytes, "text/csv", $"Customer_{customer.Name}_{DateTime.Now:yyyyMMdd}.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating CSV: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        public async Task<IActionResult> DownloadAllCustomersCsv(string searchTerm = null)
        {
            try
            {
                var csvBytes = await _customerService.DownloadAllCustomersAsCsvAsync(searchTerm);
                return File(csvBytes, "text/csv", $"All_Customers_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating CSV: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> ViewProfileHtml(int id)
        {
            var html = await _customerService.GenerateCustomerProfileHtmlAsync(id);
            if (html == null)
            {
                return NotFound();
            }

            return Content(html, "text/html");
        }
    }
}