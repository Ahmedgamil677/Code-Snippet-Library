using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CodeSnippetLibrary.Models;
using CodeSnippetLibrary.Data;

namespace CodeSnippetLibrary.Services
{
    public class SnippetService : ISnippetService
    {
        private readonly ApplicationDbContext _context;

        public SnippetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Snippet>> GetAllSnippetsAsync()
        {
            return await _context.Snippets
                .Where(s => s.IsPublic)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();
        }

        public async Task<Snippet> GetSnippetByIdAsync(int id)
        {
            return await _context.Snippets.FindAsync(id);
        }

        public async Task<List<Snippet>> SearchSnippetsAsync(SnippetSearchModel searchModel)
        {
            var query = _context.Snippets.Where(s => s.IsPublic);

            if (!string.IsNullOrEmpty(searchModel.SearchTerm))
            {
                query = query.Where(s => s.Title.Contains(searchModel.SearchTerm) ||
                                        s.Description.Contains(searchModel.SearchTerm) ||
                                        s.Code.Contains(searchModel.SearchTerm));
            }

            if (!string.IsNullOrEmpty(searchModel.Language))
            {
                query = query.Where(s => s.Language == searchModel.Language);
            }

            if (!string.IsNullOrEmpty(searchModel.Author))
            {
                query = query.Where(s => s.Author.Contains(searchModel.Author));
            }

            return await query.OrderByDescending(s => s.CreatedDate).ToListAsync();
        }

        public async Task<List<string>> GetAvailableLanguagesAsync()
        {
            return await _context.Snippets
                .Where(s => s.IsPublic)
                .Select(s => s.Language)
                .Distinct()
                .OrderBy(l => l)
                .ToListAsync();
        }

        public async Task CreateSnippetAsync(Snippet snippet)
        {
            snippet.CreatedDate = DateTime.Now;
            snippet.ModifiedDate = DateTime.Now;
            
            _context.Snippets.Add(snippet);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSnippetAsync(Snippet snippet)
        {
            snippet.ModifiedDate = DateTime.Now;
            _context.Snippets.Update(snippet);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSnippetAsync(int id)
        {
            var snippet = await _context.Snippets.FindAsync(id);
            if (snippet != null)
            {
                _context.Snippets.Remove(snippet);
                await _context.SaveChangesAsync();
            }
        }
    }
}