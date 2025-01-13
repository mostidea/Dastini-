using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Common;
using Shift_System.Domain.Common.Interfaces;
using Shift_System.Domain.Entities.Tables;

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

        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Gift> Gifts => Set<Gift>();
        public DbSet<Campaign> Campaigns => Set<Campaign>();
        public DbSet<Favourite> Favourites => Set<Favourite>();
        public DbSet<Bank> Banks => Set<Bank>();
        public DbSet<Rating> Ratings => Set<Rating>();
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<Banner> Banners => Set<Banner>();
        public DbSet<Slider> Sliders => Set<Slider>();
        public DbSet<WebSiteSetting> WebSiteSettings => Set<WebSiteSetting>();
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<ModulePackage> ModulePackages => Set<ModulePackage>();
        public DbSet<ModuleOfUser> ModuleOfUsers => Set<ModuleOfUser>();
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<SmsOTP> SmsOTPs => Set<SmsOTP>();
        public DbSet<ShiftList> ShiftLists => Set<ShiftList>();
        public DbSet<MenuSearchBar> MenuSearchBars => Set<MenuSearchBar>();
        public DbSet<PaymentHistory> PaymentHistories => Set<PaymentHistory>();
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
        public DbSet<OperationType> OperationTypes => Set<OperationType>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<Cargo> Cargos => Set<Cargo>();
        public DbSet<Address> Addresses => Set<Address>();
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<ProductStock> ProductStocks => Set<ProductStock>();
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<NotificationType> NotificationTypes => Set<NotificationType>();
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Turkish_CI_AS");
            //////////////////////////////////////////////////////////////////////////////////
            modelBuilder.Entity<Slider>()
          .HasOne(s => s.Banner)
          .WithMany(b => b.Sliders)
          .HasForeignKey(s => s.BannerId)
          .OnDelete(DeleteBehavior.Cascade); // Cascade davranışı

            // UsersOfModule ile AppUser arasındaki ilişki
            modelBuilder.Entity<ModuleOfUser>()
                .HasOne(uom => uom.AppUser)
                .WithMany(au => au.ModuleOfUsers)
                .HasForeignKey(uom => uom.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Kullanıcı silindiğinde ilişkiler korunur.

            // UsersOfModule ile ModulePackage arasındaki ilişki
            modelBuilder.Entity<ModuleOfUser>()
                .HasOne(uom => uom.ModulePackage)
                .WithMany(mp => mp.ModuleOfUsers)
                .HasForeignKey(uom => uom.ModulePackageId)
                .OnDelete(DeleteBehavior.Cascade); // Modül paketi silindiğinde ilişkili kayıtlar da silinir.

            //////////////////////////////////////////////////////////////////////////////////
            // AppUser - UserLog ilişkisi
            modelBuilder.Entity<UserLog>()
      .HasOne(ul => ul.AppUser)
      .WithMany(u => u.UserLogs)
      .HasForeignKey(ul => ul.UserId)
      .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserLog>()
                .HasOne(ul => ul.OperationType)
                .WithMany(ot => ot.UserLogs)
                .HasForeignKey(ul => ul.OperationTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            //////////////////////////////////////////////////////////////////////////////////

            // AppUser - Notification (One-to-Many)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.AppUser)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.AppUserId)
                .OnDelete(DeleteBehavior.Cascade); // Kullanıcı silinirse bildirimler silinir

            // Notification - NotificationType (Many-to-One, Nullable)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.NotificationType)
                .WithMany(nt => nt.Notifications)
                .HasForeignKey(n => n.NotificationTypeId)
                .OnDelete(DeleteBehavior.SetNull); // NotificationType silinirse ilişki null olur
                                                   //////////////////////////////////////////////////////////////////////////////////

            modelBuilder.Entity<PaymentHistory>()
                .HasOne(p => p.User) // Her PaymentHistory'nin bir kullanıcısı var
                .WithMany(u => u.Payments) // Her AppUser'in birçok ödeme geçmişi olabilir
                .HasForeignKey(p => p.UserId); // Foreign key olarak UserId kullanıyoruz (string türünde)
                                               //////////////////////////////////////////////////////////////////////////////////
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
            //////////////////////////////////////////////////////////////////////////////////
            // PaymentMethod ile Order arasındaki ilişki
            modelBuilder.Entity<Order>()
                .HasOne(o => o.PaymentMethod)
                .WithMany(pm => pm.Orders)
                .HasForeignKey(o => o.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışını ayarladık
                                                    // AppUser ile Order arasındaki ilişki
            modelBuilder.Entity<Order>()
                .HasOne(o => o.AppUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            /////////////////////////////////////////////////////////////////////////////////
            // AppUser ile Order arasındaki ilişki
            //modelBuilder.Entity<Address>()
            //    .HasOne(o => o.AppUser)
            //    .WithMany(u => u.Addresses)
            //    .HasForeignKey(o => o.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);
            ///////////////////////////////////////////////////////////////////////////////////////////////////
            // Address ve Order arasındaki bire çok ilişki
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Address) // Order bir Address'e bağlı
                .WithMany(a => a.Orders) // Address birden fazla Order'a sahip olabilir
                .HasForeignKey(o => o.AddressId) // Yabancı anahtar
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışı
                                                    ////////////////////////////////////////////////////////////////////////////////////////////////////
                                                    // Product ve ProductStock arasındaki ilişki
                                                    // Warehouse ve ProductStock arasındaki ilişki
                                                    // Product ve ProductStock arasındaki ilişki
                                                    // Product ve ProductStock arasındaki ilişki
            modelBuilder.Entity<ProductStock>()
                .HasOne(ps => ps.Product)
                .WithMany(p => p.ProductStocks)
                .HasForeignKey(ps => ps.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Warehouse ve ProductStock arasındaki ilişki
            modelBuilder.Entity<ProductStock>()
                .HasOne(ps => ps.Warehouse)
                .WithMany(w => w.ProductStocks)
                .HasForeignKey(ps => ps.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
            ////////////////////////////////////////////////////////////////////////////////////////////////////
            // OrderDetail -> Warehouse ilişkisi
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Warehouse) // OrderDetail'in Warehouse ile ilişkisi
                .WithMany(w => w.OrderDetails) // Warehouse'dan OrderDetail'e ters ilişki
                .HasForeignKey(od => od.WarehouseId) // Foreign Key
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışı: Cascade değil, Restrict
                                                    // Nullable özellik ayarı
            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.WarehouseId)
                .IsRequired(false); // WarehouseId nullable olabilir
                                    ////////////////////////////////////////////////////////////////////////////////////////////////////
                                    // OrderDetail - OperationType ilişkisi
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.OperationType)
                .WithMany(ot => ot.OrderDetails)
                .HasForeignKey(od => od.OperationTypeId)
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışı
                                                    ////////////////////////////////////////////////////////////////////////////////////////////////////
                                                    // Cargo ve CargoTracking ilişkisi (her Cargo için birden fazla CargoTracking)
                                                    // OrderDetail ve Cargo ilişkisi
                                                    //modelBuilder.Entity<OrderDetail>()
                                                    //    .HasOne(od => od.Cargo)
                                                    //    .WithMany()
                                                    //    .HasForeignKey(od => od.CarrierId)
                                                    //    .OnDelete(DeleteBehavior.Restrict);
                                                    // OrderDetail ve Cargo ilişkisi
                                                    ////////////////////////////////////////////////////////////////////////////////////////////////////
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
