using System.Drawing;

namespace PemecahBalok;

public enum JenisBonus
{
    PerlebarPapan,
    TambahNyawa
}

public class ItemBonus : IBisaDigambar
{
    private int _x;
    private int _y;
    private const int Lebar = 64;
    private const int Tinggi = 22;
    private const int KecepatanJatuh = 4;

    public JenisBonus Jenis { get; }
    public Rectangle Area => new(_x, _y, Lebar, Tinggi);

    public ItemBonus(int xTengah, int y, JenisBonus jenis)
    {
        _x = xTengah - Lebar / 2;
        _y = y;
        Jenis = jenis;
    }

    public void Bergerak()
    {
        _y += KecepatanJatuh;
    }

    public bool SudahLewatBawah(int tinggiLayar) => _y > tinggiLayar;

    public void Gambar(Graphics g)
    {
        Color warna = Jenis == JenisBonus.PerlebarPapan
            ? Color.MediumSpringGreen
            : Color.HotPink;
        string teks = Jenis == JenisBonus.PerlebarPapan ? "LEBAR" : "+NYAWA";

        using var kuas = new SolidBrush(warna);
        using var pena = new Pen(Color.White, 1.5f);
        using var font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        using var kuasTeks = new SolidBrush(Color.Black);

        g.FillRectangle(kuas, Area);
        g.DrawRectangle(pena, Area);

        SizeF ukuran = g.MeasureString(teks, font);
        g.DrawString(
            teks,
            font,
            kuasTeks,
            _x + (Lebar - ukuran.Width) / 2,
            _y + (Tinggi - ukuran.Height) / 2);
    }
}
