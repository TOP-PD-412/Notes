using Microsoft.EntityFrameworkCore;
using Notes.Data.Entities;

namespace Notes.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<NoteEntity> Notes => Set<NoteEntity>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
