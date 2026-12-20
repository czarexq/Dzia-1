namespace Zadanie;

public class dwieliczby : Liczba
{
    private double _liczba1;
    private double _liczba2;

    public dwieliczby(double liczba1, double liczba2) {
    
        _liczba1 = liczba1;
        _liczba2 = liczba2;

    }

  
    public override void zmienliczbe(double liczba_do_zmiany, double liczba)
    {
        if (liczba_do_zmiany == 1)
        {
            _liczba1 = liczba;
        }

        else if (liczba_do_zmiany == 2)
        {
            _liczba2 = liczba;
        }
    }

    public double srednialiczb()
    {
        double srednia = (_liczba1 * _liczba2) / 2;

        return srednia;
    }

    public override double pokazliczbe(double liczba)
    {
        if (liczba == 1) {
            return _liczba1;
        }

        else if (liczba == 2)
        {
            return _liczba2;
        }

        return 404;
    }

    public double sumaliczb()
    {
        return _liczba1 + _liczba2;
    }

};