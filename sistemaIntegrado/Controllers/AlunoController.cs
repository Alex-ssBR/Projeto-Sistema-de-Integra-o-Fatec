using Microsoft.AspNetCore.Mvc;
using sistemaIntegrado.Models.Aluno;
using sistemaIntegrado.Data; // Adicione esta linha
using Microsoft.EntityFrameworkCore; // Adicione esta linha
using Newtonsoft.Json;

namespace sistemaIntegrado.Controllers
{
    public class AlunoController : Controller
    {
        private readonly ApplicationDbContext _context; // Mude para ApplicationDbContext

        public AlunoController(ApplicationDbContext context) // Mudança aqui para injetar DbContext
        {
            _context = context;
        }

        public async Task<IActionResult> Index() // Async
        {
            if (HttpContext.Session.GetString("UserRole") != "Aluno")
            {
                return RedirectToAction("Index", "Login");
            }

            var alunoJson = HttpContext.Session.GetString("AlunoLogado");
            if (alunoJson == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var alunoSessao = JsonConvert.DeserializeObject<Aluno>(alunoJson);

            // Opcional: Recarregar o aluno do banco de dados para ter certeza de que é a versão mais recente
            // Isso é útil se as informações do aluno puderem ser alteradas por um docente enquanto o aluno está logado
            var aluno = await _context.Alunos.FindAsync(alunoSessao.Id);

            if (aluno == null)
            {
                // Se o aluno foi excluído ou não encontrado, força logout
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            return View(aluno);
        }
    }
}