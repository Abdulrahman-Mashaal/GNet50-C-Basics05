using System;
using System.Collections.Generic;
using System.Text;

namespace Session05.Models
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
    internal class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }


    }
}
