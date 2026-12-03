using Microsoft.VisualBasic;
using Session05.Models;
using System.Drawing;
using System.Security.AccessControl;

namespace Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //-Q01. Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            Book book = new Book();
            //Console.WriteLine(book.password);
            //When trying to access the private password field from Main, a compilation error occurs because private members can only be accessed within their containing class.
            //This is an example of Encapsulation, which protects data from direct external access.
            #endregion
            #region Question 2
            //-Q02. Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?Why ?

            //Console.WriteLine(book.copiesInStock);
            //Yes, it compiles successfully because internal members are accessible from any class within the same assembly.
            //Since Book and Program belong to the same assembly, Main can access copiesInStock.

            #endregion
            #region Question 3
            //-Q03. Add a public string Title; field to Book. Set it and print it from Main.
            //book.Title = "C# Basics";
            //Console.WriteLine(book.Title);

            //It compiles successfully because Title is declared as public, which allows it to be accessed and modified from outside the Book class.
            #endregion
            #region Question 4
            //-Q04. Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.

            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion
            #region Question 5
            //-Q05. Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion
            #region Question 6
            //-Q06. Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre genreValue = (Genre)genreNumber;
            //Console.WriteLine(genreValue);
            #endregion
            #region Question 7
            //-Q07. Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());

            #endregion
            #region Question 8
            //-Q8. Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
            //string genreText = "Science";
            //Genre genreValue = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(genreValue);
            #endregion
            #region Question 9
            //-Q9. Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.
            string genreText2 = "Mystery";
            if (Enum.TryParse(genreText2, out Genre genreValue2))
            {
                Console.WriteLine(genreValue2);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
