namespace Assignment._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?

            ///Compiler Error meaning  the code will not run
            ///because private keyword only  work for a specific place in the Book class
            ///And wont work outside of it 
            #endregion

            #region Q2
            //Book myBook = new Book();
            //Console.WriteLine(myBook.copiesInStock);
            //yes it compiles
            //The internal keyword makes the field accessible to any code inside the same assembly
            #endregion

            #region Q3
            //Book myBook = new Book();

            //myBook.title ="Hello";
            //Console.WriteLine(myBook.title);
            #endregion

            #region Q4
            //Book myBook = new Book();

            //myBook.BookGenre = Genre.Science;
            //Console.WriteLine(myBook.BookGenre);
            #endregion

            #region Q5
            //int fictionValue = (int)Genre.Fiction;
            //int nonFictionValue = (int)Genre.NonFiction;
            //int scienceValue = (int)Genre.Science;
            //Console.WriteLine(fictionValue);
            //Console.WriteLine(nonFictionValue);
            //Console.WriteLine(scienceValue);
            #endregion

            #region Q6
            //int genreNumber = 1;
            //Genre myGenre = (Genre)genreNumber;
            //Console.WriteLine(myGenre);
            #endregion

            #region Q7
            //Genre genre = Genre.Fiction;
            //string genreString = genre.ToString();
            //Console.WriteLine(genreString);
            #endregion

            #region Q8
            //string genreText = "Science";
            //Genre myGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(myGenre);
            #endregion

            #region Q9
            //string genreText = "Mystery";
            //if (Enum.TryParse(genreText, out Genre result))
            //{

            //    Console.WriteLine(result);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown genre");
            //}
            #endregion
            }

    }
    class Book 
    {
        public string title;
        internal int copiesInStock = 5;
        public Genre BookGenre { get; set; }

    }
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
}
