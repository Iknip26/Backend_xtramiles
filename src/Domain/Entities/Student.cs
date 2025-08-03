namespace Domain.Entities;

public class Student
{
    public string Id { get; set; } = string.Empty;
    public string NamaDepan { get; set; } = string.Empty;
    public string? NamaBelakang { get; set; }
    public DateTime TanggalLahir { get; set; }

    public string NamaLengkap => $"{NamaDepan} {NamaBelakang}".Trim();
    public int Usia => DateTime.Today.Year - TanggalLahir.Year - (TanggalLahir > DateTime.Today.AddYears(- (DateTime.Today.Year - TanggalLahir.Year)) ? 1 : 0);
}
