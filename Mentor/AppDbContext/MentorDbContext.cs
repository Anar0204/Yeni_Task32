using Microsoft.EntityFrameworkCore;

namespace Mentor.AppDbContext
{
    public class MentorDbContext:DbContext
    {

        public MentorDbContext(DbContextOptions<MentorDbContext> options  ):base(options)
        {

        }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
