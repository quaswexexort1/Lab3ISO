using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(KursovayaaContext context)
        {
            context.Database.EnsureCreated();

            // Читатели
            if (!context.Chitatelis.Any())
            {
                var reader1 = new Chitateli
                {
                    FirstName = "Иван",
                    LastName = "Петров",
                    Address = "Москва",
                    Phone = "89991112233",
                    Email = "ivan@mail.ru"
                };

                var reader2 = new Chitateli
                {
                    FirstName = "Анна",
                    LastName = "Сидорова",
                    Address = "СПб",
                    Phone = "89994445566",
                    Email = "anna@mail.ru"
                };

                context.Chitatelis.AddRange(reader1, reader2);
                context.SaveChanges();
            }

            // Абонементы
            if (!context.AbonimentnieKartochkis.Any())
            {
                var cards = new List<AbonimentnieKartochki>
                {
                    new AbonimentnieKartochki
                    {
                        ChitatelId = 1,
                        Surname = "Петров",
                        DataAbonimenta = DateTime.Now,
                        DataVozvrataAbonimenta = DateTime.Now.AddDays(112),
                    },

                    new AbonimentnieKartochki
                    {
                        ChitatelId = 2,
                        Surname = "Сидорова",
                        DataAbonimenta = DateTime.Now,
                        DataVozvrataAbonimenta = DateTime.Now.AddDays(212),

                    }
                };

                context.AbonimentnieKartochkis.AddRange(cards);
                context.SaveChanges();
            }

            // Каталог книг
            if (!context.KatalogKnigs.Any())
            {
                var books = new List<KatalogKnig>
                {
                    new KatalogKnig
                    {
                        Author = "Толстой",
                        Title = "Война и мир",
                        Genre = "Роман",
                        Publisher = "Эксмо",
                        Year = 1869
                    },

                    new KatalogKnig
                    {
                        Author = "Булгаков",
                        Title = "Мастер и Маргарита",
                        Genre = "Роман",
                        Publisher = "АСТ",
                        Year = 1967
                    },
                    new KatalogKnig
                    {
                        Author = "Достоевский",
                        Title = "Преступление и наказание",
                        Genre = "Роман",
                        Publisher = "Азбука",
                        Year = 1866
                    },
                    new KatalogKnig
                    {
                        Author = "Гоголь",
                        Title = "Мертвые души",
                        Genre = "Поэму",
                        Publisher = "АСТ",
                        Year = 1842
                    },
                    new KatalogKnig
                    {
                        Author = "Чехов",
                        Title = "Вишневый сад",
                        Genre = "Пьеса",
                        Publisher = "Просвещение",
                        Year = 1904
                    },
                    new KatalogKnig
                    {
                        Author = "Салтыков-Щедрин",
                        Title = "История одного города",
                        Genre = "Сатира",
                        Publisher = "Терра",
                        Year = 1870
                    },
                   new KatalogKnig
                    {
                        Author = "Гоголь",
                        Title = "Ревизор",
                        Genre = "Комедия",
                        Publisher = "АСТ",
                        Year = 1836
                    },

                };

                context.KatalogKnigs.AddRange(books);
                context.SaveChanges();
            }

            // Выдача книг
            if (!context.VidachaKnigs.Any())
            {
                var issue = new VidachaKnig
                {
                    Nazvanie = "Война и мир",
                    IdKniga = 1,
                    DataVidachi = DateTime.Now,
                    DataVozvrata = DateTime.Now.AddDays(14)
                };

                var issue2 = new VidachaKnig
                {
                    Nazvanie = "Мастер и Маргарита",
                    IdKniga = 2,
                    DataVidachi = DateTime.Now,
                    DataVozvrata = DateTime.Now.AddDays(99)
                };
                context.VidachaKnigs.AddRange(issue, issue2);
                context.SaveChanges();
            }

            // Книги в наличии
            if (!context.KnigiVnalichiis.Any())
            {
                var issue1 = new KnigiVnalichii
                {
                    Nazvanie = "Война и мир",
                    IsAvailable = true
                };

                var issue2 = new KnigiVnalichii
                {
                    Nazvanie = "Мастер и Маргарита",
                    IsAvailable = true
                };

                context.KnigiVnalichiis.AddRange(issue1, issue2);
                context.SaveChanges();
            }
            // Экземпляры
            if (!context.Ekzemplyaris.Any())
            {
                var ex1 = new Ekzemplyari
                {
                    Nazvanie = "Война и мир",
                    Kolichestvo = "25"
                };

                var ex2 = new Ekzemplyari
                {
                    Nazvanie = "Мастер и Маргарита",
                    Kolichestvo = "12"
                };

                context.Ekzemplyaris.AddRange(ex1, ex2);
                context.SaveChanges();
            }

            // Админ
            if (!context.Persons.Any())
            {
                var admin = new Person
                {
                    Email = "admin@mail.ru",
                    Password = AuthOptions.GetHash("12344")
                };

                context.Persons.Add(admin);
                context.SaveChanges();
            }

        }
    }
}