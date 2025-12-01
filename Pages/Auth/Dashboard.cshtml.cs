using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace STUDYBUDDY.Pages.Auth
{
    [Authorize(Policy = "StudentPermission")]
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}