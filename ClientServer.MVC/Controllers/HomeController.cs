using System.Diagnostics;
using ClientServer.MVC.Interfaces;
using ClientServer.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClientServer.MVC.Controllers
{
    public class HomeController(IItemsRepository repository) : Controller
    {
        private readonly IItemsRepository _repository = repository;

        [HttpGet]
        public async Task<IActionResult> Index(string search, int page = 1, int pageSize = 10)
        {
            var response = await _repository.GetAllItemsAsync();
            var items = response.Data;

            if (!string.IsNullOrWhiteSpace(search))
            {
                items = items
                    .Where(i => i.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToArray();
            }

            // Total de itens após filtro
            int totalItems = items.Length;

            // Paginação
            var paginatedItems = items
                .OrderBy(i => i.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;

            return View(paginatedItems);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Item item)
        {
            if (!ModelState.IsValid)
                return View(item);

            await _repository.RegisterAsync(item);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return View(item.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Item item)
        {
            var itemUpdated = await _repository.UpdateAsync(item);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _repository.GetByIdAsync(id);

            if (!item.IsSuccess || item.Data is null)
                return NotFound();

            return View(item.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _repository.GetByIdAsync(id);

            if (!item.IsSuccess)
                return NotFound();

            return View(item.Data);
        }

        [HttpGet("Delete/Confirm/{id:int}")]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            await _repository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
