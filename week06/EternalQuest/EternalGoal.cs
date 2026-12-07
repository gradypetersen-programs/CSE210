public class EternalGoal : Goal
{
    private int _completions;

    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
        _completions = 0;
    }

    public EternalGoal(string name, string description, int points, int completions) : base(name, description, points)
    {
        _completions = completions;
    }

    public override bool IsComplete()
    {
        return false; 
    }

    public override string GetDetailsString()
    {
        return $"[ ] Goal: {_goalName}\n  Description: {_description}\n  Completed {_completions} times";
    }

    public override string GetStringRepresentation()
    {
        return $"eternal||{_goalName}||{_description}||{_points}||{_completions}";
    }

    public override void RecordEvent()
    {
        _completions++;
    }
}