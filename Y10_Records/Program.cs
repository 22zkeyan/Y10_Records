namespace Y10_Records
{
    internal class Program
    {
        //Records are not defined in a function or procedure, but inside the internal class
        struct Book //this makes the structure for a record (Book)
        {
            public string title;
            public string author;
            public string genre;
            public int pages;
            public bool book_available;

            public Book(string user_title, string user_author, string user_genre, int user_pages, bool user_bookavailable) //define the function that can be used to make a new record of the Book 
            //for parameters use different names from the above to make it clear that they're different
            {
                title = user_title; //assign each variable that was created first to the corresponding parameters in the function
                author = user_author;
                genre = user_genre;
                pages = user_pages;
                book_available = user_bookavailable;
            }
        }
        static void Records()
        {
            Book OMAM = new Book("Of Mice and Men", "John Steinbeck", "Novella", 107, true); //creates a new Book for OMAM
            Book HP = new Book("Harry Potter and the Philosopher's Stone", "J. K. Rowling", "Fantasy", 223, false);
            Book GB = new Book("Ghost Boys", "Jewell Parker Rhodes", "Historical Fiction", 224, false);
            Book MD = new Book("Moby-Dick", "Herman Melville", "Adventure", 720, true);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
