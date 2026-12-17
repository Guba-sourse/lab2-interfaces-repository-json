using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Repositories;

using var context = new LibraryContext();
context.Database.EnsureCreated();

var repo = new BookRepository(context);

repo.Add(new Book { Title = "Война и мир", Author = "Толстой", Price = 1200, Year = 1869 });
repo.Add(new Book { Title = "Преступление и наказание", Author = "Достоевский", Price = 900, Year = 1866 });

Console.WriteLine("Все книги:");
foreach (var b in repo.GetAll())
    Console.WriteLine($"{b.Id}: {b.Title} — {b.Author}, {b.Price} руб., {b.Year}");

Console.WriteLine("\nКниги Толстого:");
foreach (var b in repo.GetByAuthor("Толстой"))
    Console.WriteLine($"{b.Title}");

Console.WriteLine("\nКниги в диапазоне 800–1300:");
foreach (var b in repo.GetByPriceRange(800, 1300))
    Console.WriteLine($"{b.Title} — {b.Price}");
