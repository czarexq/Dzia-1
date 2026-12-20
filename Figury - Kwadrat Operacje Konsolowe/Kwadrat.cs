namespace ConsoleApp2;

public class Kwadrat : Figura
{
    private double _bok;

    public Kwadrat(double bok)
    {
        _bok = bok;
    }


    public double GetBok()
    {
        return _bok;
    }

    public override double Pole()
    {
        return _bok * _bok;
    }

    public override double Obwod()
    {
        return 4 * _bok;
    }
}