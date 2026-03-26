using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadach5
{
    public class Book
    {
        public string title = "Неизвестно";
        public int pages;

        public void GetInfo()
        {
            Console.WriteLine($"Книга: [{title}], страниц: [{pages}]");
        }
    }
}