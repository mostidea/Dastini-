using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using System.Xml.Linq;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Shifts.Commands;
using Shift_System.Application.Features.Shifts.Queries;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    public class HomeController : Controller
    {
        private readonly string _resourceFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Resources");
        private readonly IMediator _Mediator;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly ApplicationDbContext _DbContext;

        public HomeController(IMediator mediator, IUnitOfWork unitOfWork, ApplicationDbContext dbContext, IWebHostEnvironment env)
        {
            _resourceFolder = Path.Combine(env.WebRootPath, "Resources");
            _Mediator = mediator;
            _UnitOfWork = unitOfWork;
            _DbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //kullanıcı eğer admin mağaza ise o bilgiler profilesayfasının altında yer alıyor.
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Include(x => x.City).Include(x => x.AppUser).Where(x => x.UserId == _Userid).FirstOrDefaultAsync();
            if (_result != null)
            {
                return View(_result);
            }
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> CheckFirstLogin()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isFirstLogin = await _DbContext.Users.Where(x => x.Id == userId && x.FirstLogin != false).FirstOrDefaultAsync();
            if (isFirstLogin != null)
            {
                return Json(true);
            }
            return Json(false);
        }

        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var checkfirstLogin = await _DbContext.Users.Where(x => x.Id == _Userid).FirstOrDefaultAsync();
            ViewBag.CheckFirstLogin = checkfirstLogin.FirstLogin;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Notifications()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Notifications.Include(x => x.AppUser).Include(x => x.OperationType).Where(x => x.AppUserId == _Userid).OrderByDescending(x => x.CreatedDate).ToListAsync();
            return View(_result);
        }

        [HttpGet]
        public async Task<IActionResult> ViewDetail(Guid operationTypeId, Guid dataId, Guid notifId)
        {
            var _findType = await _DbContext.OperationTypes.FindAsync(operationTypeId);
            var _findNotifi = await _DbContext.Notifications.FindAsync(notifId);
            _findNotifi.Status = true;
            await _DbContext.SaveChangesAsync();
            if (_findType.Name == "Sipariş Tamamlandı" || _findType.Name == "Sipariş Reddedildi" || _findType.Name == "Stok Ürün Siparişi")
            {
                return Redirect("/Panel/Orders/DetailsById/" + _findNotifi.DataId);
            }
            else if (_findType.Name == "Talep Yanıtlandı" || _findType.Name == "Yeni Talep")
            {
                return Redirect("/Panel/Ticket/Details/" + _findNotifi.DataId);
            }
            return Redirect("");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteNotification(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notification = await _DbContext.Notifications.Include(x => x.AppUser)
                            .Include(x => x.OperationType).FirstOrDefaultAsync(x => x.Id == id && x.AppUserId == userId);
            if (notification == null)
            {
                return Json(new { succeeded = false, message = Messages.Data_Not_Found_TR });
            }
            _DbContext.Notifications.Remove(notification);
            await _DbContext.SaveChangesAsync();
            return Json(new { succeeded = true, message = Messages.Deleted_Success_TR });
        }

        [HttpGet]
        public IActionResult GetUnReadNotificationCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var count = _DbContext.Notifications.Count(x => x.AppUserId == userId && x.Status != true);
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetCities()
        {
            using (var connection = DapperContext.CreateConnection()) // Dapper kullanımı
            {
                string sql = "SELECT Id, Name FROM Cities";
                var citiesList = await connection.QueryAsync<City>(sql);

                return Json(citiesList);
            }
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }



        [HttpGet]
        public IActionResult PaymentSuccess()
        {
            return View();
        }

        [HttpGet]
        public IActionResult PaymentFailed()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Deneme()
        {
            return View();
        }











        [HttpPost]
        public IActionResult SetLanguage(string culture)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30) }
                );
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public IActionResult AddLanguage([FromBody] LanguageDto model)
        {
            if (string.IsNullOrEmpty(model.Code) || string.IsNullOrEmpty(model.Name))
            {
                return BadRequest(new { success = false, message = "Dil kodu ve adı boş olamaz!" });
            }

            string newLanguageFile = Path.Combine(_resourceFolder, $"SharedResource.{model.Code}.resx");

            if (System.IO.File.Exists(newLanguageFile))
            {
                return BadRequest(new { success = false, message = "Bu dil zaten mevcut!" });
            }

            XDocument doc = new XDocument(
                new XElement("root",
                    new XElement("data",
                        new XAttribute("name", "example_key"),
                        new XAttribute(XNamespace.Xml + "space", "preserve"),
                        new XElement("value", "Bu yeni dil için bir örnek")
                    )
                )
            );
            doc.Save(newLanguageFile);

            return Ok(new { success = true, message = "Yeni dil eklendi!" });
        }

        [HttpPost]
        public IActionResult DeleteLanguage([FromBody] DeleteLanguageDto model)
        {
            if (string.IsNullOrEmpty(model.Code))
                return BadRequest(new { success = false, message = "Dil kodu boş olamaz!" });

            string resxPath = Path.Combine(_resourceFolder, $"SharedResource.{model.Code}.resx");

            if (!System.IO.File.Exists(resxPath))
                return NotFound(new { success = false, message = "Belirtilen dil bulunamadı!" });

            System.IO.File.Delete(resxPath);
            return Ok(new { success = true, message = "Dil başarıyla silindi!" });
        }

        [HttpGet]
        public IActionResult ResourceKeys()
        {
            var supportedCultures = GetAvailableLanguagesFromResx();

            if (!supportedCultures.Any())
            {
                return NotFound("Hiçbir dil bulunamadı!");
            }

            ViewBag.SupportedCultures = supportedCultures;

            var resources = GetAllResources(supportedCultures);
            return View(resources);
        }

        private List<string> GetAvailableLanguagesFromResx()
        {
            if (!Directory.Exists(_resourceFolder))
                return new List<string>();

            var resxFiles = Directory.GetFiles(_resourceFolder, "SharedResource.*.resx");

            return resxFiles
                .Select(file => Path.GetFileNameWithoutExtension(file).Split('.')[1])
                .ToList();
        }

        private Dictionary<string, Dictionary<string, string>> GetAllResources(List<string> cultures)
        {
            var resourceDict = new Dictionary<string, Dictionary<string, string>>();

            foreach (var culture in cultures)
            {
                string resxPath = Path.Combine(_resourceFolder, $"SharedResource.{culture}.resx");

                if (!System.IO.File.Exists(resxPath))
                {
                    continue;
                }

                XDocument doc = XDocument.Load(resxPath);
                foreach (var data in doc.Descendants("data"))
                {
                    string key = data.Attribute("name")?.Value;
                    string value = data.Element("value")?.Value ?? "";

                    if (!resourceDict.ContainsKey(key))
                    {
                        resourceDict[key] = new Dictionary<string, string>();
                    }

                    resourceDict[key][culture] = value;
                }
            }

            return resourceDict;
        }

        [HttpPost]
        public IActionResult UpdateResource([FromBody] UpdateResourceDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.Key) || model.Values == null || model.Values.Count == 0)
                return BadRequest(new { success = false, message = "Key ve değerler boş olamaz!" });

            UpdateOrAddResource(model.Key, model.Values);
            return Ok(new { success = true, message = "Başarıyla Güncellendi!" });
        }

        private void UpdateOrAddResource(string key, Dictionary<string, string> values)
        {
            foreach (var entry in values)
            {
                string culture = entry.Key;
                string value = entry.Value;
                string resxPath = Path.Combine(_resourceFolder, $"SharedResource.{culture}.resx");

                if (!System.IO.File.Exists(resxPath))
                {
                    throw new FileNotFoundException($"Dil dosyası bulunamadı: {resxPath}");
                }

                XDocument doc = XDocument.Load(resxPath);
                var node = doc.Root.Elements("data").FirstOrDefault(e => e.Attribute("name")?.Value == key);

                if (node != null)
                {
                    node.Element("value").Value = value;
                }
                else
                {
                    doc.Root.Add(new XElement("data",
                        new XAttribute("name", key),
                        new XAttribute(XNamespace.Xml + "space", "preserve"),
                        new XElement("value", value)
                    ));
                }
                doc.Save(resxPath);
            }
        }
        [HttpPost]
        public IActionResult AddResource([FromBody] UpdateResourceDto model)
        {
            if (string.IsNullOrEmpty(model.Key) || model.Values == null || model.Values.Count == 0)
            {
                return BadRequest(new { success = false, message = "Key ve değerler boş olamaz!" });
            }

            foreach (var entry in model.Values)
            {
                string culture = entry.Key;
                string value = entry.Value;
                string resxPath = Path.Combine(_resourceFolder, $"SharedResource.{culture}.resx");

                XDocument doc;
                if (System.IO.File.Exists(resxPath))
                {
                    doc = XDocument.Load(resxPath);
                }
                else
                {
                    doc = new XDocument(new XElement("root"));
                }

                var existingNode = doc.Root.Elements("data").FirstOrDefault(e => e.Attribute("name")?.Value == model.Key);
                if (existingNode != null)
                {
                    existingNode.Element("value").Value = value;
                }
                else
                {
                    doc.Root.Add(new XElement("data",
                        new XAttribute("name", model.Key),
                        new XAttribute(XNamespace.Xml + "space", "preserve"),
                        new XElement("value", value)
                    ));
                }

                doc.Save(resxPath);
            }

            return Ok(new { success = true, message = "Key başarıyla eklendi!" });
        }

        [HttpPost]
        public IActionResult DeleteResource([FromBody] DeleteResourceDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.Key))
                return BadRequest(new { success = false, message = "Key boş olamaz!" });

            bool deleted = false;

            foreach (var culture in GetAvailableLanguagesFromResx())
            {
                string resxPath = Path.Combine(_resourceFolder, $"SharedResource.{culture}.resx");

                if (!System.IO.File.Exists(resxPath))
                    continue;

                XDocument doc = XDocument.Load(resxPath);
                var node = doc.Root.Elements("data").FirstOrDefault(e => e.Attribute("name")?.Value == model.Key);
                if (node != null)
                {
                    node.Remove();
                    doc.Save(resxPath);
                    deleted = true;
                }
            }

            if (!deleted)
                return NotFound(new { success = false, message = "Belirtilen key bulunamadı!" });

            return Ok(new { success = true, message = "Key başarıyla silindi!" });
        }

        [HttpGet]
        public IActionResult GetAvailableLanguages()
        {
            var supportedCultures = GetAvailableLanguagesFromResx(); // Resx dosyalarından dilleri çek

            var languages = supportedCultures.Select(culture => new
            {
                Code = culture,
                Name = new CultureInfo(culture).NativeName // Kullanıcının kendi dilinde görüntülenecek
            }).ToList();

            return Json(languages);
        }


        // DTO'lar
        public class DeleteResourceDto
        {
            public string Key { get; set; }
        }

        public class DeleteLanguageDto
        {
            public string Code { get; set; }
        }

        public class LanguageDto
        {
            public string Code { get; set; }
            public string Name { get; set; }
        }

        public class UpdateResourceDto
        {
            public string Key { get; set; }
            public Dictionary<string, string> Values { get; set; }
        }






        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<IActionResult> AddShift([FromBody] CreateShiftCommand command)
        {
            var result = await _Mediator.Send(command);
            return Json(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetShift(Guid id)
        {
            var _shift = await _UnitOfWork.Repository<ShiftList>().GetByIdAsync(id);
            if (_shift != null)
            {
                return Json(_shift);
            }
            return BadRequest();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateShift([FromBody] UpdateShiftCommand command)
        {
            var result = await _Mediator.Send(command);
            return Json(result);
        }
        [HttpGet]
        public async Task<ActionResult> Deleteshift(Guid id)
        {
            var result = await _Mediator.Send(new DeleteShiftCommand(id));
            return Json(result);
        }
        [HttpPost]
        public async Task<ActionResult> DeleteForSelected([FromBody] List<Guid> ids)
        {
            var results = ids.Select(async id =>
            {
                var result = await _Mediator.Send(new DeleteShiftCommand(id));
                return new
                {
                    Id = id,
                    Success = result.Succeeded,
                    result.Message,
                };
            }).ToList();
            var resolvedResults = await Task.WhenAll(results);
            return Json(new { success = true, results = resolvedResults });
        }
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<GetAllShiftsDto>>> GetShiftsWithPagination([FromQuery] GetShiftsWithPaginationQuery query)
        {
            var result = new GetShiftsWithPaginationValidator().Validate(query);
            return result.IsValid
                ? Json(await _Mediator.Send(query))
                : BadRequest(result.Errors.Select(x => x.ErrorMessage).ToList());
        }
        [HttpPost]
        public async Task<IActionResult> GetShiftsWithPaginationDynamic([FromBody] DynamicQuery query)
        {
            return Json(await _Mediator.Send(new GetShiftsDinamik(query)));
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(ErrorViewModel model)
        {
            return View(new ErrorViewModel { Message = model.Message, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            //return View(new ErrorViewModel { Message = h,RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
