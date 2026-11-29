

using Bookreader;
using BookReader.Models;
namespace BookReader.Repositories
{
    public class BookRepository
    {
        private readonly DatabaseService _database;
       
        public BookRepository(DatabaseService database)
        {
            _database=database;
        }
        public async Task<List<Book>> GetAllAsync()
        {
            return await _database.Database
          .Table<Book>()
          .ToListAsync();
        }
        public async Task<bool> ExistsAsync(string filePath)
        {
            return await _database.Database
                .Table<Book>()
                .Where(x => x.FilePath == filePath)
                 .FirstOrDefaultAsync() != null;
        }
        public async Task SetStatusAsync(Guid id, BookStatus status)
        {
            var book = await GetByIdAsync(id);

            if (book == null)
                return;

            book.Status = status;

            await UpdateAsync(book);
        }

       
        public async Task<List<Book>> GetVisibleBooksAsync()
        {
            return await _database.Database
                .Table<Book>()
                .Where(x => x.Status == BookStatus.Visible)
                .OrderBy(x => x.Title)
                .ToListAsync();
        }
        public async Task AddAsync(Book book)
        {
            await _database.Database.InsertOrReplaceAsync(book);
                    
        }
        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _database.Database
                    .Table<Book>()
                    .FirstOrDefaultAsync(x => x.Id == id);

        }
        public async Task<Book?> GetByFilePathAsync(string filePath)
        {
            return await _database.Database
                .Table<Book>()
                .FirstOrDefaultAsync(x => x.FilePath == filePath);
        }

 
        public async Task UpdateAsync(Book book)
        {
            await _database.Database.UpdateAsync(book);
        }

    }
}
