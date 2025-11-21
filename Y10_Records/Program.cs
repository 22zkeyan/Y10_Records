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
            Book UsersBook; //initialise a blank record

            //giving the blank record data
            Console.WriteLine("What be-eth the title of-eth thine booke?");
            UsersBook.title = Console.ReadLine()!;
            Console.WriteLine("Who be-eth the author of-eth thine booke?");
            UsersBook.author = Console.ReadLine()!;
            Console.WriteLine("What be-eth the genre of-eth thine booke?");
            UsersBook.genre = Console.ReadLine()!;
            Console.WriteLine("What be-eth the number of pages of-eth thine booke?");
            UsersBook.pages = Convert.ToInt32(Console.ReadLine()!);
            Console.WriteLine("What be-eth the availability of-eth thine booke?");
            if (Console.ReadLine()! == "Yes")
            {
                UsersBook.book_available = true;
            }
            else
            {
                UsersBook.book_available = false;
            }

            Book[] librarby = { OMAM, HP, GB, MD, UsersBook }; //creates an array of data type Book, with all the other records
            //the below is the same thing as the above, but the above is better
            Book[] librarby2 = new Book[5];
            librarby2[0] = OMAM;
            librarby2[1] = HP;
            librarby2[2] = GB;
            librarby2[3] = MD;
            librarby2[4] = UsersBook;

            librarby2[4].title = Console.ReadLine()!; //another way of assigning data to an attribute    

            foreach (Book b in librarby)
            {
                Console.WriteLine(b.title);
            }


            Console.WriteLine($"{OMAM.title} has {OMAM.pages} pages");
        }

        struct Dog
        {
            public double height;
            public double weight;
            public string name;
            public string fur_col;
            public int age;
            public string breed;

            public Dog(double height_given, double weight_given, string name_given, string fur_col_given, int age_given, string breed_given)
            {
                height = height_given;
                weight = weight_given;
                name = name_given;
                fur_col = fur_col_given;
                age = age_given;
                breed = breed_given;
            }
        }
        struct MenuItem
        {
            public string name;
            public string desc;
            public double price;
            public string[] ingredients;
        }
        struct Spaceships
        {
            public string name;
            public double speed;
            public double fuel_cap;
            public int members;

            public Spaceships(string name_given, double speed_given, double fuel_cap_given, int members)
            {
                name = name_given;
                speed = speed_given;
                fuel_cap = fuel_cap_given;

            }
        }
        static void Worksheet()
        {
            //Task 2
            Dog[] doog = new Dog[4];
            //for (int i = 0; i < doog.Length; i++)
            //{
            //    doog[i] = 
            //}
        }
        static void Main(string[] args)
        {
            Records();
        }
    }
}
