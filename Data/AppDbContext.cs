using Microsoft.EntityFrameworkCore;

namespace SpeechApp.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions options) : base(options) { }
}