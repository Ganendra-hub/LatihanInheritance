Siswa siswaObj = new Siswa("denny", "denny23@gmail.com", "3011", "siswa", "XA2");
Guru guruObj = new Guru("totok", "totokdj12@gmail.com", "0000", "guru", "ipa");

siswaObj.TampilkanInfo();
siswaObj.SubmitTugas();

Console.WriteLine();

guruObj.TampilkanInfo();
guruObj.NilaiTugas();

public class User
{
    public string nama;
    public string email;
    public string password;
    public string role;

    public User(string nama, string email, string password, string role)
    {
        this.nama = nama;
        this.email = email;
        this.password = password;
        this.role = role;
    }
    public void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {nama} | Role: {role}");
    }
}

class Siswa : User
{
    public string ClassName;

    public Siswa(string nama, string email, string password, string role, string className) : base(nama, email, password, role)
    {
        ClassName = className;
    }

    public void SubmitTugas()
    {
        Console.WriteLine($"{nama} dari kelas {ClassName} sudah mengumpulkan tugas");
    }

}

class Guru : User
{
    public string Mapel;

    public Guru(string nama, string email, string password, string role, string mapel) : base(nama, email, password, role)
    {
        Mapel = mapel;
    }

    public void NilaiTugas()
    {
        Console.WriteLine($"Guru {nama} telah menilai semua tugas {Mapel}");
    }
}