using LibraryApp.Models;

namespace LibraryApp.Repositories;

public interface IBookRepository : IRepository<Book>
{
    IEnumerable<Book> GetByAuthor(string author);
    IEnumerable<Book> GetByPriceRange(decimal min, decimal max);
    IEnumerable<Book> GetByYear(int year);
}
