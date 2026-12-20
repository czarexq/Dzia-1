namespace ConsoleApp2;

public class Prostokat : Figura
{
    private double _bokA;
    private double _bokB;

    public Prostokat(double bokA, double bokB)
    {
        _bokA = bokA;
        _bokB = bokB;
    }


    public double GetBokA()
    {
        return _bokA;
    }

    public double GetBokB()
    {
        return _bokB;
    }

    public override double Pole()
    {
        return _bokA * _bokB;
    }

    public override double Obwod()
    {
        return 2 * (_bokA + _bokB);
    }
}