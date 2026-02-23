using MeuLinktree.Data;
using MeuLinktree.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeuLinktree.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController (AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var links = _context.Links.ToList();
            return View(links);
        }
    }
}