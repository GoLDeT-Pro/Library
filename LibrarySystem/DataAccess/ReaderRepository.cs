using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using LibrarySystem.Models;

namespace LibrarySystem.DataAccess
{
    public class ReaderRepository
    {
        public List<Reader> GetAll()
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                return db.Query<Reader>("select * from Readers order by FullName").ToList();
            }
        }

        public List<Reader> Search(string searchText)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select * from Readers 
                               where FullName like @search or StudentId like @search 
                               order by FullName";
                return db.Query<Reader>(sql, new { search = $"%{searchText}%" }).ToList();
            }
        }

        public Reader GetById(int id)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                return db.QueryFirstOrDefault<Reader>("select * from Readers where Id = @Id", new { Id = id });
            }
        }

        public void Add(Reader reader)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                if (!string.IsNullOrEmpty(reader.StudentId))
                {
                    var existing = db.QueryFirstOrDefault<Reader>(
                        "select Id from Readers where StudentId = @StudentId", new { reader.StudentId });
                    if (existing != null)
                        throw new Exception("Читатель с таким номером студенческого билета уже существует");
                }

                string sql = @"insert into Readers (FullName, StudentId, Phone, Email, RegistrationDate) 
                       values (@FullName, @StudentId, @Phone, @Email, @RegistrationDate)";
                db.Execute(sql, reader);
            }
        }

        public void Update(Reader reader)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                if (!string.IsNullOrEmpty(reader.StudentId))
                {
                    var existing = db.QueryFirstOrDefault<Reader>(
                        "select Id from Readers where StudentId = @StudentId and Id != @Id",
                        new { reader.StudentId, reader.Id });
                    if (existing != null)
                        throw new Exception("Читатель с таким номером студенческого билета уже существует");
                }

                string sql = @"update Readers set FullName = @FullName, StudentId = @StudentId, Phone = @Phone, 
                       Email = @Email, RegistrationDate = @RegistrationDate where Id = @Id";
                db.Execute(sql, reader);
            }
        }

        public void Delete(int id)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                int activeLoans = db.ExecuteScalar<int>(
                    "select count(*) from Loans where ReaderId=@Id and ReturnDate is null",
                    new { Id = id });

                int unpaidFines = db.ExecuteScalar<int>(
                    @"select count(*) from Fines f 
                    join Loans l on f.LoanId = l.Id 
                    where l.ReaderId=@Id and f.Paid=0",
                    new { Id = id });

                if (activeLoans > 0 || unpaidFines > 0)
                    throw new Exception("Нельзя удалить читателя: есть книги или долги");

                db.Execute("delete from Readers where Id=@Id", new { Id = id });
            }
        }
    }
}
