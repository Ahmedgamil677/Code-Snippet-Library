using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CodeSnippetLibrary.Models;
using CodeSnippetLibrary.Services;

namespace CodeSnippetLibrary.Controllers
{
    public class SnippetsController : Controller
    {
        private readonly ISnippetService _snippetService;

        public SnippetsController(ISnippetService snippetService)
        {
            _snippetService = snippetService;
        }

        public async Task<IActionResult> Index()
        {
            var snippets = await _snippetService.GetAllSnippetsAsync();
            ViewBag.Languages = await _snippetService.GetAvailableLanguagesAsync();
            return View(snippets);
        }

        [HttpPost]
        public async Task<IActionResult> Search(SnippetSearchModel searchModel)
        {
            var snippets = await _snippetService.SearchSnippetsAsync(searchModel);
            ViewBag.Languages = await _snippetService.GetAvailableLanguagesAsync();
            return View("Index", snippets);
        }

        public async Task<IActionResult> Details(int id)
        {
            var snippet = await _snippetService.GetSnippetByIdAsync(id);
            if (snippet == null)
            {
                return NotFound();
            }
            return View(snippet);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Snippet snippet)
        {
            if (ModelState.IsValid)
            {
                await _snippetService.CreateSnippetAsync(snippet);
                return RedirectToAction(nameof(Index));
            }
            return View(snippet);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var snippet = await _snippetService.GetSnippetByIdAsync(id);
            if (snippet == null)
            {
                return NotFound();
            }
            return View(snippet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Snippet snippet)
        {
            if (id != snippet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _snippetService.UpdateSnippetAsync(snippet);
                return RedirectToAction(nameof(Index));
            }
            return View(snippet);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var snippet = await _snippetService.GetSnippetByIdAsync(id);
            if (snippet == null)
            {
                return NotFound();
            }
            return View(snippet);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _snippetService.DeleteSnippetAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}