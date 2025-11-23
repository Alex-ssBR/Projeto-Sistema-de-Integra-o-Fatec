using Microsoft.AspNetCore.Mvc;
using sistemaIntegrado.Models.Aluno;
using sistemaIntegrado.Models.Usuario;
using sistemaIntegrado.Data; // Adicione esta linha
using Microsoft.EntityFrameworkCore; // Adicione esta linha
using Newtonsoft.Json;

namespace sistemaIntegrado.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context; // Mude para ApplicationDbContext

        public LoginController(ApplicationDbContext context) // Mudança aqui para injetar DbContext
        {
            _context = context;
        }

        public IActionResult Index()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Entrar(string usuario, string senha) // Async
        {
            // Tenta logar como um usuário (ex: Docente)
            var usuarioLogado = await _context.Usuarios.FirstOrDefaultAsync(u => u.Username == usuario && u.Senha == senha);
            if (usuarioLogado != null)
            {
                HttpContext.Session.SetString("UserRole", usuarioLogado.Role);
                HttpContext.Session.SetString("LoggedInUser", usuarioLogado.Nome);

                if (usuarioLogado.Role == "Docente")
                {
                    return RedirectToAction("Index", "Docente");
                }
            }

            // Se não logou como um usuário comum, tenta logar como Responsável/Aluno
            var alunoLogado = await _context.Alunos.FirstOrDefaultAsync(a => a.RA == usuario && a.CPF == senha);
            if (alunoLogado != null)
            {
                HttpContext.Session.SetString("UserRole", "Aluno");
                HttpContext.Session.SetString("LoggedInUser", alunoLogado.Nome);
                HttpContext.Session.SetString("AlunoLogado", JsonConvert.SerializeObject(alunoLogado));
                return RedirectToAction("Index", "Aluno");
            }

            ViewBag.Mensagem = "Usuário ou senha inválidos.";
            return View("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}