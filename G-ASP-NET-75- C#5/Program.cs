
using G
using System.Diagnostics;



namespace ConsoleApp1
{

    class Program
    {
        #region q1
        static void Main(string[] args)
        {
            class Book
        {
            private string password = "secret";
        }

        Book b = new Book();
        // Console.WriteLine(b.password); Error 
        #endregion


        #region q2
        class Book
        {
            internal int copiesInStock = 5;
        }

        Book b = new Book();
        Console.WriteLine(b.copiesInStock); 
	#endregion



       #region q3
		     class Book
        {
            public string Title;
        }
        Book b = new Book();
        b.Title = "C# Basics";
        Console.WriteLine(b.Title); 
	#endregion



           #region q4
		 enum Genre { Fiction, NonFiction, Science }

        class Book
        {
            public Genre genre { }
        }

        Book b = new Book();
        b.genre = Genre.Science;
        Console.WriteLine(b.genre); 
	#endregion


           #region q5
		
            Console.WriteLine((int) Genre.Fiction);
            Console.WriteLine((int) Genre.NonFiction);
            Console.WriteLine((int) Genre.Science); 
	#endregion



           #region q6
		 Console.WriteLine((int) Genre.Fiction);
            Console.WriteLine((int) Genre.NonFiction);
            Console.WriteLine((int) Genre.Science); 
	#endregion


           #region q7
		Genre genre = Genre.Fiction;
        Console.WriteLine(genre.ToString()); 
	#endregion



           #region q8
		 string genreText = "Science";
        Genre g = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine(g); 
	#endregion


       #region q9
		    
		 string genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre g))
            {
             Console.WriteLine(g);
                                   }
          else
     {
    Console.WriteLine("Unknown genre");}  
	#endregion
	
                             








    }
}
}