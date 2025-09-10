using EnemApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EnemApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Aluno> ALUNOS { get; set; }
    public DbSet<LocalProva> LOCALPROVAS { get; set; }
    public DbSet<Prova> PROVAS { get; set; }
}
