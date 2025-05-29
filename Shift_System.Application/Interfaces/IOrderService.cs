using System.Linq.Expressions;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Orders;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
  public class OrderDetailHeaderDto
  {
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; }
    public string StoreName { get; set; }
    public string FullName { get; set; }
    public string Address { get; set; }
    public string DistrictName { get; set; }
    public string CityName { get; set; }
    public string NeighbourhoodName { get; set; }
    public string TaxNumber { get; set; }
    public string TaxOffice { get; set; }
    public bool? IsPaid { get; set; }
    public Guid? OperationTypeId { get; set; }
    public string OperationTypeName { get; set; }
    public string RejectedAnswer { get; set; }
    public string Description { get; set; }
    public DateTime? CreatedDate { get; set; }
    public decimal? TotalPrice { get; set; }
    public decimal? TotalPriceVatFree { get; set; }
  }

  public class OrderDetailItemDto
  {
    public string ProductName { get; set; }
    public string ProductCode { get; set; }
    public string Color { get; set; }
    public string Size { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? Subtotal { get; set; }

    public string ImageUrl { get; set; }
  }
  public class OrderDetailViewModel
  {
    public OrderDetailHeaderDto Header { get; set; }
    public List<OrderDetailItemDto> Items { get; set; }
  }

  public interface IOrderService
  {
    Task<Result<Guid>> ConfirmOrder(Guid orderId);
    Task<(List<Order> Orders, int TotalItems, int TotalPages, int CurrentPage)> GetOrdersAsync(string dateFilter = "", int page = 1, string searchQuery = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc");
    Task<Result<Guid>> RejectOrderAsync(Guid id, string rejectedAnswer);
    Task<Result<Guid>> AddOrderAsync(string? description);
    Task<OrderDetailViewModel> GetOrderDetailsByIdDtoAsync(Guid id);
  }

  public class OrderService : IOrderService
  {
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHubContext<NotificationHub> _HubContext;
    private readonly IHttpContextAccessor _HttpContextAccessor;
    private readonly IMediator _Mediator;
    private readonly IUserLogSaveService _UserLogSaveService;
    public OrderService(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext, IHttpContextAccessor httpContextAccessor, IMediator mediator, IUserLogSaveService userLogSaveService)
    {
      _unitOfWork = unitOfWork;
      _HubContext = hubContext;
      _HttpContextAccessor = httpContextAccessor;
      _Mediator = mediator;
      _UserLogSaveService = userLogSaveService;
    }

    public async Task<Result<Guid>> ConfirmOrder(Guid orderId)
    {
      var _findOrder = await _unitOfWork.Repository<Order>().Entities
          .FirstOrDefaultAsync(o => o.Id == orderId);
      if (_findOrder == null)
      {
        return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
      }

      var _findDetails = await _unitOfWork.Repository<OrderDetail>().Entities
          .Where(x => x.OrderId == _findOrder.Id)
          .ToListAsync();

      foreach (var detail in _findDetails)
      {
        // 🔹 Mağaza stoğuna ekle
        var existingStock = await _unitOfWork.Repository<ProductStockOfStore>().Entities
            .FirstOrDefaultAsync(x => x.ProductId == detail.ProductId
                                    && x.ProductVariantId == detail.ProductVariantId
                                    && x.StoreId == _findOrder.StoreId);

        if (existingStock != null)
        {
          existingStock.Quantity += detail.Quantity; // Stok artır
        }
        else
        {
          var _addModel = new ProductStockOfStore()
          {
            ProductId = detail.ProductId,
            ProductVariantId = detail.ProductVariantId,
            StoreId = _findOrder.StoreId,
            Quantity = detail.Quantity,
          };
          await _unitOfWork.Repository<ProductStockOfStore>().AddAsync(_addModel);
        }

        // ✅ **Ana Stoktan Düşme İşlemi (ProductVariant üzerinden)**
        var productVariant = await _unitOfWork.Repository<ProductVariant>().Entities
            .FirstOrDefaultAsync(x => x.Id == detail.ProductVariantId);
        if (productVariant != null)
        {
          productVariant.Stock -= detail.Quantity; // **Ana Stoktan düş**
          if (productVariant.Stock < 0) productVariant.Stock = 0; // Negatif stok olmasın
          await _unitOfWork.Repository<ProductVariant>().UpdateAsync(productVariant);
        }
      }

      _findOrder.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderCompletedOperationTypeId);

      var storeOwnerId = await _unitOfWork.Repository<Store>().Entities
          .Where(x => x.Id == _findOrder.StoreId)
          .Select(x => x.UserId)
          .FirstOrDefaultAsync();

      string _MessageCompare = _findOrder.OrderNumber + " numaralı " + Messages.OrderConfirmNotification;

      var _notifiDto = new Notification
      {
        Description = _MessageCompare,
        AppUserId = Guid.Parse(storeOwnerId).ToString(),
        DataId = _findOrder.Id,
        OperationTypeId = Guid.Parse(StaticValueHelpers.NewStockOrderOperationTypeId),
      };

      await _unitOfWork.Repository<Notification>().AddAsync(_notifiDto);
      await _unitOfWork.Save(new CancellationToken());

      // 🔹 Anlık bildirim gönder
      await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _MessageCompare);

      return await Result<Guid>.SuccessAsync(_findOrder.Id, Messages.OrderConfirmed);
    }

    public async Task<(List<Order> Orders, int TotalItems, int TotalPages, int CurrentPage)> GetOrdersAsync(string dateFilter = "", int page = 1, string searchQuery = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc")
    {
      var user = _HttpContextAccessor.HttpContext.User;
      string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
      bool isSuperAdmin = user.IsInRole("SuperAdmin");
      bool isOrdersAdmin = user.IsInRole("OrdersAdmin");

      var ordersQuery = _unitOfWork.Repository<Order>().Entities.Include(o => o.OperationType).AsQueryable();

      if (!isSuperAdmin && !isOrdersAdmin)
      {
        var storeId = _unitOfWork.Repository<Store>().Entities
            .Where(s => s.UserId == userId)
            .Select(s => s.Id)
            .FirstOrDefault();

        if (storeId != Guid.Empty)
        {
          ordersQuery = ordersQuery.Where(o => o.StoreId == storeId);
        }
      }

      if (!string.IsNullOrWhiteSpace(searchQuery))
      {
        ordersQuery = ordersQuery.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      ordersQuery = dateFilter switch
      {
        "daily" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddDays(-1)),
        "weekly" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddDays(-7)),
        "monthly" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddMonths(-1)),
        "3months" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddMonths(-3)),
        _ => ordersQuery
      };

      Dictionary<string, Expression<Func<Order, object>>> sortingColumns = new()
            {
                { "OrderNumber", o => o.OrderNumber },
                { "TotalPrice", o => o.TotalPrice },
                { "OperationTypeName", o => o.OperationType.Name },
                { "CreatedDate", o => o.CreatedDate },
                { "IsPaid", o => o.IsPaid }
            };

      if (!sortingColumns.ContainsKey(sortColumn))
      {
        sortColumn = "CreatedDate";
      }

      ordersQuery = sortOrder.ToLower() == "asc"
          ? ordersQuery.OrderBy(sortingColumns[sortColumn])
          : ordersQuery.OrderByDescending(sortingColumns[sortColumn]);

      int totalItems = await ordersQuery.CountAsync();
      int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

      if (page < 1) page = 1;
      if (totalPages == 0) totalPages = 1;
      if (page > totalPages) page = totalPages;

      var orders = await ordersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      return (orders, totalItems, totalPages, page);
    }

    public async Task<OrderDetailViewModel> GetOrderDetailsByIdDtoAsync(Guid orderId)
    {
      var user = _HttpContextAccessor.HttpContext.User;
      bool isSuperAdmin = user.IsInRole("SuperAdmin");
      bool isOrdersAdmin = user.IsInRole("OrdersAdmin");

      Order order = null;

      if (isSuperAdmin || isOrdersAdmin)
      {
        order = await _unitOfWork.Repository<Order>().Entities
          .Include(o => o.Store).ThenInclude(s => s.AppUser)
          .Include(o => o.Store).ThenInclude(s => s.City)
          .Include(o => o.Store).ThenInclude(s => s.District)
          .Include(o => o.Store).ThenInclude(s => s.Neighbourhood)
          .Include(o => o.OperationType)
          .FirstOrDefaultAsync(o => o.Id == orderId);
      }
      else
      {
        string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        var store = await _unitOfWork.Repository<Store>().Entities
          .Include(s => s.AppUser)
          .Include(s => s.City)
          .Include(s => s.District)
          .Include(s => s.Neighbourhood)
          .FirstOrDefaultAsync(s => s.UserId == userId);

        if (store == null)
          return null;

        order = await _unitOfWork.Repository<Order>().Entities
          .Include(o => o.Store).ThenInclude(s => s.AppUser)
          .Include(o => o.Store).ThenInclude(s => s.City)
          .Include(o => o.Store).ThenInclude(s => s.District)
          .Include(o => o.Store).ThenInclude(s => s.Neighbourhood)
          .Include(o => o.OperationType)
          .FirstOrDefaultAsync(o => o.Id == orderId && o.StoreId == store.Id);

        if (order == null)
          return null;
      }

      var header = new OrderDetailHeaderDto
      {
        OrderId = order.Id,
        OrderNumber = order.OrderNumber,
        StoreName = order.Store?.Name,
        FullName = order.Store?.AppUser?.FullName,
        Address = order.Store?.Address,
        DistrictName = order.Store?.District?.Name,
        CityName = order.Store?.City?.Name,
        NeighbourhoodName = order.Store?.Neighbourhood?.Name,
        TaxNumber = order.Store?.TaxNumber,
        TaxOffice = order.Store?.TaxOffice,
        Description = order.Description,
        CreatedDate = order.CreatedDate,
        TotalPriceVatFree = order.TotalPriceVatFree,
        TotalPrice = order.TotalPrice,
        IsPaid = order.IsPaid,
        OperationTypeName = order.OperationType?.Name,
        OperationTypeId = order.OperationTypeId ?? Guid.Empty,
        RejectedAnswer = order.RejectedAnswer
      };

      var items = await _unitOfWork.Repository<OrderDetail>().Entities
        .Where(d => d.OrderId == order.Id)
        .Include(d => d.Product).ThenInclude(p => p.ProductImages)
        .Include(d => d.ProductVariant)
        .Select(d => new OrderDetailItemDto
        {
          ProductName = d.Product.Name,
          ProductCode = d.ProductVariant.Code,
          Color = d.ProductVariant.Color,
          Size = d.ProductVariant.Size,
          Quantity = d.Quantity,
          UnitPrice = d.UnitPrice,
          Subtotal = d.UnitPrice * d.Quantity,
          ImageUrl = d.Product.ProductImages.Where(x => x.Showcase == true).Select(x => x.ImageUrl).FirstOrDefault()
        }).ToListAsync();

      return new OrderDetailViewModel
      {
        Header = header,
        Items = items
      };
    }

    public async Task<Result<Guid>> RejectOrderAsync(Guid id, string rejectedAnswer)
    {
      var _findOrder = await _unitOfWork.Repository<Order>().Entities.FirstAsync(x => x.Id == id);
      if (_findOrder == null)
      {
        return await Result<Guid>.FailureAsync("Sipariş bulunamadı.");
      }

      var storeOwnerId = await _unitOfWork.Repository<Store>().Entities
          .Where(x => x.Id == _findOrder.StoreId)
          .Select(x => x.UserId)
          .FirstOrDefaultAsync();

      string _messageCompare = $"{_findOrder.OrderNumber} numaralı stok siparişiniz reddedildi.";

      _findOrder.RejectedAnswer = rejectedAnswer;
      _findOrder.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderRejectedOperationTypeId);

      var _dtoNotifi = new Notification
      {
        Description = _messageCompare,
        DataId = id,
        OperationTypeId = Guid.Parse(StaticValueHelpers.OrderRejectedOperationTypeId),
        AppUserId = storeOwnerId,
      };

      await _unitOfWork.Repository<Notification>().AddAsync(_dtoNotifi);
      await _unitOfWork.Save(new CancellationToken());

      await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _messageCompare);
      await _unitOfWork.Save(new CancellationToken());

      return await Result<Guid>.SuccessAsync(id, Messages.OrderRejected);
    }

    public async Task<Result<Guid>> AddOrderAsync(string? description)
    {
      var user = _HttpContextAccessor.HttpContext.User;
      string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

      var store = await _unitOfWork.Repository<Store>().Entities
          .FirstOrDefaultAsync(x => x.UserId == userId);

      if (store == null)
      {
        return await Result<Guid>.FailureAsync("Mağaza bulunamadı.");
      }

      var basket = _HttpContextAccessor.HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
      if (basket == null || !basket.Any())
      {
        return await Result<Guid>.FailureAsync("Sepet boş.");
      }

      var createOrderCommand = new CreateOrderCommand
      {
        StoreId = store.Id,
        Description = description,
        OrderDetails = basket.Select(item => new CreateOrderDetailDto
        {
          ProductVariantId = item.ProductVariantId,
          ProductId = item.ProductId,
          Quantity = item.Quantity
        }).ToList()
      };

      var result = await _Mediator.Send(createOrderCommand);

      if (result.Succeeded)
      {
        _HttpContextAccessor.HttpContext.Session.Remove("Basket");
      }

      await _UserLogSaveService.SaveLog(userId, Guid.Parse(StaticValueHelpers.NewStockOrderOperationTypeId));

      return result;
    }

  }
}
