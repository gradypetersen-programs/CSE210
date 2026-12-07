public class ChecklistGoal : Goal
{
    private int _timesCompleted;
    private int _targetCompletions;

    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points, int targetCompletions, int bonusPoints) : base(name, description, points)
    {
        _timesCompleted = 0;
        _targetCompletions = targetCompletions;
        _bonusPoints = bonusPoints;
    }

    public ChecklistGoal(string name, string description, int points, int timesCompleted, int targetCompletions, int bonusPoints) : base(name, description, points)
    {
        _timesCompleted = timesCompleted;
        _targetCompletions = targetCompletions;
        _bonusPoints = bonusPoints;
    }

    public override bool IsComplete()
    {
        if (_timesCompleted >= _targetCompletions)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public override string GetDetailsString()
    {
        if (IsComplete())
        {
            return $"[✔] Goal: {_goalName}\n  Description: {_description}\n  Completion: {_timesCompleted}/{_targetCompletions}";
        }
        else
        {
            return $"[ ] Goal: {_goalName}\n  Description: {_description}\n  Completion: {_timesCompleted}/{_targetCompletions}";
        }
    }

    public override string GetStringRepresentation()
    {
        return $"checklist||{_goalName}||{_description}||{_points}||{_timesCompleted}||{_targetCompletions}||{_bonusPoints}";
    }

    public override int GetPoints()
    {
        if (IsComplete())
        {
            return _points + _bonusPoints;
        }
        else
        {
            return _points;
        }
    }

    public override void RecordEvent()
    {
        if (!IsComplete())
        {
            _timesCompleted++;
        }
    }
}