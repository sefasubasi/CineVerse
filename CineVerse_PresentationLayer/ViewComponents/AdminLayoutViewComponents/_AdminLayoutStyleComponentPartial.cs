using Microsoft.AspNetCore.Mvc;

namespace YourProject.ViewComponents.AdminLayout
{
    public class _AdminLayoutStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}