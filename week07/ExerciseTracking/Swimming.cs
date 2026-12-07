public class Swimming : Activity
{
    private double _lapsSwam;
    //1 lap in pool is 50 meters

    public Swimming(string date, double duration, double lapsSwam) : base(date, duration)
    {
        _lapsSwam = lapsSwam;
    }

    public override string GetName()
    {
        return "Swimming";
    }

    public override double GetDistance() //in km
    {
        return _lapsSwam * 50 / 1000;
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