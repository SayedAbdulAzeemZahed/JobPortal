using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IEmailSender _emailSender;

    public RegisterModel(
        UserManager<IdentityUser> userManager ,
        SignInManager<IdentityUser> signInManager ,
        IEmailSender emailSender)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
    }

    [BindProperty]
    public InputModel? Input { get; set; }

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required]
        [StringLength(100 , ErrorMessage = "The {0} must be at least {2} and at most {1} characters long." , MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password" , ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }
    }

    public void OnGet(string returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        returnUrl = returnUrl ?? Url.Content("~/");
        if ( ModelState.IsValid )
        {
            var user = new IdentityUser { UserName = Input.Email , Email = Input.Email };
            var result = await _userManager.CreateAsync(user , Input.Password);
            if ( result.Succeeded )
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail" ,
                    pageHandler: null ,
                    values: new { userId = user.Id , code = code } ,
                    protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(Input.Email , "Confirm your email" ,
                    $"Please confirm your account by <a href='{callbackUrl}'>clicking here</a>.");

                TempData["SuccessMessage"] = "Registration successful! Please check your email to confirm your account.";
                return RedirectToPage("/Account/Login");
            }
            foreach ( var error in result.Errors )
            {
                ModelState.AddModelError(string.Empty , error.Description);
            }
        }

        // If we got this far, something failed, redisplay form
        return Page();
    }
}
