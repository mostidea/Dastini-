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

        public DbSet<ProductStockOfStore> ProductStockOfStores => Set<ProductStockOfStore>();
        public DbSet<StoresLicence> StoresLicences => Set<StoresLicence>();
        public DbSet<ConfigsOfStore> ConfigsOfStores => Set<ConfigsOfStore>();
        public DbSet<PaymentCard> PaymentCards => Set<PaymentCard>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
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
        public DbSet<ModuleOfStore> ModuleOfStores => Set<ModuleOfStore>();
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<SmsOTP> SmsOTPs => Set<SmsOTP>();
        public DbSet<ShiftList> ShiftLists => Set<ShiftList>();
        public DbSet<MenuSearchBar> MenuSearchBars => Set<MenuSearchBar>();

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
        public DbSet<Store> Stores => Set<Store>();
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<NotificationType> NotificationTypes => Set<NotificationType>();
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Turkish_CI_AS");
            //////////////////////////////////////////////////////////////////////////////////

            //////////////////////////////////////////////////////////////////////////////////
            // Store -> ProductStockOfStore (One-to-Many)
            // Store -> ProductStockOfStore (One-to-Many)
            modelBuilder.Entity<ProductStockOfStore>()
                .HasOne(ps => ps.Store)
                .WithMany(s => s.ProductStockOfStores)
                .HasForeignKey(ps => ps.StoreId)
                .OnDelete(DeleteBehavior.Restrict); // Cascade yerine Restrict kullanıldı.

            // Product -> ProductStockOfStore (One-to-Many)
            modelBuilder.Entity<ProductStockOfStore>()
                .HasOne(ps => ps.Product)
                .WithMany(p => p.ProductStockOfStores)
                .HasForeignKey(ps => ps.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Eğer bu ilişkiyi Ca
            //////////////////////////////////////////////////////////////////////////////////
            // ConfigsOfStore ile Store arasındaki ilişki
            modelBuilder.Entity<ConfigsOfStore>()
                .HasOne(c => c.Store) // ConfigsOfStore'dan Store'a
                .WithMany(s => s.ConfigsOfStores) // Store'dan ConfigsOfStore'lara
                .HasForeignKey(c => c.StoreId) // Foreign Key
                .OnDelete(DeleteBehavior.Cascade); // Silme davranışı
            //////////////////////////////////////////////////////////////////////////////////
            // ModulePackage ve ConfigsOfStore arasındaki ilişki
            modelBuilder.Entity<ConfigsOfStore>()
                .HasOne(c => c.ModulePackage) // ConfigsOfStore'dan ModulePackage'a
                .WithMany(m => m.ConfigsOfStores) // ModulePackage'dan ConfigsOfStore'lara
                .HasForeignKey(c => c.ModulePackageId) // Foreign Key
                .OnDelete(DeleteBehavior.Cascade); // Silme davranışı: ConfigsOfStore kaydı cascade olarak silinir
                                                   //////////////////////////////////////////////////////////////////////////////////
                                                   // Store and Product relationship
                                                   //////////////////////////////////////////////////////////////////////////////////
                                                   // Order ve Store arasında bire çok ilişki tanımlanıyor
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Store) // Order sınıfındaki Store navigasyon özelliği
                .WithMany(s => s.Orders) // Store sınıfındaki Orders koleksiyonu
                .HasForeignKey(o => o.StoreId) // Foreign key olarak StoreId kullanılıyor
                .OnDelete(DeleteBehavior.Restrict); // Silme davranışı Restrict olarak ayarlandı (isteğe bağlı)
            //////////////////////////////////////////////////////////////////////////////////
            modelBuilder.Entity<Ticket>()
    .HasOne(t => t.OperationType) // Ticket has one OperationType
    .WithMany(o => o.Tickets) // OperationType has many Tickets
    .HasForeignKey(t => t.OperationTypeId) // Foreign key in Ticket
    .OnDelete(DeleteBehavior.Restrict); // Restrict delete behavior
            //////////////////////////////////////////////////////////////////////////////////
            // Configure AppUser and Warehouse relationship
            modelBuilder.Entity<Store>()
                .HasOne(w => w.AppUser) // Warehouse has one AppUser
                .WithMany(u => u.Stores) // AppUser has many Warehouses
                .HasForeignKey(w => w.UserId) // Foreign key on Warehouse table
                .OnDelete(DeleteBehavior.Cascade); // Configure delete behavior
                                                   ////////////////////////////////////////////////////////////////////////////////////////////////
            modelBuilder.Entity<Slider>()
.HasOne(s => s.Banner)
.WithMany(b => b.Sliders)
.HasForeignKey(s => s.BannerId)
.OnDelete(DeleteBehavior.Cascade); // Cascade davranışı
                                   // UsersOfModule ile AppUser arasındaki ilişki
            modelBuilder.Entity<ModuleOfStore>()
                .HasOne(uom => uom.Store)
                .WithMany(au => au.ModuleOfStores)
                .HasForeignKey(uom => uom.StoreId)
                .OnDelete(DeleteBehavior.Restrict); // Kullanıcı silindiğinde ilişkiler korunur.
                                                    // UsersOfModule ile ModulePackage arasındaki ilişki
            modelBuilder.Entity<ModuleOfStore>()
                .HasOne(uom => uom.ModulePackage)
                .WithMany(mp => mp.ModuleOfStores)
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
                                                    ////////////////////////////////////////////////////////////////////////////////////////////////////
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
