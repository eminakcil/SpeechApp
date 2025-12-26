using Microsoft.EntityFrameworkCore;
using SpeechApp.Models;

namespace SpeechApp.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions options) : base(options) { }

  public DbSet<User> Users => Set<User>();
}