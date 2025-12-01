using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using STUDYBUDDY.Data;
using STUDYBUDDY.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System;

namespace STUDYBUDDY.Pages.Auth
{
    public class ExternalLoginCallbackModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ExternalLoginCallbackModel(SignInManager<IdentityUser> signInManager,
                                          UserManager<IdentityUser> userManager,
                                          ApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(string returnUrl = "/Auth/Dashboard")
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            var signInResult = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey, isPersistent: false);

            if (signInResult.Succeeded)
            {
                return LocalRedirect(returnUrl);
            }

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name) ?? email;

            var user = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            var createResult = await _userManager.CreateAsync(user);

            if (!createResult.Succeeded)
            {
                return RedirectToPage("/Auth/Login");
            }

            await _userManager.AddLoginAsync(user, info);

            // Permission-based: add claim
            await _userManager.AddClaimAsync(user, new Claim("Permission", "Student"));

            // Optional: create simple student row
            var student = new Student
            {
                UserId = user.Id,
                FirstName = name,
                LastName = "",
                Gender = "",
                Nationality = "",
                DateOfBirth = DateTime.UtcNow,
                PhoneNumber = "",
                Program = "Google Registered",
                AcademicYear = 1,
                Email = email
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(user, isPersistent: false);

            return LocalRedirect(returnUrl);
        }
    }
}