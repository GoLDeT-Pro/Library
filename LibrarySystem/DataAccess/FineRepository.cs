using Dapper;
using LibrarySystem.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LibrarySystem.DataAccess
{
    public class FineRepository
    {
        public void CreateFine(Fine fine)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"insert into Fines (LoanId, Amount, Paid, DateIssued)
                               values (@LoanId, @Amount, @Paid, @DateIssued)";
                db.Execute(sql, fine);
            }
        }

        public List<Fine> GetAllFines()
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select f.*, r.Id as ReaderId, r.FullName as ReaderName, b.Title as BookTitle 
                               from Fines f 
                               join Loans l on f.LoanId = l.Id 
                               join Readers r on l.ReaderId = r.Id
                               join Books b on l.BookId = b.Id 
                               order by f.DateIssued desc";
                return db.Query<Fine>(sql).ToList();
            }
        }

        public void PayFine(int fineId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                db.Execute("update Fines set Paid = 1 where Id = @Id", new { Id = fineId });
            }
        }

        public decimal GetTotalUnpaidFine(int readerId)
        {
            using (IDbConnection db = DatabaseHelper.GetConnection())
            {
                string sql = @"select sum(f.Amount) from Fines f 
                       join Loans l on f.LoanId = l.Id
                       where l.ReaderId = @ReaderId and f.Paid = 0";

                return db.ExecuteScalar<decimal?>(sql, new { ReaderId = readerId }) ?? 0;
            }
        }
    }
}