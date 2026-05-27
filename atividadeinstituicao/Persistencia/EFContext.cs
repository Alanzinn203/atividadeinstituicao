using Microsoft.EntityFrameworkCore;
using Modelo;

namespace Persistencia
{
    public class EFContext : DbContext
    {
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=00_EFCoreInstituicao;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            var cc = new Graduacao() { CursoId = 1, Nome = "Ciência da Computação", CargaHoraria = 3600, Semestres = 8 };
            var tads = new Graduacao() { CursoId = 2, Nome = "Proc. de Dados", CargaHoraria = 2000, Semestres = 5 };

            modelBuilder.Entity<Graduacao>().HasData(cc);
            modelBuilder.Entity<Graduacao>().HasData(tads);

            var lpe = new Disciplina() { DisciplinaId = 1, Nome = "Programação Estruturada", CargaHoraria = 60, CursoId = 1 };
            var oo = new Disciplina() { DisciplinaId = 2, Nome = "Orientação a Objetos", CargaHoraria = 80, CursoId = 2 };

            modelBuilder.Entity<Disciplina>().HasData(lpe);
            modelBuilder.Entity<Disciplina>().HasData(oo);
        }
    }
}