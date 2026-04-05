using Dapper;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace LibrarySystem.DataAccess
{
    public class LoanRepository
    {
        private BookRepository bookRepo = new BookRepository();
        private FineRepository fineRepo = new FineRepository();

        public bool HasUnpaidFines(int readerId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select count(*) from Fines f
                               join Loans l on f.LoanId = l.Id
                               where l.ReaderId = @ReaderId and f.Paid = 0";
                return db.ExecuteScalar<int>(sql, new { ReaderId = readerId }) > 0;
            }
        }

        public bool IssueBook(Loan loan)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                var book = db.QueryFirstOrDefault<Book>(
                    "select * from Books where Id=@Id", new { Id = loan.BookId });

                if (book == null || book.AvailableCopies <= 0)
                    return false;

                if (HasUnpaidFines(loan.ReaderId))
                    throw new Exception("У читателя есть неоплаченные штрафы");

                string sql = @"insert into Loans (BookId, ReaderId, LoanDate, DueDate)
                               values (@BookId, @ReaderId, @LoanDate, @DueDate)";
                db.Execute(sql, loan);

                bookRepo.DecAvCopies(loan.BookId);

                return true;
            }
        }
        
        public Loan GetById(int id)
        {

            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select l.*, b.Title as BookTitle, r.FullName as ReaderName 
                               from Loans l 
                               join Books b on l.BookId = b.Id
                               join Readers r on l.ReaderId = r.Id 
                               where l.Id = @Id";
                return db.QueryFirstOrDefault<Loan>(sql, new { Id = id });
            }
        }

        public List<Loan> GetActiveLoansByReader(int readerId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select l.*, b.Title as BookTitle, r.FullName as ReaderName 
                               from Loans l 
                               join Books b on l.BookId = b.Id 
                               join Readers r on l.ReaderId = r.Id 
                               where l.ReaderId = @ReaderId and l.ReturnDate is null 
                               order by l.LoanDate desc";
                return db.Query<Loan>(sql, new { ReaderId = readerId }).ToList();
            }
        }

        public void ReturnBookWithFine(int loanId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                var loan = GetById(loanId);
                if (loan == null) return;

                DateTime returnDate = DateTime.Now;

                int overdueDays = 0;
                if (returnDate > loan.DueDate)
                    overdueDays = (returnDate - loan.DueDate).Days;

                db.Execute("update Loans set ReturnDate=@ReturnDate where Id=@Id",
                    new { ReturnDate = returnDate, Id = loanId });

                bookRepo.IncAvCopies(loan.BookId);

                if (overdueDays > 0)
                {
                    decimal amount = overdueDays * 10;

                    fineRepo.CreateFine(new Fine
                    {
                        LoanId = loanId,
                        Amount = amount,
                        Paid = false,
                        DateIssued = DateTime.Now
                    });

                    MessageBox.Show("Читатель просрочил книгу, штраф: " + amount);
                }
            }
        }
    }
}
