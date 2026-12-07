// Exceeding requirements: includes a program to show a rank depending on the total points. 
    //I also ensured that when loading a file, the current goals and score don't clear away. So all goals can be saved together.
class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        bool quit = false;
        List<Goal> goals = new List<Goal>();
        int totalPoints = 0;
        string rank = "";
        while (quit != true)
        {
            Console.Clear();
            Console.WriteLine($"You Have {totalPoints} points!");

            if (totalPoints > 5000)
            {
                rank = "Goal Master";
            }
            else if (totalPoints > 2000)
            {
                rank = "Goal Champion";
            }
            else if (totalPoints > 1500)
            {
                rank = "Getting Good at This";
            }
            else if (totalPoints > 500)
            {
                rank = "Novice";
            }
            else
            {
                rank = "Beginner";
            }
            
            Console.WriteLine($"Rank: {rank}");
            Console.WriteLine();
            Console.WriteLine("Menu Options:\n  1. Create a New Goal\n  2. List Goals\n  3. Save Goals\n  4. Load Goals\n  5. Record Event\n  6. Quit");
            Console.Write("What would you like to do? Enter a number: ");
            string userSelection = Console.ReadLine();
            if (userSelection == "1") //set goals
            {
                Console.Clear();
                Console.WriteLine("Goal Types:\n  1. Eternal Goal\n  2. Simple Goal\n  3. Checklist Goal");
                Console.Write("Select the type of goal you want to create: ");
                string goalType = Console.ReadLine();
                if (goalType == "1")
                {
                    Console.Write("Goal Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Write a brief description: ");
                    string description = Console.ReadLine();
                    Console.Write("How many points is your goal worth? ");
                    int points = int.Parse(Console.ReadLine());
                    goals.Add(new EternalGoal(name, description, points));
                }
                else if (goalType == "2")
                {
                    Console.Write("Goal Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Write a brief description: ");
                    string description = Console.ReadLine();
                    Console.Write("How many points is your goal worth? ");
                    int points = int.Parse(Console.ReadLine());
                    goals.Add(new SimpleGoal(name, description, points));
                }
                else if (goalType == "3")
                {
                    Console.Write("Goal Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Write a brief description: ");
                    string description = Console.ReadLine();
                    Console.Write("How many times do you want to complete your checklist goal? ");
                    int targetCompletions = int.Parse(Console.ReadLine());
                    Console.Write("How many points is each check worth? ");
                    int points = int.Parse(Console.ReadLine());
                    Console.Write("How many points is completing your goal worth? ");
                    int bonusPoints = int.Parse(Console.ReadLine());
                    goals.Add(new ChecklistGoal(name, description, points, targetCompletions, bonusPoints));
                }
                else
                {
                    Console.WriteLine("Please enter a valid goal type.");
                }

            }
            else if (userSelection == "2") //Display Goals
            {
                Console.Clear();
                if (goals.Count > 0)
                {
                    foreach (Goal goal in goals)
                    {
                        Console.WriteLine(goal.GetDetailsString());
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine("No goals saved. Load goals to display.");
                }
            }
            else if (userSelection == "3") //Save goals
            {
                Console.Clear();
                if (goals.Count > 0)
                {
                    Console.Write("Enter a file name to save your goals: ");
                    string fileName = Console.ReadLine();
                    using (StreamWriter file = new StreamWriter(fileName))
                    {
                        file.WriteLine($"points||{totalPoints}");
                        foreach (Goal goal in goals)
                        {
                            file.WriteLine(goal.GetStringRepresentation());
                        }
                    }
                }
                else
                {
                    Console.WriteLine("No goals saved. Load goals to save.");
                }
            }
            else if (userSelection == "4") //Load Goals
            {
                Console.Clear();
                Console.Write("What is the file name? Include any extension, like .txt: ");
                string fileName = Console.ReadLine();
                string[] goalsArray = System.IO.File.ReadAllLines(fileName);
                foreach (string goalLine in goalsArray)
                {
                    string[] parts = goalLine.Split("||");
                    if (parts[0] == "simple")
                    {
                        SimpleGoal goal = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), parts[4]);
                        goals.Add(goal);
                    }
                    else if (parts[0] == "eternal")
                    {
                        EternalGoal goal = new EternalGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]));
                        goals.Add(goal);
                    }
                    else if (parts[0] == "checklist")
                    {
                        ChecklistGoal goal = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]));
                        goals.Add(goal);
                    }
                    else if (parts[0] == "points")
                    {
                        totalPoints += int.Parse(parts[1]);
                    }
                }
            }
            else if (userSelection == "5") //Record an event
            {
                Console.Clear();
                int counter = 1;
                if (goals.Count > 0)
                {
                    foreach (Goal goal in goals)
                    {
                        Console.WriteLine($"{counter}. {goal.GetDetailsString()}");
                        Console.WriteLine();
                        counter++;
                    }
                    Console.Write($"Which Goal would you like to record an event for? Enter a number between 1 and {goals.Count}: ");
                    int goalIndex = int.Parse(Console.ReadLine()) - 1;
                    if (!goals[goalIndex].IsComplete())
                    {
                        goals[goalIndex].RecordEvent();
                        totalPoints += goals[goalIndex].GetPoints();
                    }
                }
                else
                {
                    Console.WriteLine("No goals saved. Load goals to record an event.");
                }
            }
            else if (userSelection == "6") //Quit
            {
                Console.Clear();
                Console.WriteLine("Thanks for using the Eternal Quest Program!");
                quit = true;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Please enter a valid menu option.");
            }
            Console.Write("Press enter to continue: ");
            Console.ReadLine();
        }
    }
}