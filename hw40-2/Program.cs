using Microsoft.EntityFrameworkCore;
using System.Text;

public class Program
{
    static async Task Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        using (var db = new AppDbContext())
        {
            // асинхронність, круто та?
            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();

            var author = new Author
            {
                Name = "віталя",
                Books =
                [
                    new Book {
                        Title = "принципи проектування жизні"
                    },

                    new Book {
                        Title = "хед фьорст ява"
                    }
                ]
            };

            var publisher = new Publisher
            {
                Name = "ксд",
                Address = new Address {
                    City = "франківськ",
                    Street = "рандомна вулиця"
                }
            };

            author.Books[0].Publishers.Add(publisher);

            db.Authors.Add(author);
            await db.SaveChangesAsync();
        }

        using (var db = new AppDbContext())
        {
            var authorsWithBooks = await db.Authors
                .Include(a => a.Books)
                    .ThenInclude(b => b.Publishers)
                .AsNoTracking()
                .ToListAsync();

            foreach (var author in authorsWithBooks)
            {
                Console.WriteLine($"автор: {author.Name}");
                foreach (var book in author.Books)
                {
                    Console.WriteLine($" - книжечка: {book.Title}");
                    foreach (var publisher in book.Publishers)
                    {
                        Console.WriteLine($"   видавництво: {publisher.Name} ({publisher.Address.City})");
                    }
                }
            }

        }

    }
}
