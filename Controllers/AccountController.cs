using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assembleias.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Assembleias.Controllers
{
     public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm)
        {
            _userManager = um;
            _signInManager = sm;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string nomeCompleto, string email, string senha, string tipoUsuario)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                ModelState.AddModelError("", "Email e senha são obrigatórios.");
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                NomeCompleto = nomeCompleto ?? string.Empty,
                TipoUsuario = string.IsNullOrWhiteSpace(tipoUsuario) ? "Morador" : tipoUsuario
            };

            var result = await _userManager.CreateAsync(user, senha);
            if (result.Succeeded)
            {
                // Papel padrão: Morador (ou o que veio do form, se você permitir)
                var papel = (tipoUsuario == "Administrador" || tipoUsuario == "Síndico") ? tipoUsuario : "Morador";
                await _userManager.AddToRoleAsync(user, papel);
                await _signInManager.SignInAsync(user, isPersistent: true);
                return RedirectToAction("Index", "Home");
            }

            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View();
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string senha)
        {
            var result = await _signInManager.PasswordSignInAsync(email, senha, true, lockoutOnFailure: false);
            if (result.Succeeded) return RedirectToAction("Index", "Home");

            ModelState.AddModelError("", "Login inválido.");
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}