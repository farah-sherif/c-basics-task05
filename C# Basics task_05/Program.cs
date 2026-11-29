using System.IO;
using System.Numerics;

namespace C__Basics_task_05
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01
            Book book = new Book();
            // Console.WriteLine(book.password);

            // it gives Compilation error.
            //password is private field that can only be accessed inside its own class.


            // Q02
            Console.WriteLine(book.copiesInStock);
            // It Compiles successfully
            // because internal allows the field to be accessed
            // from any class within the same assembly(project).

            // Q03
            book.Title = "Clean Code";

            Console.WriteLine(book.Title);
            
            // Q04
            book.BookGenre = Genre.Science;
            Console.WriteLine(book.BookGenre);

            // Q05
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            // Q06
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);

            // Q07
            Genre _genre = Genre.Fiction;

            string result = _genre.ToString();

            Console.WriteLine(result);

            // Q08
            string genreText = "Science";

            Genre genre2 = (Genre)Enum.Parse(typeof(Genre), genreText);

            Console.WriteLine(genre2);

            // Q09

            string _genreText = "Mystery";

            if (Enum.TryParse(_genreText, out Genre genre1))
            {
                Console.WriteLine(genre1);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }
}