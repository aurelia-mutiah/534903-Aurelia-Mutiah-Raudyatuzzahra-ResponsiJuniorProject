namespace DeveloperTracker;

public abstract class Developer
{
    private string nama = "";
    private int fitur, bug;
    public int Id { get; set; }
    public string IdProyek { get; set; } = "";
    public string Nama
    {
        get => nama;
        set => nama = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Nama wajib diisi.") : value.Trim();
    }
    public int Fitur
    {
        get => fitur;
        set => fitur = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Fitur)) : value;
    }
    public int Bug
    {
        get => bug;
        set => bug = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Bug)) : value;
    }
    public abstract string Status { get; }
    public abstract decimal HitungSkor();
    public abstract decimal HitungGaji(decimal budget);
}

public class FreelanceDeveloper : Developer
{
    public override string Status => "Freelance";
    public override decimal HitungSkor() => 10m * Fitur - 5m * Bug;
    public override decimal HitungGaji(decimal budget)
    {
        decimal skor = HitungSkor();
        decimal dasar = budget * Fitur * skor / 100m;
        return dasar * (skor >= 80 ? 1m : skor >= 50 ? 0.8m : 0.5m);
    }
}

public class FulltimeDeveloper : Developer
{
    public override string Status => "Fulltime";
    public override decimal HitungSkor() => Fitur == 0 ? 0m
        : Math.Max(0m, 100m * (1m - 2m * Bug / (3m * Fitur)));
    public override decimal HitungGaji(decimal budget)
    {
        decimal pokok = budget * 0.1m;
        return pokok + pokok * HitungSkor() / 100m;
    }
}
