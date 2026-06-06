using Microsoft.EntityFrameworkCore;

namespace Enquiry.api.Models
{
    public class EnquiryDbContext : DbContext
    {
        public EnquiryDbContext(DbContextOptions<EnquiryDbContext> options) : base(options)
        {

        }

        public DbSet<EnquiryMaster> EnquiryMasters { get; set; }
        public DbSet<Service> Service { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<EnquiryReply> EnquiryReplies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EnquiryMaster>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<EnquiryReply>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<EnquiryReply>()
                .HasOne(x => x.Enquiry)
                .WithMany()
                .HasForeignKey(x => x.EnquiryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
