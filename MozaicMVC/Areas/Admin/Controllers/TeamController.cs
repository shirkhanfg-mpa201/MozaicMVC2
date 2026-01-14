using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MozaicMVC.Contexts;
using MozaicMVC.Helpers;
using MozaicMVC.Models;
using MozaicMVC.ViewModels.TeamViewModels;
using NuGet.Common;

namespace MozaicMVC.Areas.Admin.Controllers
{
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string folderPath;

        public TeamController(AppDbContext context,IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            folderPath = Path.Combine(_environment.WebRootPath,"images");
        }

        public IActionResult Index()
        {

            var team = _context.Teams.Select(x => new TeamGetVM()
            {
                Name=x.Name,
                Description=x.Description,
                ImageUrl=x.ImageUrl,
                PositionName= x.Position.Name
            }).ToListAsync();
            return View(team);
        }

        [HttpGet]

        public async Task<IActionResult> Create()
        {
            await SendPositionWithViewBag();
            return View();
        }

        private async Task SendPositionWithViewBag()
        {
            var position = await _context.Positions.ToListAsync();
            ViewBag.Positions = position;
        }

        [HttpPost]
        public async Task<IActionResult> Create(TeamCreateVM vm) {

            if (!ModelState.IsValid) return View(vm);

            var isExsistPosition = await _context.Positions.AnyAsync(x=> x.Id == vm.PositionId);

            if (!isExsistPosition) {
                ModelState.AddModelError("PositionId","This position not found");
                return View(vm);
            }


            if (vm.ImageUrl.CheckSize(2)) {
                ModelState.AddModelError("ImageUrl","Must be greater than 2mb");
                return View(vm);
            }

            if (!vm.ImageUrl.CheckType("image")) {
                ModelState.AddModelError("ImageUrl","Must be an image type");
                return View(vm);
            }
            string uniqueFileName = await vm.ImageUrl.FileUploadAsync(folderPath);


            Team team = new() { 
            Name=vm.Name,
            Description=vm.Description,
            ImageUrl=uniqueFileName,
            PositionId=vm.PositionId

            
            };

           await _context.Teams.AddAsync(team);

            _context.SaveChanges();
            return View();
        }

    }
}
