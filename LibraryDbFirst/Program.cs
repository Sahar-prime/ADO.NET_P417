using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDbFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Author author = new Author
            {
                FirstName = "Isaac",
                LastName = "Azimov"
            };
            AddAuthor(author);
            GetAllAuthors();
        }
        static void AddAuthor(Author author)
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                db.Author.Add(author);
                db.SaveChanges();
                Console.WriteLine("New author added:" +
                author.LastName);
            }
        }
        static void GetAllAuthors()
        {
            using (LibraryEntities db = new LibraryEntities())
            {
                var au = db.Author.ToList();
                foreach (var a in au)
                {
                    Console.WriteLine(a.FirstName + " " +
                    a.LastName);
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
    }
}
