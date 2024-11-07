using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Common;
using Shift_System.Domain.Common.Interfaces;
using Shift_System.Domain.Entities.Tables;
using System.Reflection;

namespace Shift_System.Persistence.Contexts
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        private readonly IDomainEventDispatcher _dispatcher;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
          IDomainEventDispatcher dispatcher)
            : base(options)
        {
            _dispatcher = dispatcher;
        }

        public DbSet<ShiftList> ShiftLists => Set<ShiftList>();
        public DbSet<MenuSearchBar> MenuSearchBars => Set<MenuSearchBar>();
        public DbSet<DocumentInfo> DocumentInfos => Set<DocumentInfo>();
        public DbSet<PaymentHistory> PaymentHistories => Set<PaymentHistory>();

        ////////////////////////////////////////////
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        ///////////////////////////////////////////


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Turkish_CI_AS");

            modelBuilder.Entity<PaymentHistory>()
                .HasOne(p => p.User) // Her PaymentHistory'nin bir kullanıcısı var
                .WithMany(u => u.Payments) // Her AppUser'in birçok ödeme geçmişi olabilir
                .HasForeignKey(p => p.UserId); // Foreign key olarak UserId kullanıyoruz (string türünde)
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            // Category ve SubCategory arasındaki ilişki
            modelBuilder.Entity<SubCategory>()
                .HasOne(sc => sc.Category)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(sc => sc.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // SubCategory ve Product arasındaki ilişki
            modelBuilder.Entity<Product>()
                .HasOne(p => p.SubCategory)
                .WithMany(sc => sc.Products)
                .HasForeignKey(p => p.SubCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product ve ProductImage arasındaki ilişki
            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////







            //modelBuilder.Entity<AssignList>(entity =>
            //{
            //    entity.Property(e => e.ShiftId).HasColumnName("Shift_Id");
            //    entity.Property(e => e.TeamId).HasColumnName("Team_Id");
            //    entity.HasOne(d => d.Shift)
            //     .WithMany(p => p._Assignments)
            //     .HasForeignKey(d => d.ShiftId)
            //     .HasConstraintName("FK_Assignments_Shifts");
            //    entity.HasOne(d => d.Team)
            //     .WithMany(p => p._Assignments)
            //     .HasForeignKey(d => d.TeamId)
            //     .HasConstraintName("FK_Assignments_Teams");
            //});
            //modelBuilder.Entity<ShiftList>(entity =>
            //{
            //    entity.Property(e => e.Shift_Name)
            //     .IsRequired()
            //     .HasColumnName("Shift_Name");
            //});

            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            int result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            // ignore events if no dispatcher provided
            if (_dispatcher == null) return result;

            // dispatch events only if save was successful
            var entitiesWithEvents = ChangeTracker.Entries<BaseEntity>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Any())
                .ToArray();

            await _dispatcher.DispatchAndClearEvents(entitiesWithEvents);

            return result;
        }

        public override int SaveChanges()
        {
            return SaveChangesAsync().GetAwaiter().GetResult();
        }

    }
}
