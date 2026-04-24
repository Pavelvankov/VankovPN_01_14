namespace VankovPV_01_01;

public class CarPdd : Car
{
    public double Pdd { get; }

    public CarPdd(double moneycar, double carcrah, double carage, double pdd)
        : base(moneycar, carcrah, carage)
    {
        Pdd = pdd;
    }

    public override bool IsValid()
    {
        return base.IsValid() && Pdd >= 0;
    }

    public override double GetQuality()
    {
        var baseQuality = base.GetQuality();
        if (CarCrah >= 3)
        {
            return baseQuality + Pdd * CarCrah * 0.75;
        }

        if (CarCrah >= 1 && CarCrah <= 3)
        {
            return baseQuality + Pdd;
        }

        return baseQuality;
    }

    public override string GetInfo()
    {
        return $"Стоимость автомобиля: {Moneycar:F2} руб., Количество аварий: {CarCrah:F0}, Стаж вождения: {Carage:F0} лет, Доплата за нарушения ПДД: {Pdd:F2} руб., Qp: {GetQuality():F2}";
    }
}