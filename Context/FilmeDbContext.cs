using FilmesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmesApi.Context;

public class FilmeDbContext : DbContext
{
    public FilmeDbContext(DbContextOptions<FilmeDbContext> options) : base(options) { }
    public DbSet<Filme> Filmes { get; set; }
}