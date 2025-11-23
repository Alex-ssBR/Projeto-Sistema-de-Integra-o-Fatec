using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore; // <-- ESSA É A DIRETIVA MAIS IMPORTANTE AQUI!
using sistemaIntegrado.Models.Aluno;
using sistemaIntegrado.Models.Usuario;

namespace sistemaIntegrado.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Opcional: Seed de Dados (se você quiser dados iniciais no BD)
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Nome = "Professor João", Username = "Docente", Senha = "123", Role = "Docente" }
            );

            modelBuilder.Entity<Aluno>().HasData(
                new Aluno { Id = 1, Nome = "Maria Silva", Turma = "A", Nota = 8.5, Observacao = "Participativa", RA = "123", CPF = "111" },
                new Aluno { Id = 2, Nome = "João Souza", Turma = "B", Nota = 7.0, Observacao = "Precisa melhorar", RA = "456", CPF = "222" },
                new Aluno { Id = 3, Nome = "Ana Paula", Turma = "A", Nota = 9.2, Observacao = "Excelente", RA = "789", CPF = "333" }
            );
        }
    }
}