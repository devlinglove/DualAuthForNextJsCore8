using DualAuthForNextJs.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppIdentity.Data
{
    public class ApplicationStoreContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public ApplicationStoreContext(DbContextOptions<ApplicationStoreContext> options) : base(options)
        {
        }

        DbSet<LookupType> LookupType { get; set; }
        DbSet<Lookup> Lookup { get; set; }
        DbSet<UserMenuOptionRole> UserMenuOptionRole { get; set; }
        DbSet<UserGroup> UserGroup { get; set; }
        DbSet<UserGroupMenuOption> UserGroupMenuOption { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Lookup>()
                .Property(e => e.LookupExtraDecimal)
                .HasPrecision(18, 6); 

            modelBuilder.Entity<UserGroup>()
                .HasOne<AppRole>()
                .WithMany()
                .HasForeignKey(r => r.AspNetRoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserMenuOptionRole>(entity =>
            {
                entity.HasKey(e => new { e.AspNetRoleId, e.MenuOptionId });

                entity.Property(e => e.UserMenuOptionRoleId).ValueGeneratedOnAdd();

                entity.HasOne<AppRole>()
                    .WithMany()
                    .HasForeignKey(e => e.AspNetRoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Lookup>()
                    .WithMany()
                    .HasForeignKey(e => e.MenuOptionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserGroupMenuOption>(entity =>
            {
                entity.HasKey(e => new { e.UserGroupMenuOptionId });

                //entity.Property(e => e.UserGroupMenuOptionId).ValueGeneratedOnAdd();

                entity.HasOne<UserGroup>()
                    .WithMany()
                    .HasForeignKey(u => u.UserGroupId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Lookup>()
                    .WithMany()
                    .HasForeignKey(e => e.MenuOptionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            
        }
        
    }
}
