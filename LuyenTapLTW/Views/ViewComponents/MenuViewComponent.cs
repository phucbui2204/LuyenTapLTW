using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace MyApp.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var menuItems = new List<string> { "Trang chủ", "Giới thiệu", "Liên hệ" };
            return View(menuItems);
        }
    }
}
