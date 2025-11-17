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
    public class AnnouncementsController : Controller
    {
        private readonly AppDbContext _ctx;
        private readonly UserManager<ApplicationUser> _userManager;

        public AnnouncementsController(AppDbContext ctx, UserManager<ApplicationUser> userManager)
        {
            _ctx = ctx;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var list = await _ctx.Announcements
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
            return View(list);
        }

        [Authorize(Roles = "Administrador,Síndico")]
        [HttpGet]
        public IActionResult Create() => View();

        [Authorize(Roles = "Administrador,Síndico")]
        [HttpPost]
        public async Task<IActionResult> Create(string titulo, string texto, AnnouncementTipo tipo, DateTime? dataReuniao)
        {
            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(texto))
            {
                ModelState.AddModelError("", "Título e texto são obrigatórios.");
                return View();
            }

            if (tipo == AnnouncementTipo.Assembleia && dataReuniao is null)
            {
                ModelState.AddModelError("", "Data da reunião é obrigatória para assembleias.");
                return View();
            }

            var user = await _userManager.GetUserAsync(User);

            var a = new Announcement
            {
                Titulo = titulo.Trim(),
                Texto = texto.Trim(),
                Tipo = tipo,
                DataReuniao = dataReuniao,
                CriadoEm = DateTime.UtcNow,
                CriadoPorId = user!.Id
            };

            _ctx.Announcements.Add(a);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}