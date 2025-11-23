using Microsoft.AspNetCore.Mvc;
using sistemaIntegrado.Models.Aluno;
using sistemaIntegrado.Data; // Adicione esta linha
using Microsoft.EntityFrameworkCore; // Adicione esta linha
using Newtonsoft.Json; // Ainda necessário para serializar/desserializar na sessão

namespace sistemaIntegrado.Controllers
{
    public class DocenteController : Controller
    {
        private readonly ApplicationDbContext _context; // Mude para ApplicationDbContext

        // Injetamos o ApplicationDbContext no construtor
        public DocenteController(ApplicationDbContext context) // Mudança aqui para injetar DbContext
        {
            _context = context;
        }

        // Action para exibir o painel do docente com filtros
        public async Task<IActionResult> Index(string filtroTurma, string filtroNome) // Async
        {
            if (HttpContext.Session.GetString("UserRole") != "Docente")
            {
                return RedirectToAction("Index", "Login");
            }

            IQueryable<Aluno> alunos = _context.Alunos; // Pega os alunos do banco de dados

            // Aplica filtro por turma
            if (!string.IsNullOrEmpty(filtroTurma))
            {
                alunos = alunos.Where(a => a.Turma.Equals(filtroTurma, StringComparison.OrdinalIgnoreCase));
            }

            // Aplica filtro por nome
            if (!string.IsNullOrEmpty(filtroNome))
            {
                alunos = alunos.Where(a => a.Nome.Contains(filtroNome, StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.FiltroTurma = filtroTurma;
            ViewBag.FiltroNome = filtroNome;

            return View(await alunos.ToListAsync()); // Executa a query e retorna a lista
        }

        [HttpPost]
        public async Task<IActionResult> Adicionar(Aluno novoAluno) // Async
        {
            if (HttpContext.Session.GetString("UserRole") != "Docente")
            {
                return RedirectToAction("Index", "Login");
            }

            if (ModelState.IsValid)
            {
                _context.Add(novoAluno); // Adiciona ao DbContext
                await _context.SaveChangesAsync(); // Salva as alterações no banco de dados
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, string nome, string turma, double nota, string observacao) // Async
        {
            if (HttpContext.Session.GetString("UserRole") != "Docente")
            {
                return RedirectToAction("Index", "Login");
            }

            var alunoExistente = await _context.Alunos.FindAsync(id); // Encontra o aluno pelo ID
            if (alunoExistente == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            // Atualiza as propriedades
            alunoExistente.Nome = nome;
            alunoExistente.Turma = turma;
            alunoExistente.Nota = nota;
            alunoExistente.Observacao = observacao;
            // RA e CPF não são editados aqui, como antes

            _context.Update(alunoExistente); // Marca o objeto como modificado
            await _context.SaveChangesAsync(); // Salva as alterações no banco de dados

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Excluir(int id) // Async
        {
            if (HttpContext.Session.GetString("UserRole") != "Docente")
            {
                return RedirectToAction("Index", "Login");
            }

            var alunoParaExcluir = await _context.Alunos.FindAsync(id); // Encontra o aluno
            if (alunoParaExcluir == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            _context.Remove(alunoParaExcluir); // Marca o objeto para remoção
            await _context.SaveChangesAsync(); // Salva as alterações no banco de dados

            return RedirectToAction("Index");
        }
    }
}