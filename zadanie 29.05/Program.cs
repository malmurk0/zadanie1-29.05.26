

class Student
{
    public string imię;
    public string nazwisko;
    public double[] oceny;
    public int licznikOcen;

    public Student(string imięStudenta, string nazwiskoStudenta)
    {
        imię = imięStudenta;
        nazwisko = nazwiskoStudenta;
        oceny = new double[10];
        licznikOcen = 0;
    }

    public void dodajOcene(double ocene)
    {
        oceny[licznikOcen] = ocene;
        licznikOcen++;
    }

    public double obliczSrednia()
    {

        double suma = 0;
        if (licznikOcen == 0)
        {
            return 0;

        }
        else 
        {
            for (int i = 0; i < licznikOcen; i++)
            {
                suma += oceny[i];
            }

            return suma / licznikOcen;
        }

    }

    public void wyswitelOceny()
    {
        Console.WriteLine("Ocena studenta : ");

        for (int i = 0; i < licznikOcen; i++)
        {
            Console.Write(oceny[i] + " ");
        }
        Console.WriteLine();
        
    }


}





class Program
{
    static void Main(string[] args)
    {

        Student janek = new Student("Janek", "Kowalski");
        janek.dodajOcene(5);
        janek.dodajOcene(1);
        janek.dodajOcene(2);
        janek.dodajOcene(4);
    
        janek.wyswitelOceny();
        Console.WriteLine("Srednia ocen "+janek.obliczSrednia());
        
        
    }
}