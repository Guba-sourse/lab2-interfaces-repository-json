using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryContext _context;

    public BookRepository(LibraryContext context) => _context = context;

    public Book? GetById(int id) => _context.Books.Find(id);

    public IEnumerable<Book> GetAll() => _context.Books.ToList();

    public void Add(Book entity)
    {
        _context.Books.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Book entity)
    {
        _context.Books.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var book = _context.Books.Find(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }

    public IEnumerable<Book> GetByAuthor(string author)
        => _context.Books.Where(b => b.Author == author).ToList();

    public IEnumerable<Book> GetByPriceRange(decimal min, decimal max)
        => _context.Books.Where(b => b.Price >= min && b.Price <= max).ToList();

    public IEnumerable<Book> GetByYear(int year)
        => _context.Books.Where(b => b.Year == year).ToList();
}
