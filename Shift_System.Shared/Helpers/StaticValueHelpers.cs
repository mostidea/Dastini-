namespace Shift_System.Shared.Helpers
{
  public static class StaticValueHelpers
  {
    public const string CookieTokenName = "JWTToken";
    public const string ContentType = "application/json";
    public const string ApiClientName = "ApiClient";
    public const string LoginPath = "/Account/Login/";
    public const string AccessDeniedPath = "/Auth/AccessDenied/";
    public const string PageNotFoundPath = "/Auth/Page404/";
    public const string UseExceptionHandler = "/Home/Error";
    public const string PolicyAndOriginName = "AllowSpecificOrigins";
    public const string WithOriginUrl = "";
    public const string WithOriginUrls = "";
    public const string Save = "Kaydet";
    public const string Add = "Ekle";
    public const string Edit = "Düzenle";
    public const string Update = "Güncelle";
    public const string Products = "Ürünler";
    public const string ProductAdd = "Ürün Ekle";
    public const string ProductAddWithXML = "XML Ürün Ekle";
    public const string ProductUpdate = "Ürün Güncelle";
    public const string Orders = "Siparişler";
    public const string Images = "Görseller";
    public const string NoImages = "Görsel Bulunamadı";
    public const string Description = "Açıklama";
    public const string Price = "Fiyat";
    public const string Category = "Kategori";
    public const string CategoryAdd = "Kategori Ekle";
    public const string SubCategory = "Alt Kategori";
    public const string SubCategoryAdd = "Alt Kategori Ekle";
    public const string CategoryAndSubCategory = "Kategoriler & Alt Kategoriler";
    public const string BannerAdd = "Banner Ekle";
    public const string Banners = "Bannerlar";
    public const string SliderAdd = "Slider Ekle";
    public const string ModuleAdd = "Modül Ekle";
    public const string Modules = "Modüller";
    public const string AssignModulesToStore = "Mağazalara Modül Ata";
    public const string Module = "Modül Adı";
    public const string Username = "Kullanıcı Adı";
    public const string FullName = "Ad Soyad";
    public const string Users = "Kullanıcılar";
    public const string UserAdd = "Kullanıcı Ekle";
    public const string Stores = "Mağazalar";
    public const string Basket = "Sepet";
    public const string XMLFileEdit = "XML Dosyası Düzenle";
    public const string StoreName = "Mağaza Adı";
    public const string StoreInfo = "Mağaza Bilgileri";
    public const string InformationUpdateRequests = "Bilgi Güncelleme Talepleri";
    public const string StoreNotFound = "Mağaza Bilgisi Bulunamadı";
    public const string Display = "Görünüm";
    public const string Authority = "Yetkiler";
    public const string Campaigns = "Kampanyalar";
    public const string Subscriptions = "Abonelikler";
    public const string SearchProduct = "Ürün Arama Ekranı";
    public const string Brands = "Markalar";
    ///////
    /// // Genel Ayarlar
    public const string AppName = "Shift System";
    public const string AppVersion = "1.0.0";
    public const string DateFormat = "dd/MM/yyyy";
    public const string DateTimeFormat = "dd/MM/yyyy HH:mm";
    public const string CurrencySymbol = "₺";
    // Mesajlar
    public const string SuccessMessage = "İşlem başarıyla tamamlandı";
    public const string ErrorMessage = "Bir hata oluştu, lütfen tekrar deneyiniz";
    public const string UnauthorizedMessage = "Bu işlem için yetkiniz yok";
    public const string NotFoundMessage = "Aradığınız içerik bulunamadı";
    // Rotalar ve URL'ler
    public const string LogoutPath = "/Account/Logout/";
    public const string RegisterPath = "/Account/Register/";
    public const string ProfilePath = "/Account/Profile/";
    public const string ResetPasswordPath = "/Account/ResetPassword/";
    // Kullanıcı ve Yetki
    public const string AdminRole = "Admin";
    public const string SuperAdminRole = "SuperAdmin";
    public const string UserRole = "User";
    public const string GuestRole = "Guest";
    // Veritabanı ve API Ayarları
    public const string DefaultConnectionString = "DefaultConnection";
    public const string ApiBaseUrl = "https://api.shiftsystem.com/";
    public const string AuthTokenHeaderName = "Authorization";
    public const string BearerTokenPrefix = "Bearer ";
    // E-posta ve Bildirimler
    public const string DefaultEmailSender = "noreply@shiftsystem.com";
    public const string EmailSubjectTemplate = "{0} - Shift System";
    public const string EmailBodyTemplate = "Merhaba {0},\n\n{1}\n\nShift System Ekibi";
    // UI Metinleri
    public const string Home = "Ana Sayfa";
    public const string Settings = "Ayarlar";
    public const string Search = "Arama";
    public const string Filter = "Filtrele";
    public const string Delete = "Sil";
    public const string Cancel = "İptal Et";
    public const string Confirm = "Onayla";
    public const string Back = "Geri";
    public const string Next = "İleri";
    public const string Submit = "Gönder";
    public const string Reset = "Sıfırla";
    // Raporlar
    public const string Reports = "Raporlar";
    public const string SalesReport = "Satış Raporu";
    public const string InventoryReport = "Stok Raporu";
    public const string RevenueReport = "Gelir Raporu";
    // Ürün ve Kategoriler
    public const string ProductDetails = "Ürün Detayları";
    public const string ProductDelete = "Ürün Sil";
    public const string Categories = "Kategoriler";
    public const string SubCategories = "Alt Kategoriler";
    public const string CategoryDelete = "Kategori Sil";
    public const string AddToBasket = "Sepete Ekle";
    // Diğer
    public const string TermsAndConditions = "Şartlar ve Koşullar";
    public const string PrivacyPolicy = "Gizlilik Politikası";
    public const string Support = "Destek";
    public const string FAQ = "Sıkça Sorulan Sorular";
    public const string ContactUs = "Bize Ulaşın";
    public const string AboutUs = "Hakkımızda";
    // Hata Kodları
    public const string Error400 = "Hatalı istek (400)";
    public const string Error401 = "Yetkisiz giriş (401)";
    public const string Error403 = "Erişim engellendi (403)";
    public const string Error404 = "Sayfa bulunamadı (404)";
    public const string Error500 = "Sunucu hatası (500)";


    public const string OrderWaitingOperationTypeId = "4A34AE67-9B15-4CB7-A477-08DD4054B2A4";
    public const string OrderRejectedOperationTypeId = "278A2E33-8BA7-465F-A478-08DD4054B2A1";
    public const string OrderCompletedOperationTypeId = "278A2E33-8BA7-465F-A478-08DD4054B2A4";
    public const string NewStockOrderOperationTypeId = "69d9d78a-c71e-4ee7-a8f5-44325a7b792a";


    public const string TicketAnsweredOperationTypeId = "8E263287-E71B-4DAB-8C6D-D82CCE820B28";
    public const string NewTicketOperationTypeId = "443C06C8-B35A-4078-8380-B808256263AC";
    public const string CloseTicketOperationTypeId = "89DBD569-4806-47A1-837B-88E741BC2338";


    public const string ExtendModuleOperationTypeId = "4b697d6f-56b5-4293-65eb-08dd4766adc6";
    public const string StopModuleOperationTypeId = "02a85b97-44bf-468e-a851-cc25491f0b08";


    public const string CreateReportOperationTypeId = "d9ef41ff-0496-4558-835d-1c4c939316ad";
    public const string ChanePasswordOperationTypeId = "df349b7f-b381-4232-a3d8-5f849b2f1137";
    public const string EMailChangeOperationTypeId = "6951d4fe-fa4c-45de-aa26-66eceb9a531f";
    public const string EMailConfirmOperationTypeId = "e2013deb-9d3e-4524-a303-2f126084a096";


    public const string ForgotPasswordOperationTypeId = "c68be210-d2a0-4c0c-9b59-243ceab471a1";


    public const string OrderShippedOperationTypeId = "9d4e4ae8-dfc6-4337-8f50-e337f697a642";
    public const string OrderDeliveredOperationTypeId = "7fb4376e-f855-428c-821e-792df14b0f8c";
    public const string OrderReturnOperationTypeId = "12b387ed-5a9d-41cf-a544-76e724b0f869";
    public const string OrderPrepearingOperationTypeId = "da6ff73b-34a2-4ab3-bc75-7770db15d4e4";
    public const string NewMarketOrderOperationTypeId = "58e30261-cf7e-4695-9cb0-ac2c21cfb19e";


  }
}
