public abstract class Activity
{
    protected string _date; //of exercise
    protected double _duration; //in minutes

    public Activity(string date, double duration)
    {
        _date = date;
        _duration = duration;
    }

    public abstract string GetName();
    public abstract double GetDistance(); //in km
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummaryString()
    {
        return $"{_date} {GetName()} – Distance: {GetDistance():0.00} km Speed: {GetSpeed():0.00} km/hr Pace: {GetPace():0.00} min/km";
    }
}