using Dapper;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LibrarySystem.DataAccess
{

    public class BookRepository
    {

        public List<Book> GetAll()
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                return db.Query<Book>("select * from Books order by Title").ToList();
            }
        }

        public List<Book> Search(string searchText)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select * from Books 
                               where Title like @search OR Author like @search or ISBN like @search 
                               order by Title";
                return db.Query<Book>(sql, new { search = $"%{searchText}%" }).ToList();
            }
        }


        public Book GetById(int id)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                return db.QueryFirstOrDefault<Book>("select * from Books where Id = @Id", new { Id = id });
            }

        }

        public void Add(Book book)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {  
                if (!string.IsNullOrEmpty(book.ISBN))
                {
                    var existing = db.QueryFirstOrDefault<Book>(
                        "select Id from Books where ISBN = @ISBN", new { book.ISBN });
                    if (existing != null)
                        throw new Exception("Книга с таким ISBN уже существует");
                }

                string sql = @"insert into Books (Title, Author, ISBN, Year, TotalCopies, AvailableCopies) 
                     values (@Title, @Author, @ISBN, @Year, @TotalCopies, @AvailableCopies)";
                db.Execute(sql, book);
            }
        }

        public void Update(Book book)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                if (!string.IsNullOrEmpty(book.ISBN))
                {
                    var existing = db.QueryFirstOrDefault<Book>(
                        "select Id from Books where ISBN = @ISBN and Id != @Id",
                        new { book.ISBN, book.Id });
                    if (existing != null)
                        throw new Exception("Книга с таким ISBN уже существует");
                }

                string sql = @"update Books set Title = @Title, Author = @Author, ISBN = @ISBN, Year = @Year, 
                    TotalCopies = @TotalCopies, AvailableCopies = @AvailableCopies where Id = @Id";
                db.Execute(sql, book);
            }
        }


        public void Delete(int id)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                int activeLoans = db.ExecuteScalar<int>(
                    "select count(*) from Loans where BookId = @Id and ReturnDate is null",
                    new { Id = id });

                if (activeLoans > 0)
                    throw new Exception("Книга выдана и не может быть удалена");

                db.Execute("delete from Books where Id = @Id", new { Id = id });
            }
        }


        public void DecAvCopies(int bookId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                db.Execute("update Books set AvailableCopies = AvailableCopies - 1 where Id = @Id and AvailableCopies > 0", new { Id = bookId });
            }
        }


        public void IncAvCopies(int bookId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                db.Execute("update Books set AvailableCopies = AvailableCopies + 1 where Id = @Id and AvailableCopies > 0", new { Id = bookId });
            }
        }
    }
}