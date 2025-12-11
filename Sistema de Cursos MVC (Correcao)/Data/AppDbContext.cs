using Microsoft.EntityFrameworkCore;
using Sistema_de_Cursos_MVC__Correcao_.Models;

namespace Sistema_de_Cursos_MVC__Correcao_.Data 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        // recebendo as opções de configuração do banco

        // direciona a classe curso para a TabelaCurso no banco de dados.
        public DbSet<Curso> TabelaCurso { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Curso>()
            .HasDescriminator<string>("Tipo")
            .HasValue<Tecnico>("Tecnico")
            .HasValue<Superior>("Superior");
        }
    }
}