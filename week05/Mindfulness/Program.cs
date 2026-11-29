//creativity and exceeding requirements: In the Reflection activity, I added 
//  a section of code that keeps track of which questions have been used and 
//  prevents them from being used again. If the time that the user enters is 
//  too great and uses all the questions, they will be reused to prevent an 
//  error in the program.
class Program
{
    static void Main(string[] args)
    {
        bool quit = false;
        while (quit == false)
        {
            Console.Clear();
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Begin Breathing Activity");
            Console.WriteLine("2. Begin Listing Strengths Activity");
            Console.WriteLine("3. Begin Reflection Activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine();
            Console.Write("Enter an option: ");
            string selection = Console.ReadLine();

            if (selection == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.StartActivity();
            }
            else if (selection == "2")
            {
                ListingActivity activity = new ListingActivity();
                activity.StartActivity();
            }
            else if (selection == "3")
            {
                ReflectingActivity activity = new ReflectingActivity();
                activity.StartActivity();
            }
            else if (selection == "4")
            {
                quit = true;
                Console.WriteLine("Have an excellent day!");
                break;
            }
            else
            {
                Console.WriteLine("Please enter a valid menu option 1-4.");
            }

            Console.WriteLine("Press Enter to Continue");
            Console.ReadLine();
        }

    }
}