using BookLibrary.Data;
using BookLibrary.Models;
using Microsoft.EntityFrameworkCore;
using MudBlazor;

namespace BookLibrary.Services
{
    public class BookService : IBookService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IDbContextFactory<AppDbContext> contextFactory,
            ILogger<BookService> logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }

        public async Task<(IEnumerable<Book> Books, int TotalCount)> GetBooksAsync( //Models.Books meweraa
            string? searchTerm,
            string? genre,
            int? year,
            string sortBy = "Title",
            bool sortDescending = false,
            int page = 1,
            int pageSize = 9) // აქ 8 ეწერა
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Books.AsQueryable();


            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(b =>
                     b.Title.ToLower().Contains(term) ||
                     b.Author.ToLower().Contains(term) ||
                     b.Genre.ToLower().Contains(term));
            }


            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(b => b.Genre == genre);

            if (year.HasValue)
                query = query.Where(b => b.PublishedYear == year.Value);

            var totalCount = await query.CountAsync();

            query = sortBy switch
            {
                "Author" => sortDescending
                    ? query.OrderByDescending(b => b.Author)
                    : query.OrderBy(b => b.Author),
                "PublishedYear" => sortDescending
                    ? query.OrderByDescending(b => b.PublishedYear)
                    : query.OrderBy(b => b.PublishedYear),
                "Genre" => sortDescending
                    ? query.OrderByDescending(b => b.Genre)
                    : query.OrderBy(b => b.Genre),
                _ => sortDescending
                    ? query.OrderByDescending(b => b.Title)
                    : query.OrderBy(b => b.Title),
            };

            var books = await query
                .Skip((page -1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return (books, totalCount);
        }




        public async Task<Book?> GetBookByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Books.FindAsync(id);

        }

        public async Task<Book> CreateBookAsync(Book book)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            book.CreatedAt = DateTime.UtcNow;
            context.Books.Add(book);
            await context.SaveChangesAsync();
            _logger.LogInformation("წიგნი დაემატა: {Title}", book.Title);
            return book;
        }

        public async Task<Book> UpdateBookAsync(Book book)
        {
           
            await using var context = await _contextFactory.CreateDbContextAsync();
            book.UpdatedAt = DateTime.UtcNow;
            context.Books.Update(book);
            await context.SaveChangesAsync();
            _logger.LogInformation("წიგნი განახლდა: {Title}", book.Title);
            return book;
        }
        public async Task<bool> DeleteBookAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var book = await context.Books.FindAsync(id);
            if (book == null) return false;

            context.Books.Remove(book);
            await context.SaveChangesAsync();
            _logger.LogInformation("წიგნი წაიშალა Id {Id}", id); //$
            return true;

        }

        public async Task<IEnumerable<string>> GetGenresAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Books
                .Select(book => book.Genre)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();
        }

        public async Task<IEnumerable<int>> GetPublishedYearsAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Books
                .Select(b => b.PublishedYear)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();
        }




        public async Task<bool> ToggleReadStatusAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var book = await context.Books.FindAsync(id);
            if (book == null) return false;

            book.IsRead = !book.IsRead;
            book.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            return true;
        }


        public async Task<(int Total, int Read, int Unread)> GetStatsAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var total = await context.Books.CountAsync();
            var read = await context.Books.CountAsync(b => b.IsRead);
            return (total, read, total - read);

        }

        public async Task<Book?> GetRandomUnreadBookAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var unreadBooks = await context.Books
                .Where(b => !b.IsRead)
                .ToListAsync();

            if (!unreadBooks.Any()) return null;

            var random = new Random();
            return unreadBooks[random.Next(unreadBooks.Count)];
        }

        public async Task<(IEnumerable<Book> Books, int TotalCount)> GetUnreadBooksAsync(
            string sortBy = "Title",
            bool sortDescending = false,
            int page = 1,
            int pageSize = 8)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Books
                .Where(b => !b.IsRead)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            query = sortBy switch
            {
                "Author" => sortDescending
                    ? query.OrderByDescending(b => b.Author)
                    : query.OrderBy(b => b.Author),
                "PublishedYear" => sortDescending
                    ? query.OrderByDescending(b => b.PublishedYear)
                    : query.OrderBy(b => b.PublishedYear),

                _ => sortDescending
                    ? query.OrderByDescending(b => b.Title)
                    : query.OrderBy(b => b.Title),
            };


            var books = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return(books, totalCount);
        }
    }
}
