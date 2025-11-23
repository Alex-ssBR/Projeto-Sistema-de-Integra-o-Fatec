using sistemaIntegrado.Models.Aluno;
using sistemaIntegrado.Models.Usuario;
using System.Collections.Generic;
using System.Linq;

namespace sistemaIntegrado.Data.Memory
{
    public class InMemoryStore
    {
        // Torna as listas estáticas para que a mesma instância seja compartilhada
        // entre todas as instâncias do InMemoryStore (como se fosse um singleton simples).
        // Em um cenário real com DI, usaríamos AddSingleton.
        private static List<Aluno> _alunos = new List<Aluno>
        {
            new Aluno { Id = 1, Nome = "Maria Silva", Turma = "A", Nota = 8.5, Observacao = "Participativa", RA = "123", CPF = "111" },
            new Aluno { Id = 2, Nome = "João Souza", Turma = "B", Nota = 7.0, Observacao = "Precisa melhorar", RA = "456", CPF = "222" },
            new Aluno { Id = 3, Nome = "Ana Paula", Turma = "A", Nota = 9.2, Observacao = "Excelente", RA = "789", CPF = "333" }
        };

        private static List<Usuario> _usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, Nome = "Professor João", Username = "Docente", Senha = "123", Role = "Docente" }
        };

        public InMemoryStore()
        {
            // O construtor não precisa mais inicializar as listas se elas já são estáticas e inicializadas acima.
            // Isso garante que os dados persistem em toda a aplicação.
        }

        public List<Aluno> GetAlunos() => _alunos;

        public Aluno? GetAluno(int id) => _alunos.FirstOrDefault(a => a.Id == id);

        public void AddAluno(Aluno aluno)
        {
            aluno.Id = _alunos.Any() ? _alunos.Max(a => a.Id) + 1 : 1;

            // Removidas as linhas que geravam RA e CPF automaticamente,
            // pois agora eles virão do formulário de adição.
            // Se você ainda quiser uma geração de fallback caso não venham do form,
            // pode manter algo como:
            // if (string.IsNullOrEmpty(aluno.RA)) aluno.RA = Guid.NewGuid().ToString().Substring(0, 5);
            // if (string.IsNullOrEmpty(aluno.CPF)) aluno.CPF = Guid.NewGuid().ToString().Substring(0, 3);

            _alunos.Add(aluno);
        }

        public void UpdateAluno(Aluno alunoAtualizado)
        {
            var alunoExistente = _alunos.FirstOrDefault(a => a.Id == alunoAtualizado.Id);
            if (alunoExistente != null)
            {
                alunoExistente.Nome = alunoAtualizado.Nome;
                alunoExistente.Turma = alunoAtualizado.Turma;
                alunoExistente.Nota = alunoAtualizado.Nota;
                alunoExistente.Observacao = alunoAtualizado.Observacao;
                // RA e CPF não são atualizados aqui pela interface do docente por enquanto
            }
        }

        public void DeleteAluno(int id)
        {
            _alunos.RemoveAll(a => a.Id == id);
        }

        public Usuario? GetUsuario(string username, string senha)
        {
            return _usuarios.FirstOrDefault(u => u.Username == username && u.Senha == senha);
        }
    }
}