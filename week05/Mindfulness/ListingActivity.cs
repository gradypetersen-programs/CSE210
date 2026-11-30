public class ListingActivity : Activity
{
    private List<string> _prompts = [
        "What are some ways you have helped others this month?",
        "What are your strengths?",
        "How have you been able to bless others this week?",
        "How have you inspired someone else this month?",
        "What are your favorite ways to help others?",
        "What have you done this week to show someone else kindness?",
        "In what ways are you a hero to someone else?",
        "Who have you been able to help this week?",
        "What qualities make you a valuable part of a team?",
        "In what ways are you becoming the person you want to be?"
    ];

    public ListingActivity() : base("Listing Strengths", "Your goal is to realize how great you really are by listing some ways you are amazing!")
    {
    }

    public void StartActivity()
    {
        DisplayStartMessage();
        DateTime end = DateTime.Now.AddSeconds(_duration);
        Random random = new Random();
        Console.WriteLine(_prompts[random.Next(0, _prompts.Count)]);
        Console.Write("Think of a few ideas! ");
        DisplayTimer(5, end);
        Console.WriteLine();
        Console.WriteLine("List as many things as you can!");

        int counter = 0;
        while (DateTime.Now < end)
        {
            Console.ReadLine();
            counter++;
        }
        Console.WriteLine();
        Console.WriteLine($"You listed {counter} things!");
        DisplayEndMessage();
    }

}