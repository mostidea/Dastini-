using Microsoft.AspNetCore.Mvc;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  public class ReportsController : Controller
  {


    //mağazam bayi anasayfa
    [HttpGet] 
    public IActionResult Index()
    {
      return View();
    }


    //burası stok sipariş raporları
    [HttpGet]
    public IActionResult Orders()
    {
      return View();
    }



    //burası müşteri sipariş raporları
    [HttpGet]
    public IActionResult CustomerOrders()
    {
      return View();
    }


  }
}
