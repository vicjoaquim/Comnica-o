using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assembleias.Data;
using Assembleias.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assembleias.Controllers
{
     [Authorize]
    public class PostsController : Controller
    {
        private readonly AppDbContext _ctx;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostsController(AppDbContext ctx, UserManager<ApplicationUser> userManager)
        {
            _ctx = ctx;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var posts = await _ctx.Posts
                .Include(p => p.Autor)
                .OrderByDescending(p => p.CriadoEm)
                .ToListAsync();

            return View(posts);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(string conteudo)
        {
            if (string.IsNullOrWhiteSpace(conteudo))
            {
                ModelState.AddModelError("", "Conteúdo é obrigatório.");
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            var post = new Post
            {
                Conteudo = conteudo.Trim(),
                AutorId = user!.Id,
                CriadoEm = DateTime.UtcNow
            };
            _ctx.Posts.Add(post);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}