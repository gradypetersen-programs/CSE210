public class Running : Activity
{
    private double _distance; //in m

    public Running(string date, double duration, double distance) : base(date, duration)
    {
        _distance = distance;
    }

    public override string GetName()
    {
        return "Running";
    }
    public override double GetDistance() //in km
    {
        return _distance / 1000;
    }
    public override double GetSpeed()
    {
        return GetDistance() / (_duration / 60);
    }
    public override double GetPace()
    {
        return _duration / GetDistance();
    }
}
