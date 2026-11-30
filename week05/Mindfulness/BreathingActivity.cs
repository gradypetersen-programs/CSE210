public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing", "Take some deep breaths along with the timer! There will be a labeled countdown for breaths in, holding your breath, and breaths out.")
    {
    }
    
    public void StartActivity()
    {
        DisplayStartMessage();
        DateTime end = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < end)
        {
            Console.Clear();
            Console.Write("Breathe In ");
            DisplayTimer(4, end);

            if (DateTime.Now >= end)
            {
                Console.WriteLine();
                break;
            }

            Console.WriteLine();
            Console.Write("Hold Your Breath ");
            DisplayTimer(7, end);

            if (DateTime.Now >= end)
            {
                Console.WriteLine();
                break;
            }

            Console.WriteLine();
            Console.Write("Exhale ");
            DisplayTimer(8, end);
            Console.WriteLine();
        }
        DisplayEndMessage();
    }
}