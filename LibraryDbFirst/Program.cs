using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDbFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Init();
            //GetAllBooks();
        }

        static void StateEntity(Author author)
        {
            author = new Author {
                FirstName = "Ray",
                LastName = "Bradbury"
            };
            using (LibraryEntities db = new LibraryEntities())
            {
                db.Entry(author).State = EntityState.Modified;
                db.SaveChanges();
            }
            using (LibraryEntities db = new LibraryEntities())
            {
                author = db.Author.Find(1);
                //находим автора с Id=1
                db.Entry(author).State = EntityState.Deleted;
                db.SaveChanges(); //удаляем автора с Id=1 и
                                  //выставляем его состояние в Detached
            }
            using (LibraryEntities db = new LibraryEntities())
            {
                author = db.Author.Find(1);
                //находим автора с Id=1
                db.Author.Remove(author);
                //помечаем на удаление автора с Id=1
                db.SaveChanges();
                //удаляем автора с Id=1 и выставляем его
                //состояние в Detached
            }
            using (LibraryEntities db = new LibraryEntities())
            {
                author = new Author {
                    FirstName = "Ray",
                    LastName = "Bradbury"
                };
                db.Entry(author).State = EntityState.Added;
                db.SaveChanges();
            }
            using (LibraryEntities db = new LibraryEntities())
            {
                author = new Author {
                    FirstName = "Ray",
                    LastName = "Bradbury"
                };
                db.Author.Add(author); //сущности присоединяется
                                       //к контексту, а ее состояние есть Added
                db.SaveChanges(); //сущность добавлена в БД,
                                  //а ее состояние изменяется на Unchanged
            }
            author = new Author {
                FirstName = "Ray",
                LastName = "Bradbury"
            };
            using (LibraryEntities db = new LibraryEntities())
            {
                db.Entry(author).State = EntityState.Unchanged;
                db.SaveChanges();
            }
            //создаем сущность, соответствующую существующей записи в БД
            author = new Author {
                FirstName = "Ray",
                LastName = "Bradbury"
            };
            using (LibraryEntities db = new LibraryEntities())
            {
                db.Author.Attach(author); //присоединяем
                                          //сущность к контексту БД, ее состояние есть Detached
                db.SaveChanges(); //в БД изменения не происходят,
                                  //а состояние сущности выставляется Unchanged
            }
            using (LibraryEntities db = new LibraryEntities()) //EntityState.Detached
            {
                author = new Author
                {
                    FirstName = "Ray",
                    LastName = "Bradbury"
                };
                var authorEntry = db.Entry(author); //получаем
                                                    //объект DbEntityEntry
                                                    //для созданной сущности author, чтобы посмотреть
                                                    //на состояние author
                Console.WriteLine(authorEntry.State);
            }
        }
        static void GetAllBooks()
        {
            using (LibraryEntities db =new LibraryEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                var author = (from b in db.Author
                              where (b.LastName.StartsWith("si"))
                              select b).FirstOrDefault<Author>();
                db.Entry(author).Collection("Book").Load();
                foreach (Book book in author.Book)
                {
                    Console.WriteLine("Книга: " + book.Title +
                    " цена: " + book.Price + " автор: " +
                    author.FirstName + " " + author.
                    LastName);
                }
            }
        }
        static void GetAuthors()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                var book = (from b in db.Book
                            where (b.Title.StartsWith("w"))
                            select b).FirstOrDefault<Book>();
                db.Entry(book).Reference(a => a.Author).Load();
                Console.WriteLine("Книга: " + book.Title + " цена: " +
                    book.Price + " автор: " + book.Author.FirstName + " " + book.Author.LastName);
            }
        }
        static void GetAllBooks1()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var books = (from s in db.Book. Include("Author")
                             select s).ToList<Book>();
                foreach (var a in books)
                {
                    Console.WriteLine("Книга: " + a.Title + " цена: " + a.Price + " автор: " +

                    a.Author.FirstName + " " +
                    a.Author.LastName);
                }
            }
        }
        static void GetAllBooks2()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var books = db.Book.Include("Author").
                ToList<Book>();
                foreach (var a in books)
                {
                    Console.WriteLine("Книга: " + a.Title + "; Цена: " + a.Price + "; Автор: " +
                   
                    a.Author.FirstName + " " +
                    a.Author.LastName);
                }
            }
        }
        static void Init()
        {
            Author author = new Author
            {
                FirstName = "Ray",
                LastName = "Bradbury"
            };
            AddAuthor(author);
            author = new Author
            {
                FirstName = "Harry",
                LastName = "Harrison"
            };
            AddAuthor(author);
            author = new Author
            {
                FirstName = "Clifford",
                LastName = "Simak"
            };
            AddAuthor(author);

            Publisher publisher = new Publisher
            {
                PublisherName = "Rainbow",
                Address = "Kyiv"
            };
            AddPublisher(publisher);
            publisher = new Publisher
            {
                PublisherName = "Exlibris",
                Address = "Kyiv"
            };
            AddPublisher(publisher);
            Book book = new Book
            {
                Title = "Way Station",
                IdPublisher = 1,
                IdAuthor = 4,
                Pages = 350,
                Price = 85
            };
            AddBook(book);
            book = new Book
            {
                Title = "Ring Around the Sun",
                IdPublisher = 1,
                IdAuthor = 4,
                Pages = 420,
                Price = 99
            };
            AddBook(book);
            book = new Book
            {
                Title = "The Martian Chronicles",
                IdPublisher = 2,
                IdAuthor = 2,
                Pages = 410,
                Price = 105
            };
            AddBook(book);
            book = new Book
            {
                Title = "I, Robot",
                IdPublisher = 2,
                IdAuthor = 1,
                Pages = 378,
                Price = 100
            };
            AddBook(book);
        }
        static void AddAuthor(Author author)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                Author a = db.Author.Where((x) => 
                x.FirstName == author.FirstName && x.LastName == author.LastName).FirstOrDefault();
                if (a == null)
                {
                    db.Author.Add(author);
                    db.SaveChanges();
                    Console.WriteLine("New author added:" + author.LastName);
                }
                else
                {
                    Console.WriteLine("Do you have this author");
                }

            }
        }
        static void GetAllAuthors()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = db.Author.ToList();
                foreach (var a in au)
                {
                    Console.WriteLine(a.FirstName + " " + a.LastName);
                }
            }
        }
        static Author GetAuthorByName(string fname)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var author = (from s in db.Author
                              where s.FirstName == fname
                              select s).FirstOrDefault<Author>();
                return author;
            }
        }
        static Author GetAuthorByName1(string fname)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var author = db.Author.Where((x) =>
                x.FirstName == fname).FirstOrDefault();
                return author;
            }
        }
        static Author GetAuthorById(int id)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var author = (from s in db.Author
                              where s.Id == id
                              select s).Single();
                return author;
            }
        }
        static Author GetAuthorById1(int id)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var author = db.Author.Where((x) =>
                x.Id == id).SingleOrDefault();
                return author;
            }
        }
        static void GetAllAuthorsStartWhith_A()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = (from a in db.Author
                          where a.LastName.StartsWith("A")
                          select a).ToList();
                foreach (var a in au)
                {
                    Console.WriteLine(a.FirstName + " " + a.
                    LastName);
                }
            }
        }
        static void GetAllAuthorsStartWhith_A1()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = db.Author.Where((x) =>
                x.LastName.StartsWith("A")).ToList();
                foreach (var a in au)
                {
                    Console.WriteLine(a.FirstName + " "
                    + a.LastName);
                }
            }
        }
        static void GetAllAuthorsOrderBy_LastName()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = (from a in db.Author
                          orderby
                a.LastName ascending
                          select a).ToList();
                foreach (var a in au)
                {
                    Console.WriteLine(a.FirstName + " " + a.LastName);
                }
            }
        }
        static void GetAllAuthorsOrderBy_LastName1()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = db.Author.OrderBy((x) =>
                x.LastName).ToList();
                foreach (var a in au)
                {
                    Console.WriteLine(a.FirstName + " " + a.LastName);
                }
            }
        }
        static Author GetAuthorByIdFind(int id)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = db.Author.Find(id);
                Console.WriteLine(au.FirstName + " " +
                au.LastName);
                return au;
            }
        }
        static void AddPublisher(Publisher publisher)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                Publisher a = db.Publisher.Where((x) =>
                x.PublisherName == publisher.
                PublisherName).FirstOrDefault();
                if (a == null)
                {
                    db.Publisher.Add(publisher);
                    db.SaveChanges();
                    Console.WriteLine("New publisher added: " + publisher.PublisherName);
                }
                else
                {
                    Console.WriteLine("Do you have this publisher");
                }
            }
        }
        static void AddBook(Book book)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                Book a = db.Book.Where((x) => x.Title == book.Title).FirstOrDefault();
                if (a == null)
                {
                    db.Book.Add(book);
                    db.SaveChanges();
                    Console.WriteLine("New book added:" + book.Title);
                }
                else
                {
                    Console.WriteLine("Do you have this book");
                }
            }
        }
        static void GetAllBooks3()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = db.Book.OrderBy((x) => x.Title).ToList();
                foreach (var a in au)
                {
                    Console.WriteLine("Book: " + a.Title + "; price: " + a.Price + "; author: " +
                        a.Author.FirstName + " " + a.Author.LastName);
                }
            }
        }
    }
}
