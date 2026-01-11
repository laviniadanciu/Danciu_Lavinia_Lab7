using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Danciu_Lavinia_Lab2.Models;

namespace Danciu_Lavinia_Lab2.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new Danciu_Lavinia_Lab2Context(
                serviceProvider.GetRequiredService<DbContextOptions<Danciu_Lavinia_Lab2Context>>());

            // BD a fost creata anterior
            if (context.Book.Any())
                return;

            // AUTHORS
            var sadoveanu = new Author { FirstName = "Mihail", LastName = "Sadoveanu" };
            var calinescu = new Author { FirstName = "George", LastName = "Calinescu" };
            var eliade = new Author { FirstName = "Mircea", LastName = "Eliade" };

            context.Author.AddRange(sadoveanu, calinescu, eliade);

            // BOOKS
            context.Book.AddRange(
                new Book { Title = "Baltagul", Price = 22, Author = sadoveanu },
                new Book { Title = "Enigma Otiliei", Price = 18, Author = calinescu },
                new Book { Title = "Maitreyi", Price = 27, Author = eliade }
            );
            context.Genre.AddRange(
                new Genre { Name = "Roman" },
                new Genre { Name = "Nuvela" },
                new Genre { Name = "Poezie" }
            );

            context.Customer.AddRange(
                new Customer
                {
                    Name = "Popescu Marcela",
                    Adress = "Str. Plopilor, nr. 24",
                    BirthDate = DateTime.Parse("1979-09-01")
                },
                new Customer
                {
                    Name = "Mihailescu Cornel",
                    Adress = "Str. Bucuresti, nr. 45, ap. 2",
                    BirthDate = DateTime.Parse("1969-07-08")
                }
            );

            context.SaveChanges();
        }
    }
}
