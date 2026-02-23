using MeuLinktree.Data;
using Microsoft.AspNetCore.Mvc;
using MeuLinktree.Models;

namespace MeuLinktree.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var links = _context.Links.ToList();
            return View(links);
        }
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(LinkItem link)
        {
            _context.Links.Add(link);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Deletar(int id)
        {
            var link = _context.Links.Find(id);
            if (link != null)
            {
                _context.Links.Remove(link);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Editar(int id)
        {
            var link = _context.Links.Find(id);
            return View(link);
        }

        [HttpPost]
        public IActionResult Editar(LinkItem link)
        {
            _context.Links.Update(link);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
