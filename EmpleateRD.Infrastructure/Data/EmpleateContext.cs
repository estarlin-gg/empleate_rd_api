using EmpleateRD.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmpleateRD.Infrastructure.Data
{
    public class EmpleateContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        //public EmpleateContext(DbContextOptions options) : base(options)
        //{
        //}
        public EmpleateContext(DbContextOptions<EmpleateContext> options)
    : base(options)
        {
        }


        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Postulation> Postulations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Candidate)
                .WithOne(c => c.User)
                .HasForeignKey<Candidate>(c => c.UserId);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Company)
                .WithOne(c => c.User)
                .HasForeignKey<Company>(c => c.UserId);
        }


    }
}
