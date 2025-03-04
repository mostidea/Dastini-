using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    public class OrdersController : Controller
    {
        private readonly IOrderService _OrderService;
        private readonly IHubContext<NotificationHub> _HubContext;
        private readonly IUnitOfWork _UnitOfWork;
        
        public OrdersController(IOrderService orderService, IHubContext<NotificationHub> hubContext, IUnitOfWork unitOfWork)
        {
            _OrderService = orderService;
            _HubContext = hubContext;
            _UnitOfWork = unitOfWork;
        }

        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        [HttpGet]
        public async Task<IActionResult> Index(string dateFilter = "", int page = 1, string searchQuery = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc")
        {
            var result = await _OrderService.GetOrdersAsync(dateFilter, page, searchQuery, pageSize, sortColumn, sortOrder);
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.TotalItems = result.TotalItems;
            ViewBag.SearchQuery = searchQuery;
            ViewBag.PageSize = pageSize;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            ViewBag.DateFilter = dateFilter;
            return View(result.Orders);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        public async Task<IActionResult> DetailsById(Guid id)
        {
            var orderDetails = await _OrderService.GetOrderDetailsByIdAsync(id);
            return View(orderDetails);
        }

        [HttpGet]
        [Authorize(Roles = "Dealer")]
        public async Task<IActionResult> AddOrder(string? _description)
        {
            var result = await _OrderService.AddOrderAsync(_description);
            return Json(result);
        }

        [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
        [HttpGet]
        public async Task<IActionResult> ConfirmOrder(Guid id)
        {
            var result = await _OrderService.ConfirmOrder(id);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
        public async Task<IActionResult> ConfirmOrderPaid(Guid id)
        {
            var _findOrder = await _UnitOfWork.Repository<Order>().Entities.FirstAsync(x => x.Id == id);
            _findOrder.IsPaid = true;
            await _UnitOfWork.Repository<Order>().UpdateAsync(_findOrder);
            await _UnitOfWork.Save(new CancellationToken());
            return Json(new { success = true, message = Messages.PaymentSuccess });
        }

        [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
        [HttpGet]
        public async Task<IActionResult> RejectOrder(Guid id, string rejectedAnswer)
        {
            var result = await _OrderService.RejectOrderAsync(id, rejectedAnswer);
            if (!result.Succeeded)
            {
                return Json(new { success = false, message = Messages.Operation_Failed_TR });
            }
            return Json(new { success = true, message = Messages.OrderRejected });
        }

    }
}
