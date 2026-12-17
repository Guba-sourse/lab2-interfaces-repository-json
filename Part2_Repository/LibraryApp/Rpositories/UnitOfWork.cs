using LibraryApp.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

public class UnitOfWork : IDisposable
{
    private readonly LibraryContext _context;
    private IBookRepository? _books;

    public UnitOfWork(LibraryContext context) => _context = context;

    public IBookRepository Books => _books ??= new BookRepository(_context);

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}
