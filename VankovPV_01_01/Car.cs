namespace VankovPV_01_01;

public class Car
{
    private static readonly List<Car> items = new();
    public double Moneycar { get; }
    public double CarCrah { get; }
    public double Carage { get; }

    public Car(double moneycar, double carcrah, double carage)
    {
        Moneycar = moneycar;
        CarCrah = carcrah;
        Carage = carage;
    }

    public virtual double GetQuality()
    {
        var quality = (Moneycar * 0.05) + CarCrah * 300 - (Carage * 50);
        if (quality < 0)
        {
            quality = 0;
        }
        return quality;
    }

    public virtual bool IsValid()
    {
        return Moneycar > 0 && CarCrah >= 0 && Carage >= 0;
    }

    public virtual string GetInfo()
    {
        return $"Стоимость автомобиля: {Moneycar:F2} руб., Количество аварий: {CarCrah:F0}, Стаж вождения: {Carage:F0} лет., Q: {GetQuality():F2}";
    }

    public bool AddToCollection()
    {
        if (!IsValid())
        {
            return false;
        }
        items.Add(this);
        return true;
    }

    public static void RemoveAt(int index)
    {
        items.RemoveAt(index);
    }

    public static void RemoveAt(params int[] indexes)
    {
        foreach (var index in indexes.Distinct().OrderByDescending(x => x))
        {
            items.RemoveAt(index);
        }
    }

    public static double GetAverageQuality()
    {
        if (items.Count == 0)
        {
            return 0;
        }

        return items.Average(item => item.GetQuality());
    }

    public static int Count => items.Count;

    public static IReadOnlyList<Car> GetAll()
    {
        return items.AsReadOnly();
    }

    public static void ClearCollection()
    {
        items.Clear();
    }
}