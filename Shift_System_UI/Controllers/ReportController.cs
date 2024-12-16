using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    public class ReportController : Controller
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly IMapper _Mapper;
        private readonly IMediator _Mediator;
        private readonly ApplicationDbContext _DbContext;

        public ReportController(UserManager<AppUser> userManager, ApplicationDbContext dbContext, IMediator mediator, IMapper mapper)
        {
            _UserManager = userManager;
            _DbContext = dbContext;
            _Mediator = mediator;
            _Mapper = mapper;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
