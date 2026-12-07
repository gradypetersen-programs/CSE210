class Program
{
    static void Main(string[] args)
    {
        Running run = new Running("December 5, 2026", 7, 1500);
        StationaryBike cycling = new StationaryBike("December 7, 2026", 25, 25);
        Swimming swim = new Swimming("December 12, 2026", 50, 45);

        List<Activity> exercises = new List<Activity>();
        exercises.Add(run);
        exercises.Add(cycling);
        exercises.Add(swim);
        Console.Clear();
        foreach (Activity exercise in exercises)
        {
            Console.WriteLine(exercise.GetSummaryString());
            Console.WriteLine();
        }
    }
}