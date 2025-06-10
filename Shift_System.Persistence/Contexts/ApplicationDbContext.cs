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

    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<ProductFeedback> ProductFeedbacks => Set<ProductFeedback>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<TicketSubject> TicketSubjects => Set<TicketSubject>();
    public DbSet<MainCategory> MainCategories => Set<MainCategory>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<UserLog> UserLogs => Set<UserLog>();
    public DbSet<Neighbourhood> Neighbourhoods => Set<Neighbourhood>();
    public DbSet<OrderDetailMarket> OrderDetailMarkets => Set<OrderDetailMarket>();
    public DbSet<OrderMarket> OrdersMarkets => Set<OrderMarket>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Favourite> Favourites => Set<Favourite>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductStockOfStore> ProductStockOfStores => Set<ProductStockOfStore>();
    public DbSet<StoresLicence> StoresLicences => Set<StoresLicence>();
    public DbSet<PaymentCard> PaymentCards => Set<PaymentCard>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketMarket> TicketMarkets => Set<TicketMarket>();
    public DbSet<TicketAnswer> TicketAnswers => Set<TicketAnswer>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<WebSiteSetting> WebSiteSettings => Set<WebSiteSetting>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<ModulePackage> ModulePackages => Set<ModulePackage>();
    public DbSet<ModuleOfStore> ModuleOfStores => Set<ModuleOfStore>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<ShiftList> ShiftLists => Set<ShiftList>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<SubCategory> SubCategories => Set<SubCategory>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OperationType> OperationTypes => Set<OperationType>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<Store> Stores => Set<Store>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public DbSet<Notification> Notifications => Set<Notification>();
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.HasAnnotation("Relational:Collation", "Turkish_CI_AS");
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      // Product -> ProductRating (ürün silinince ProductId null olsun)
      modelBuilder.Entity<ProductFeedback>()
      .HasOne(pf => pf.Product)
      .WithMany(p => p.ProductFeedbacks)
      .HasForeignKey(pf => pf.ProductId)
      .OnDelete(DeleteBehavior.SetNull);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<TicketMarket>()
.HasOne(tm => tm.Subject)
.WithMany(ts => ts.TicketMarkets)
.HasForeignKey(tm => tm.SubjectId)
.OnDelete(DeleteBehavior.Restrict);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<Campaign>().HasOne(c => c.Brand).WithMany(b => b.Campaigns).HasForeignKey(c => c.BrandId).OnDelete(DeleteBehavior.Restrict);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<Campaign>().HasOne(x => x.SubCategory).WithMany().HasForeignKey(x => x.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<TicketMarket>().HasOne(tm => tm.User).WithMany().HasForeignKey(tm => tm.UserId).OnDelete(DeleteBehavior.SetNull);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      // MainCategory - Category ilişkisi (1-N)
      modelBuilder.Entity<Category>()
          .HasOne(c => c.MainCategory)
          .WithMany(mc => mc.Categories)
          .HasForeignKey(c => c.MainCategoryId)
          .OnDelete(DeleteBehavior.SetNull); // veya Restrict/SetNull ihtiyacına göre
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      // OrderMarket ve Coupon arasındaki bire-çok ilişki
      modelBuilder.Entity<OrderMarket>()
    .HasOne(om => om.Coupon)
    .WithMany(c => c.OrderMarkets)
    .HasForeignKey(om => om.CouponId)
    .OnDelete(DeleteBehavior.Restrict); // Çakışmayı engeller
                                        // Kupon silinirse, siparişten null olarak kalsın
                                        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                        // User - Coupon One-to-Many Relationship
      modelBuilder.Entity<Coupon>()
          .HasOne(c => c.AppUser) // Coupon'un bir AppUser'ı olacak
          .WithMany(u => u.Coupons) // AppUser'ın birden fazla Coupon'u olabilir
          .HasForeignKey(c => c.AppUserId) // Foreign Key olarak AppUserId kullanıyoruz
          .OnDelete(DeleteBehavior.Cascade);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      // Store - District ilişkisi
      modelBuilder.Entity<Store>()
          .HasOne(s => s.District)
          .WithMany(d => d.Stores)
          .HasForeignKey(s => s.DistrictId)
          .OnDelete(DeleteBehavior.Restrict);
      // Store - Neighbourhood ilişkisi
      modelBuilder.Entity<Store>()
          .HasOne(s => s.Neighbourhood)
          .WithMany(n => n.Stores)
          .HasForeignKey(s => s.NeighbourhoodId)
          .OnDelete(DeleteBehavior.Restrict);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      // OrderMarket - Neighbourhood İlişkisi
      modelBuilder.Entity<OrderMarket>()
          .HasOne(o => o.Neighbourhood)
          .WithMany(n => n.OrderMarkets)
          .HasForeignKey(o => o.NeighbourhoodId)
          .OnDelete(DeleteBehavior.Restrict); // Silme kısıtı eklenebilir
                                              ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<Address>()
            .HasOne(a => a.Neighbourhood)
            .WithMany(n => n.Addresses)
            .HasForeignKey(a => a.NeighbourhoodId)
            .OnDelete(DeleteBehavior.Restrict);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<Neighbourhood>()
          .HasOne(n => n.District)
          .WithMany(d => d.Neighbourhoods)
          .HasForeignKey(n => n.DistrictId)
          .OnDelete(DeleteBehavior.Cascade);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      // OrderMarket -> City ilişkisi
      modelBuilder.Entity<OrderMarket>()
          .HasOne(o => o.City)
          .WithMany(c => c.OrdersMarkets)
          .HasForeignKey(o => o.CityId)
          .OnDelete(DeleteBehavior.Restrict);
      // OrderMarket -> District ilişkisi
      modelBuilder.Entity<OrderMarket>()
          .HasOne(o => o.District)
          .WithMany(d => d.OrderMarkets)
          .HasForeignKey(o => o.DistrictId)
          .OnDelete(DeleteBehavior.Restrict);
      ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<OrderMarket>()
    .HasOne(o => o.Store)
    .WithMany(s => s.OrderMarkets)
    .HasForeignKey(o => o.StoreId)
    .OnDelete(DeleteBehavior.Restrict);  // ✅ Cascade yerine Restrict yapıldı
                                         // 🔥 Tamamen devre dışı bırak
                                         ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<OrderMarket>()
      .HasOne(o => o.OperationType)
      .WithMany(ot => ot.OrderMarkets)
      .HasForeignKey(o => o.OperationTypeId)
      .OnDelete(DeleteBehavior.SetNull); // OperationType silin
                                         ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                         // OrderDetailMarket - Product ilişkisi
      modelBuilder.Entity<OrderDetailMarket>()
          .HasOne(odm => odm.Product)
          .WithMany(p => p.OrderDetailMarkets)
          .HasForeignKey(odm => odm.ProductId)
          .OnDelete(DeleteBehavior.Restrict); // Ürün silindiğinde OrderDetailMarket ilişkisi korunur
                                              // OrderDetailMarket - ProductVariant ilişkisi
      modelBuilder.Entity<OrderDetailMarket>()
          .HasOne(odm => odm.ProductVariant)
          .WithMany(pv => pv.OrderDetailMarkets)
          .HasForeignKey(odm => odm.ProductVariantId)
          .OnDelete(DeleteBehavior.Restrict); // Ürün varyantı silindiğinde OrderDetailMarket ilişkisi korunur
                                              ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                              // 📌 Şehir - İlçeler (1-N) İlişkisi (Cascading Silme)
      modelBuilder.Entity<District>()
          .HasOne(d => d.City)
          .WithMany(c => c.Districts)
          .HasForeignKey(d => d.CityId)
          .OnDelete(DeleteBehavior.Cascade); // Şehir silinirse ilçeler de silinsin
                                             ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                             // 📌 Kullanıcı - Adres (1-N) İlişkisi
      modelBuilder.Entity<Address>()
          .HasOne(a => a.AppUser)
          .WithMany(u => u.Addresses)
          .HasForeignKey(a => a.AppUserId)
          .OnDelete(DeleteBehavior.Cascade); // Kullanıcı silinirse adresler de silinsin
                                             // 📌 Şehir - Adresler (1-N) İlişkisi
      modelBuilder.Entity<Address>()
          .HasOne(a => a.City)
          .WithMany(c => c.Addresses)
          .HasForeignKey(a => a.CityId)
          .OnDelete(DeleteBehavior.Restrict); // Şehir silindiğinde adreslerin CityId’si NULL olmasın
                                              // 📌 İlçe - Adresler (1-N) İlişkisi (HATA BURADAYDI, Restrict yaptım)
      modelBuilder.Entity<Address>()
          .HasOne(a => a.District)
          .WithMany(d => d.Addresses)
          .HasForeignKey(a => a.DistrictId)
          .OnDelete(DeleteBehavior.Restrict); // İlçe silindiğinde adreslerin DistrictId’si NULL olmasın
                                              ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                              // 📌 Kullanıcı - Siparişler (1-N) İlişkisi
      modelBuilder.Entity<OrderMarket>()
          .HasOne(o => o.AppUser)
          .WithMany(u => u.OrdersMarkets)
          .HasForeignKey(o => o.AppUserId)
          .OnDelete(DeleteBehavior.Restrict); // Kullanıcı silindiğinde siparişlerin AppUserId’si NULL olmasın
                                              // 📌 Adres - Siparişler (1-N) İlişkisi
      modelBuilder.Entity<OrderMarket>()
          .HasOne(o => o.Address)
          .WithMany(a => a.OrdersMarkets)
          .HasForeignKey(o => o.AddressId)
          .OnDelete(DeleteBehavior.SetNull); // Adres silindiğinde sipar
                                             ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                             // 📌 Kullanıcı - Favoriler (1-N) İlişkisi
      modelBuilder.Entity<Favourite>()
.HasOne(f => f.User)
.WithMany(u => u.Favourites)
.HasForeignKey(f => f.UserId)
.OnDelete(DeleteBehavior.Cascade);
      // 📌 Ürün Varyantı - Favoriler (1-N) İlişkisi
      modelBuilder.Entity<Favourite>()
          .HasOne(f => f.ProductVariant)
          .WithMany(pv => pv.Favourites) // Ürünün favori ilişkisi var
          .HasForeignKey(f => f.ProductVariantId)
          .OnDelete(DeleteBehavior.Restrict); // Ürün silinirse favoriler kalır
                                              /////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<Product>()
.HasOne(p => p.Brand)  // Ürün bir markaya ait
.WithMany(b => b.Products) // Bir markanın birden fazla ürünü olabilir
.HasForeignKey(p => p.BrandId) // BrandId yabancı anahtar
.OnDelete(DeleteBehavior.Cascade); // Marka silinirse ürünleri sil
                                   /////////////////////////////////////////////////////////////////////////////////
                                   // 🔥 Ticket ile AppUser arasındaki ilişki (Bir kullanıcı birçok ticket açabilir)
      modelBuilder.Entity<Ticket>()
          .HasOne(t => t.AppUser)
          .WithMany(u => u.Tickets)
          .HasForeignKey(t => t.UserId)
          .OnDelete(DeleteBehavior.Restrict); // Kullanıcı silinirse ticketlar silinmez
                                              // 🔥 TicketAnswer ile AppUser arasındaki ilişki (Yanıtı veren kişi)
      modelBuilder.Entity<TicketAnswer>()
          .HasOne(ta => ta.User)
          .WithMany(u => u.TicketAnswers)
          .HasForeignKey(ta => ta.UserId)
          .OnDelete(DeleteBehavior.Restrict);
      // 🔥 TicketAnswer ile Ticket arasındaki ilişki (Bir ticket, birden fazla yanıt alabilir)
      modelBuilder.Entity<TicketAnswer>()
          .HasOne(ta => ta.Ticket)
          .WithMany(t => t.TicketAnswers)
          .HasForeignKey(ta => ta.TicketId)
          .OnDelete(DeleteBehavior.Cascade);
      /////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<Ticket>()
  .HasOne(t => t.AppUser) // Ticket'in bir kullanıcısı olabilir
  .WithMany(u => u.Tickets) // Kullanıcının birden fazla Ticket'ı olabilir
  .HasForeignKey(t => t.UserId) // Foreign Key olarak UserId kullanılıyor
  .OnDelete(DeleteBehavior.Cascade); // Kullan
                                     /////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<ProductStockOfStore>()
   .HasOne(p => p.ProductVariant)
   .WithMany(v => v.ProductStockOfStores)
   .HasForeignKey(p => p.ProductVariantId)
   .OnDelete(DeleteBehavior.Restrict); // Cascade yerine Restrict kullanıldı
                                       /////////////////////////////////////////////////////////////////////////////////
                                       // Product - ProductVariant (One-to-Many)
      modelBuilder.Entity<ProductVariant>()
          .HasOne(pv => pv.Product)
          .WithMany(p => p.ProductVariants)
          .HasForeignKey(pv => pv.ProductId)
          .OnDelete(DeleteBehavior.Cascade); // Product silinirse
                                             /////////////////////////////////////////////////////////////////////////////////
      modelBuilder.Entity<ModuleOfStore>()
.HasOne(m => m.OperationType)
.WithMany(o => o.ModuleOfStores)
.HasForeignKey(m => m.OperationTypeId)
.OnDelete(DeleteBehavior.SetNull);
      //////////////////////////////////////////////////////////////////////////////////
      // City ve Store arasında bire-çok ilişki
      modelBuilder.Entity<Store>()
          .HasOne(s => s.City) // Store'un bir City ilişkisi var
          .WithMany(c => c.Stores) // City birden fazla Store ile ilişkilendirilebilir
          .HasForeignKey(s => s.CityId) // Store tablosunda CityId yabancı anahtar olarak tanımlı
          .OnDelete(DeleteBehavior.SetNull); // Silme davranışı: Şehir 
                                             //////////////////////////////////////////////////////////////////////////////////
                                             // Order ve OperationType arasında ilişki tanımlaması
      modelBuilder.Entity<Order>()
          .HasOne(o => o.OperationType)
          .WithMany(ot => ot.Orders)
          .HasForeignKey(o => o.OperationTypeId)
          .OnDelete(DeleteBehavior.SetNull); // OperationType silin
                                             //////////////////////////////////////////////////////////////////////////////////
                                             // Store -> Order (One-to-Many)
      modelBuilder.Entity<Order>()
  .HasOne(o => o.Store)
  .WithMany(s => s.Orders)
  .HasForeignKey(o => o.StoreId)
  .OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<ProductStockOfStore>()
.HasOne(ps => ps.Store)
.WithMany(s => s.ProductStockOfStores)
.HasForeignKey(ps => ps.StoreId)
.OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<ProductStockOfStore>()
.HasOne(ps => ps.Product)
.WithMany(p => p.ProductStockOfStores)
.HasForeignKey(ps => ps.ProductId)
.OnDelete(DeleteBehavior.Cascade); // Eğer bu ilişkiyi Ca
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
      modelBuilder.Entity<Notification>()
  .HasOne(n => n.AppUser)
  .WithMany(u => u.Notifications)
  .HasForeignKey(n => n.AppUserId)
  .OnDelete(DeleteBehavior.Cascade); // Kullanıcı silinirse bildirimler silinir 
                                     /////////////////////////////////////////////////////////////////////////////////
                                     // Notification ile OperationType arasındaki ilişki
      modelBuilder.Entity<Notification>()
          .HasOne(n => n.OperationType) // Notification, OperationType ile ilişkili
          .WithMany(ot => ot.Notifications) // OperationType birden fazla Notification'a sahip olabilir
          .HasForeignKey(n => n.OperationTypeId) // ForeignKey olarak OperationTypeId kullanılıyor
          .OnDelete(DeleteBehavior.SetNull); // Operation
                                             /////////////////////////////////////////////////////////////////////////////////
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
      ////////////////////////////////////////////////////////////////////////////////////////////////////
      base.OnModelCreating(modelBuilder);
      modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
      int result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

      // ignore events if no dispatcher provided
      if (_dispatcher == null) return result;

      // dispatch events only if save was successful
      var entitiesWithEvents = ChangeTracker.Entries<BaseEntity>().Select(e => e.Entity).Where(e => e.DomainEvents.Any()).ToArray();

      await _dispatcher.DispatchAndClearEvents(entitiesWithEvents);

      return result;
    }

    public override int SaveChanges()
    {
      return SaveChangesAsync().GetAwaiter().GetResult();
    }
  }
}
