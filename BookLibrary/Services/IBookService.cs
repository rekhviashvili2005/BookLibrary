using BookLibrary.Models;

namespace BookLibrary.Services
{
 
        public interface IBookService
        {
            Task<(IEnumerable<Book> Books, int TotalCount)> GetBooksAsync(
                    string? searchTerm,
                    string? genre,
                    int? year,
                    string sortBy,
                    bool sortDescending,
                    int page,
                    int pageSize);

            Task<Book?> GetBookByIdAsync(int id);
            Task<Book> CreateBookAsync(Book book);
            Task<Book> UpdateBookAsync(Book book);
            Task<bool> DeleteBookAsync(int id);
            Task<IEnumerable<string>> GetGenresAsync();
            Task<IEnumerable<int>> GetPublishedYearsAsync();

            Task<bool> ToggleReadStatusAsync(int id);


            Task<(int Total, int Read, int Unread)> GetStatsAsync();

            Task<Book?> GetRandomUnreadBookAsync();

           Task<(IEnumerable<Book> Books, int TotalCount)> GetUnreadBooksAsync(
                string sortBy,
                bool sortDescending,
                int page,
                int pageSize);
        

    }
    
}
