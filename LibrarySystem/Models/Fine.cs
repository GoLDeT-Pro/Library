using System;

namespace LibrarySystem.Models
{
    public class Fine
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; }
        public DateTime DateIssued { get; set; }

        public int ReaderId { get; set; }
        public string ReaderName { get; set; }
        public string BookTitle { get; set; }
    }
}