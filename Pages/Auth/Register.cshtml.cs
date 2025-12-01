using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using STUDYBUDDY.Data;
using STUDYBUDDY.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace STUDYBUDDY.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public RegisterModel(UserManager<IdentityUser> userManager,
                             ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // PERSONAL
        [BindProperty] public string FirstName { get; set; } = "";
        [BindProperty] public string LastName { get; set; } = "";
        [BindProperty] public string Gender { get; set; } = "";
        [BindProperty] public string Nationality { get; set; } = "";
        [BindProperty] public DateTime DateOfBirth { get; set; }

        // CONTACT
        [BindProperty] public string PhoneNumber { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";

        // ACADEMIC
        [BindProperty] public string Program { get; set; } = "";
        [BindProperty] public int AcademicYear { get; set; }

        // SECURITY
        [BindProperty] public string Password { get; set; } = "";
        [BindProperty] public string ConfirmPassword { get; set; } = "";

        public string Message { get; set; } = "";

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Password != ConfirmPassword)
            {
                Message = "Passwords do not match.";
                return Page();
            }

            var user = new IdentityUser
            {
                UserName = Email,
                Email = Email
            };

            var result = await _userManager.CreateAsync(user, Password);

            if (!result.Succeeded)
            {
                Message = string.Join("; ", result.Errors.Select(e => e.Description));
                return Page();
            }

            // Permission-based auth: add claim Permission=Student
            await _userManager.AddClaimAsync(user, new Claim("Permission", "Student"));

            // Save student profile
            var student = new Student
            {
                UserId = user.Id,
                FirstName = FirstName,
                LastName = LastName,
                Gender = Gender,
                Nationality = Nationality,
                DateOfBirth = DateOfBirth,
                PhoneNumber = PhoneNumber,
                Program = Program,
                AcademicYear = AcademicYear,
                Email = Email
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Auth/Login");
        }
    }
}