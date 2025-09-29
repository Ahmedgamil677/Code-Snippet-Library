using System.Collections.Generic;
using System.Threading.Tasks;
using CodeSnippetLibrary.Models;

namespace CodeSnippetLibrary.Services
{
    public interface ISnippetService
    {
        Task<List<Snippet>> GetAllSnippetsAsync();
        Task<Snippet> GetSnippetByIdAsync(int id);
        Task<List<Snippet>> SearchSnippetsAsync(SnippetSearchModel searchModel);
        Task<List<string>> GetAvailableLanguagesAsync();
        Task CreateSnippetAsync(Snippet snippet);
        Task UpdateSnippetAsync(Snippet snippet);
        Task DeleteSnippetAsync(int id);
    }
}