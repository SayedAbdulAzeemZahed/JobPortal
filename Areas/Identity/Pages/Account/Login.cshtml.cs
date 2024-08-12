using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace JobPortal.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
            Input = new InputModel(); // Initialize Input here
        }

        [BindProperty]
        public InputModel Input { get; set; } // Remove nullable annotation

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty; // Ensure it's not null

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty; // Ensure it's not null
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            if ( ModelState.IsValid )
            {
                // Check for null before using Input.Email and Input.Password
                if ( Input != null && !string.IsNullOrEmpty(Input.Email) && !string.IsNullOrEmpty(Input.Password) )
                {
                    var result = await _signInManager.PasswordSignInAsync(Input.Email , Input.Password , false , lockoutOnFailure: false);
                    if ( result.Succeeded )
                    {
                        return LocalRedirect(ReturnUrl);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty , "Invalid login attempt.");
                    }
                }
            }

            return Page();
        }
    }
}
