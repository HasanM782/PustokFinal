using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppPustok.Data;
using WebAppPustok.Models;
using WebAppPustok.ViewModels;

namespace WebAppPustok.Controllers
{
    public class HomeController
        (WebAppPustokDbContext dbContext)
        : Controller
    {
        public IActionResult Index()
        {
            HomeVm homeVm = new()
            {
                Sliders = dbContext.Sliders.ToList(),
                FeaturedBooks = dbContext.Books
                    .Include(b => b.Author)
                    .Where(b => b.IsFeatured)
                    .ToList(),
                NewBooks = dbContext.Books
                    .Include(b => b.Author)
                    .Where(b => b.IsNew)
                    .ToList(),
                DiscountBooks = dbContext.Books
                    .Include(b => b.Author)
                    .Where(b => b.DiscountPercentage > 0)
                    .ToList()
            };
            return View(homeVm);
        }
    }
}
