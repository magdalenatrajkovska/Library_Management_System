using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Library.Service.External
{
    public class OpenLibraryBookDto
    {
        public string Title { get; set; } = string.Empty;
        public List<OpenLibraryAuthorDto> Authors { get; set; } = new();

        public string? FirstAuthorKey =>
            Authors.FirstOrDefault()?.Key;
    }

    public class OpenLibraryAuthorDto
    {
        public string Key { get; set; } = string.Empty;
    }

    public class OpenLibraryClient
    {
        private readonly HttpClient _httpClient;

        public OpenLibraryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // po naslov
        public async Task<string?> GetBookTitleByIsbnAsync(string isbn)
        {
            var book = await GetBookByIsbnAsync(isbn);
            return book?.Title;
        }

        // po isbn
        public async Task<OpenLibraryBookDto?> GetBookByIsbnAsync(string isbn)
        {
            var url = $"https://openlibrary.org/isbn/{isbn}.json";

            try
            {
                return await _httpClient.GetFromJsonAsync<OpenLibraryBookDto>(url);
            }
            catch
            {
                return null;
            }
        }

        // avtor
        public async Task<string?> GetAuthorNameAsync(string authorKey)
        {
            var url = $"https://openlibrary.org{authorKey}.json";

            try
            {
                using var stream = await _httpClient.GetStreamAsync(url);
                using var doc = await JsonDocument.ParseAsync(stream);
                return doc.RootElement.GetProperty("name").GetString();
            }
            catch
            {
                return null;
            }
        }
    }
}
