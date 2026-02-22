using Microsoft.AspNetCore.Mvc;
using yczMVC.Models;
using System.Linq;

namespace yczMVC.Controllers
{
    public class UsersController : Controller
    {
        private readonly UsersContext _context;

        public UsersController(UsersContext context)
        {
            _context = context;
        }

        
        public IActionResult YCZView()
        {
            var rows = _context.Yctables.ToList(); 
            return View(rows);
        }
    }
}
