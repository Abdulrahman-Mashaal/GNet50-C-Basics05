using Session05.Models;

namespace Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //-Q01. Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            Book book = new Book();
            Console.WriteLine(book.password);
            //When trying to access the private password field from Main, a compilation error occurs because private members can only be accessed within their containing class.
            //This is an example of Encapsulation, which protects data from direct external access.
            #endregion
        }
    }
}
