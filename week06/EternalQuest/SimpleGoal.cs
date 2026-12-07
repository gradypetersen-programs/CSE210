public class SimpleGoal : Goal
{
    private bool _complete;

    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _complete = false;
    }
    
    public SimpleGoal(string name, string description, int points, string complete) : base(name, description, points)
    {
        if (complete == "True")
        {
            _complete = true;
        } else
        {
            _complete = false;
        }
    }

    public override bool IsComplete()
    {
        return _complete;  
    }

    public override string GetDetailsString()
    {
        if (IsComplete())
        {
            return $"[✔] Goal: {_goalName}\n  Description: {_description}";
        } else
        {
            return $"[ ] Goal: {_goalName}\n  Description: {_description}";
        }
    }

    public override string GetStringRepresentation()
    {
        return $"simple||{_goalName}||{_description}||{_points}||{_complete}";
    }

    public override void RecordEvent()
    {
        _complete = true;
    }
}