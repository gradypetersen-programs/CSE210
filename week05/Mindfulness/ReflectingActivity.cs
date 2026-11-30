public class ReflectingActivity : Activity
{
    private List<int> _usedIndexes = new List<int>();
    private Random _random = new Random();

    private List<string> _prompts = [
        "Think of a time when you did something you thought would turn out badly but actually went very well.",
        "Think of a time when you chose to help someone, even though it was difficult for you.",
        "Think of a time when you completed something very difficult for you.",
        "Think of a time when you stood up for what is right",
        "Think of a time that you chose to help someone else who really needed it."
    ];

    private List<string> _questions = [
        "Why was this experience meaningful for you?",
        "What made your experience memorable to you?",
        "How did it make you feel?",
        "What did you learn from this activity?",
        "What is your favorite part of this experience?",
        "How has your experience influenced who you are today?",
        "How did your experience change you for good?",
        "What did you learn about yourself through this experience?",
        "What can you learn from this experience now?",
        "How would someone you saw you describe you during your experience?",
        "What part of the experience are you most proud of?",
        "How have you been able to do similar things now?",
        "What surprised you the most about the results of your experience?",
        "Was there a turning point in your experience?",
        "Did your experience impact, inspire, or teach anyone around you?"
    ];

    public ReflectingActivity() : base("Reflection", "First, you will have a question to help you think of an empowering time of your life. Then, a few questions that will help you reflect on the experience and help you discover how much you have grown.")
    {
    }
    public void DisplayRandomQuestion()
    {
        int newIndex = 0;
        bool alreadyUsed = true;

        while (alreadyUsed)
        {
            newIndex = _random.Next(0, _questions.Count);
            if (! _usedIndexes.Contains(newIndex))
            {
                alreadyUsed = false;
                _usedIndexes.Add(newIndex);
            }
        }
        if (_questions.Count == _usedIndexes.Count)
        {
            _usedIndexes.Clear();
        }
        Console.WriteLine(_questions[newIndex]);
    }

    public void StartActivity()
    {
        DisplayStartMessage();
        DateTime end = DateTime.Now.AddSeconds(_duration);
        Console.WriteLine(_prompts[_random.Next(0, _prompts.Count)]);
        Console.Write("A few seconds to think... ");
        DisplayTimer(5, end);
        while (DateTime.Now < end)
        {
            Console.WriteLine();
            DisplayRandomQuestion();
            PauseActivity(8, end);
        }
        Console.WriteLine();
        DisplayEndMessage();
    }
}