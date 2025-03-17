using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")] // Bu satır çok önemli!
  [Authorize(Roles = "SuperAdmin,CouponAdmin")]
  public class CouponsController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;
    private readonly UserManager<AppUser> _UserManager;

    public CouponsController(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
    {
      _UnitOfWork = unitOfWork;
      _UserManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
      var _result = await _UnitOfWork.Repository<Coupon>().Entities.Include(x => x.AppUser).ToListAsync();
      return View(_result);
    }



    [HttpPost]
    public async Task<IActionResult> AddCouponMulti(int day, float price, string name)
    {
      try
      {
        var allUsers = await _UserManager.Users.ToListAsync();
        if (!allUsers.Any())
        {
          return Json(new { success = false, message = "Hiçbir kullanıcı bulunamadı!" });
        }
        foreach (var user in allUsers)
        {
          var coupon = new Coupon
          {
            AppUserId = user.Id,
            Name = name, // Kupon adı eklendi
            ExpirationDate = DateTime.UtcNow.AddDays(day),
            Price = price,
            CreatedDate = DateTime.UtcNow
          };
          await _UnitOfWork.Repository<Coupon>().AddAsync(coupon);
        }
        await _UnitOfWork.Save(new CancellationToken());
        return Json(new { success = true, message = $"{allUsers.Count} kupon başarıyla eklendi!" });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
      }
    }







  }
}
