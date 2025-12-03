using Microsoft.EntityFrameworkCore;

namespace VinheriaEstoqueCS
{
    public class VinheriaContext : DbContext
    {
        public DbSet<Produto> Produtos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Banco SQLite criado na pasta do projeto
            optionsBuilder.UseSqlite("Data Source=vinheria_estoque_cs.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Nome da tabela no banco
            modelBuilder.Entity<Produto>().ToTable("Produtos");
        }
    }
}
