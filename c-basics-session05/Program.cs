namespace c_basics_session05
{

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            Console.WriteLine("Add a private string password = \"secret\"; " +
                "field to a Book class. Try to print it from Main\r\n(outside the class). What happens, and why?");

            Book book = new Book();
            //Console.WriteLine(book.password);
            //Can not acces on private access modfire out side tha class

            #endregion

            #region Q2

            Console.WriteLine("Add an internal int copiesInStock = 5; " +
                "field to Book. Print it from Main. Does it compile?\r\nWhy?");
            Console.WriteLine(book.copiesInStock);
//          you can access for internal access modifire in tha same Preoject



            #endregion

            #region Q3
            Console.WriteLine("Add a public string Title; field to Book. Set it and print it from Main.\r\n");
            book.Title="Math";
            Console.WriteLine(book.Title);
            #endregion

            #region Q4
            Console.WriteLine("Declare an enum Genre { Fiction, NonFiction, Science }." +
                " Add a Genre property to Book,\r\nassign it Genre.Science, and print it.\r\n");

            book.Title = "Math";
            book.Genre = Genre.Science;

            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Genre: {book.Genre}");



            #endregion

            #region Q5
            Console.WriteLine("Using the Genre enum above," +
                " print the underlying int value of\r\nGenre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int");
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);


            #endregion


            #region Q6

            Console.WriteLine("Given int genreNumber = 1;, " +
                "cast it into a Genre value and print the result.\r\n");
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);


            #endregion

            #region Q7

            Console.WriteLine("Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.\r\n");

            string genreName = genre.ToString();

            Console.WriteLine(genreName);
            #endregion

            #region Q8
            Console.WriteLine("Given string genreText = \"Science\";," +
                " convert it into a Genre value using Enum.Parse() and\r\nprint the result.");

            string genreText = "Science";

            Genre genre1 = Enum.Parse<Genre>(genreText);

            Console.WriteLine(genre1);
            #endregion
            #region Q9
            Console.WriteLine("Given string genreText = \"Mystery\"; (not a valid Genre value), " +
                "use Enum.TryParse() to\r\nattempt the conversion. Print \"Unknown genre\" if it fails");

             genreText = "Mystery";

            if (Enum.TryParse<Genre>(genreText, out  genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            #endregion


        }
    }
}
