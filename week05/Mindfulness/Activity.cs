public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    private List<string> _spinnerCharacters= ["|", "/", "-", "\\"];

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }
    public void SetDuration()
    {
        Console.WriteLine($"How long would you like to do the {_name} activity? (enter your answer in seconds)");
        int duration = int.Parse(Console.ReadLine());
        _duration = duration;
    }

    public void PauseActivity(int seconds, DateTime end)
    {
        int index = 0;
        for (int i = seconds * 2; i > 0; i--)
        {
            if (DateTime.Now >= end)
            {
                break;
            }
            
            Console.Write(_spinnerCharacters[index]);
            Thread.Sleep(500);
            Console.Write("\b \b");
            index++;
            if (index == 4)
            {
                index = 0;
            }

            
        }
        
    }

    public void DisplayTimer(int seconds, DateTime end)
    {
        for (int i = seconds; i > 0; i--)
        {
            if (DateTime.Now >= end)
            {
                break;
            }

            if (i >= 10)
            {
                Console.Write(i);

                Thread.Sleep(1000);
                Console.Write("\b \b\b \b");
            }
            else
            {
                Console.Write(i);

                Thread.Sleep(1000);
                Console.Write("\b \b");
            }
            
        }
    }

    public void DisplayStartMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity! Be a more mindful you!");
        Console.WriteLine();
        Console.WriteLine($"Activity Description: {_description}");
        Console.WriteLine();
        SetDuration();
        Console.WriteLine("OK! Let's Begin");
        PauseActivity(5, DateTime.Now.AddHours(1));
    }

    public void DisplayEndMessage()
    {
        Console.WriteLine("You are now a more mindful you. Good Job.");
        PauseActivity(3, DateTime.Now.AddHours(1));
        Console.WriteLine($"You did the {_name} Activity for {_duration} seconds.");
        PauseActivity(3, DateTime.Now.AddHours(1));
    }

}