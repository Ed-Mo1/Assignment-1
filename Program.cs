//// Assignment

// Q1

//int pages = 464;

//if (pages > 300) { Console.WriteLine("Long Book"); }
//else { Console.WriteLine("Short Book"); }

/*--------------*/

// Q2

//int pages = 464;
//bool isAvailable = true;

//if (pages > 300 && isAvailable) { Console.WriteLine("You can borrow this book"); }



/*--------------*/

// Q3

//string title = "Refactoring";

//switch (title)
//{
//    case "Clean Code": Console.WriteLine("Great choice!"); break;
//    case "Refactoring": Console.WriteLine("Nice pick!"); break;
//    default : Console.WriteLine("Never heard of it"); break;

//}


/*--------------*/



// Q4


//int pages = 464;

//string sizeLabel = (pages > 300) ? "Long Book" : "Short Book";

/*--------------*/

// Q5

//string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };


//for (int i = 0; i < books.Length; i++)
//{
//    Console.WriteLine($"{books[i]},{i}");
//}

/*--------------*/

// Q6

//string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

//int i = 0;
//while(i < books.Length)
//{
//    Console.WriteLine(books[i]);
//    i++;
//}

/*--------------*/


// Q7

//int i = 0;

//do
//{
//    Console.WriteLine("Checking book...");
//    i++;

//}while(i < 3);

/*--------------*/


// Q8


//string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

//foreach (string book in books)
//{
//    Console.WriteLine(book);
//}


/*--------------*/


// Q9


//string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

//for (int i =0; i < books.Length;i++)
//{
//    if (books[i] == "Refactoring") break;
//    Console.WriteLine(books[i]);

//}


/*--------------*/


// Q10


//string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

//for (int i = 0; i < books.Length; i++)
//{
//    if (books[i] == "The Pragmatic Programmer") continue;
//    Console.WriteLine(books[i]);

//}



/*--------------*/


// Q11

//string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
//string[] books = { };


//void PrintFirstBook()
//{
//    if (books.Length == 0) return;
//    else
//    {
//        for (int i = 0; i < books.Length; i++)
//        {
//            Console.WriteLine(books[i]);
//        }
//        ;
//    }
//}

//PrintFirstBook();