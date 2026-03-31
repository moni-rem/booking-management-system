using System;
using System.Collections.Generic;
using System.Text;

namespace bookManagementSystem.book
{
    public class book
    {
        public int bookid {  get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public int booktotal { get; set; }

        public book(){}
        public book(int bookid, string title, string author, int booktotal)
        {
            this.bookid = bookid;
            this.title = title;
            this.author = author;
            this.booktotal = booktotal;
        }
    }
}

