using System.Runtime;

namespace Week1Exercices 
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Data types - Exercise Öning:1
            //-------------------------
            // Datatypes//övning 1:1 = String
            /*
            string firstName = "Victor";
            string lastName = "Nacimento";
            string hobby = "Gaming";

            Console.WriteLine(firstName);
            Console.WriteLine(lastName);    
            Console.WriteLine(hobby);

            */
            // Datatypes//övning 1:2 = Int
            /*
            int age = 39;
            int year = 1986;
            int favoriteNumber = 7;

            Console.WriteLine(age);
            Console.WriteLine(year);
            Console.WriteLine(favoriteNumber);
            */
            // Datatypes//övning 1:3 = Double
            /*
            double temperature = 25.6;
            double pi = 3.14159;
            double height = 1.81;

            Console.WriteLine(temperature);
            Console.WriteLine(pi);  
            Console.WriteLine(height);

            */
            // Datatypes//övning 1:4 = Boolean
            /*
            bool isStudent = true;
            bool likesPizza = true;
            bool hasPet = false;

            Console.WriteLine(isStudent);
            Console.WriteLine(likesPizza);
            Console.WriteLine(hasPet);
            */
            // Datatypes//övning 1:5 = Char
            /*
            char grade = 'A';
            char middleInitial = 'C';
            char currencySymbol = '£';

            Console.WriteLine(grade);
            Console.WriteLine(middleInitial);
            Console.WriteLine(currencySymbol);
            */
            //-------------------------


            //Combined Variables Exercise Övning:2
            //-------------------------
            // Combined Variables övning 2:1 = Strings & ints
            /*      

            string firstName = "Victor";
            string lastName = "Nascimento";
            int age = 39;
            Console.WriteLine($"Hi my name is {firstName} {lastName} and i am { age } years old ");
            
             */
            // Combined Variables övning 2:2 = Strings & Doubles
            /*
            string firstName = "Victor";
            double height = 1.81;
            Console.WriteLine($"{firstName} is {height} cm long");
            */
            // Combined Variables övning 2:3 = Strings & Booleans
            /*
            string firstName = "Victor";
            bool likesPizza = true;
            Console.WriteLine($" Does {firstName} likes Pizza?: {likesPizza} ");
            */
            // Combined Variables övning 2:4 = All Togheter
            /*
            string firstName = "Victor";
            string lastName = "Nascimento";
            string hobby = "football";
            int age = 39;
            bool isStudent = true;

            Console.WriteLine($"My name is {firstName} {lastName} i am {age}years old. " +
            $"My hobby is {hobby} and its true that i am a student.  {isStudent}:");
            */
            // Combined Variables övning 2:5 = Strings & Char
            /*

            char grade ='A';
            string name = "Victor";
;           char symbol = '+';
            Console.WriteLine($"{name}'s grade is: {grade}{symbol}");
            */
            //-------------------------


            //Conditions Exercises if/else - Övning:3
            //-------------------------
            // Exercises With Conditions 3:1 = Age Check
            /*
            int age = 18
            if (age >= 18)
            {
                Console.WriteLine("You are an adult");
            }
            else
            {
                Console.WriteLine("You are not an adult");
            }
            */
            // Exercises With Conditions 3:2 = Temperature Check
            /*
           double temperature = 25
            if (temperature > 25)
            {
                Console.WriteLine("Its warm today");
            }
            else
            {
                Console.WriteLine("Its not so warm today");
            }
            */
            // Exercises With Conditions 3:3 = Hobby Check
            /*
            string hobby = "Boxing";
            if (hobby == "Boxing")
            {
                Console.WriteLine("Thats a great hobby");
            }
            else
            {
                Console.WriteLine("Cool thats a diffrent hobby");
            }
            */
            // Exercises With Conditions 3:4 = Pizza lover
            /*
            bool likesPizza = true;
            if (likesPizza != true)
            {
                Console.WriteLine("You love Pizza");
            }
            else
            {
                Console.WriteLine("You dont like pizza");
            }
            */
            // Exercises With Conditions 3:5 = Grade Check
            /*
            char grade = 'D';
            if (grade == 'A')
            {
                Console.WriteLine("Excellent");
            }
            else if (grade == 'B')
            {
                Console.WriteLine("Good job ");
            }
            else
            {
                Console.WriteLine("keep trying");
            }
            */
            // Exercises With Conditions 3:6 = All Together - Profile Check
            /*
            string name = "Victor";
            int age = 39;
            bool isStudent = true;

            if (isStudent != true)
            {
                Console.WriteLine($"{name} is {age} years old and is a student ");
            }
            else
            {
                Console.WriteLine($"{name} is {age} years old and is not a student");
            }
            */
            //-------------------------


            // Exercises With Switch Övning:4
            //-------------------------
            //Grade Feedback 4:1
            /*
            Console.WriteLine("Enter your grade: ");
            char grade = Convert.ToChar(Console.ReadLine().ToUpper());
            
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent");
                    break;
                case 'B':
                    Console.WriteLine("Great job");
                    break;
                case 'C':
                    Console.WriteLine("Its Ok ");
                    break;
                default:
                    Console.WriteLine("Better luck next time");
                    break;
            }
            */
            //Favorite Number Respons 4:2
            /*
            Console.WriteLine("Enter favorite number: ");
            int favoriteNumber = Convert.ToInt32(Console.ReadLine());

            switch (favoriteNumber)
            {
                case 6:
                    Console.WriteLine("xavi number");
                    break;

                case 7:
                    Console.WriteLine("ronaldo number ");
                    break;
                case 10:
                    Console.WriteLine("messi number");
                        break;
                default:
                    Console.WriteLine("Nice umber");
                    break;

            }

            */
            // Day Of The Week 4:3
            /*
            Console.WriteLine("What day is it?: ");
            string day =Console.ReadLine().ToLower();

            switch (day)
            {
                case "monday":
                    Console.WriteLine("start of the week");
                    break;
                case "tuesday":
                    Console.WriteLine("almost weekend");
                    break;
                case "saturday":
                    Console.WriteLine("weekend vibes");
                    break;
                default:
                    Console.WriteLine("just another day");
                    break;

            }
            */
            // Hobby Switch
            /*
            Console.Write("Whats your hobby?: ");
            string hobby = Console.ReadLine().ToLower();

            switch (hobby)
            {
                case "boxing":
                    Console.WriteLine("you are strong");
                    break;
                case "Tennis":
                    Console.WriteLine("you have good hands");
                    break;
                case "swimming":
                    Console.WriteLine("You are fast");
                    break;
                default:
                    Console.WriteLine("thats not a hobby punk");
                    break;

            }
            */
            // Currency Symbol
            /*
            Console.WriteLine("Wats your currency?: ");
            char currencySymbol = Convert.ToChar(Console.ReadLine());

            switch (currencySymbol)
            {
                case '£':
                    Console.WriteLine("thats pound");
                    break;
                case '$':
                    Console.WriteLine("thats dollar");
                    break;
                case '€':
                    Console.WriteLine("thats euro");
                    break;
                default:
                    Console.WriteLine("you have no currency!");
                    break;
            }
            */
            //-------------------------


            // Exercises User Input Övning:5
            //-------------------------
            // Exercises User Input 5:1 = Name Input
            /*
            Console.Write("Type your first name: ");
            string firstName = Console.ReadLine();
            Console.WriteLine($"Hello {firstName}");
            */
            // Exercises User Input 5:2 = Age Check
            /*
            Console.Write($"How old are you?: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("You are an adult");
            }
            else
            {
                Console.WriteLine("You are not an adult yet");
            }
          */
            // Exercises User Input 5:3 = Temperature Check 
            /*
            Console.Write("Enter temperature: ");
            double temperature = Convert.ToDouble(Console.ReadLine());

            if (temperature > 25)
            {
                Console.WriteLine("Its warm today");
            }
            else
            {
                Console.WriteLine("Its bit cold today");
            }
            */
            // Exercises User Input 5:4 = Favorite Number With Switch
            /*
            Console.Write("Enter your favorite number: ");
            int favoriteNumber = Convert.ToInt32(Console.ReadLine());

            switch (favoriteNumber)
            {
                case 7:
                    Console.WriteLine("This is my favorite number");
                    break;
                case 10:
                    Console.WriteLine("Its a good number ");
                    break;
                case 100:
                    Console.WriteLine("Big number but not it");
                    break;
                default:
                    Console.WriteLine("guess again moda socka");
                    break;
                    */
            // Exercises User Input 5:5 = Day Of The Week
            /*
            Console.Write("Enter day of the week: ");
            string day = Console.ReadLine().ToLower();

            switch (day)
            {
                case "monday":
                    Console.WriteLine("Start of the week.");
                    break;
                case "friday":
                    Console.WriteLine("Almost weekend.");
                    break;
                case "saturday":
                    Console.WriteLine("Weekend vibes.");
                    break;
                default:
                    Console.WriteLine("Boring ass days. ");
                    break;          
            }
            */
            // Exercises User Input 5:6 = Pizza Lover
            /*
            Console.Write("Do you like pizza?: ");
            string lovesPizza = Console.ReadLine().ToLower();

            if (lovesPizza == "yes")
            {
                Console.WriteLine("You love pizza! ");
            }
            else
            {
                Console.WriteLine("You dont love pizza! ");
            }
            */
            //-------------------------


            //Profile Making Övning:7
            //-------------------------
            // Profile Card 5:7 = End of Week 1
            /*
            Console.Write("Enter name: ");
            string firstName = Console.ReadLine().ToLower();
            
            Console.Write("Enter lastname: ");
            string lastName = Console.ReadLine().ToLower();

            Console.Write("Enter age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter year of birth: ");
            int birth = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter height: ");
            double height = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter favorite colour: ");
            string favoriteColour = Console.ReadLine().ToLower();

            Console.WriteLine("\n--------Profile Card------");
           
            Console.WriteLine($"First name: {firstName} {lastName} ");
            Console.WriteLine($"Age: {age} years old");
            Console.WriteLine($"Born: {birth}");
            Console.WriteLine($"Height:{height} cm");
            Console.WriteLine($"Favorite colour:{favoriteColour}");
            
            Console.WriteLine("\n--------Profile End--------");
            */
            //-------------------------



        }

    }    
}
