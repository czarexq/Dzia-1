namespace ConsoleApp2;

public class Okrag: Figura
{
    
    private double _promien;

    public Okrag(double promien) {
        _promien = promien;
    }

    public double getPromien()
    {
        return _promien;
    }

    public override double Pole()
    {
        return 3.14 * (_promien * _promien);
    }

    public override double Obwod()
    {
        return 2 * (3.14 * _promien);
    }
}
