using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assembleias.Models;
using Assembleias.Data;

namespace Assembleias.Controllers
{
    public class ComunicacaoController : Controller
    {
        private readonly AppDbContext _context;

        public ComunicacaoController(AppDbContext context)
        {
            _context = context;
        }

        // ===== Página principal =====
        public async Task<IActionResult> Index()
        {
            var mensagens = await _context.Mensagens
                .Include(m => m.Usuario)
                .OrderByDescending(m => m.DataEnvio)
                .ToListAsync();

            var assembleias = await _context.Assembleias
                .OrderByDescending(a => a.Data)
                .ToListAsync();

            var vm = new ComunicacaoViewModel
            {
                Mensagens = mensagens,
                Assembleias = assembleias
            };

            return View(vm);
        }

        // ===== Enviar nova mensagem =====
        [HttpPost]
        public async Task<IActionResult> EnviarMensagem(string conteudo)
        {
            if (string.IsNullOrWhiteSpace(conteudo))
                return RedirectToAction("Index");

            var emailUsuario = User.Identity != null ? User.Identity.Name : null;
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == emailUsuario);

            if (usuario == null)
                return RedirectToAction("Index");

            var msg = new Mensagem
            {
                Conteudo = conteudo,
                UsuarioId = usuario.Id,
                DataEnvio = DateTime.Now
            };

            _context.Mensagens.Add(msg);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Mensagem enviada!";
            return RedirectToAction("Index");
        }

        // ===== Excluir mensagem =====
        [HttpPost]
        public async Task<IActionResult> ExcluirMensagem(int id)
        {
            var mensagem = await _context.Mensagens
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mensagem == null)
            {
                TempData["Erro"] = "Mensagem não encontrada.";
                return RedirectToAction("Index");
            }

            var emailUsuario = User.Identity != null ? User.Identity.Name : null;
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == emailUsuario);

            if (usuario == null)
            {
                TempData["Erro"] = "Usuário não autenticado.";
                return RedirectToAction("Index");
            }

            bool podeExcluir =
                usuario.TipoUsuario == "Administrador" ||
                usuario.TipoUsuario == "Síndico" ||
                mensagem.UsuarioId == usuario.Id;

            if (!podeExcluir)
            {
                TempData["Erro"] = "Você não tem permissão para excluir esta mensagem.";
                return RedirectToAction("Index");
            }

            _context.Mensagens.Remove(mensagem);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Mensagem excluída com sucesso!";
            return RedirectToAction("Index");
        }
    }
}
