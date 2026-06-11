using AutoSolution.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AutoSolution.Pages
{
    public class ContactModel : PageModel
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<ContactModel> _logger;

        public ContactModel(IEmailService emailService, ILogger<ContactModel> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [BindProperty, Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "Email is required"), EmailAddress]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Phone { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = "";

        public bool EmailSent { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _emailService.SendInquiryAsync(Name, Email, Phone, Message);
                EmailSent = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send inquiry email");
                ErrorMessage = "Sorry, we couldn't send your message. Please try calling us directly.";
            }

            return Page();
        }
    }
}
