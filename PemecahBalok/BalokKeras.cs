using System.Drawing;

namespace PemecahBalok;

public class BalokKeras : Balok
{
    public BalokKeras(int x, int y, int lebar, int tinggi)
        : base(x, y, lebar, tinggi, nyawaAwal: 2)
    {
    }

    public override int SaatKena()
    {
        KurangiNyawa();
        return SudahHancur ? 25 : 5;
    }

    protected override Color AmbilWarna() =>
        SisaNyawa >= 2 ? Color.RoyalBlue : Color.LightSkyBlue;

    public override void Gambar(Graphics g)
    {
        base.Gambar(g);
        using var font = new Font("Segoe UI", 8, FontStyle.Bold);
        using var kuasTeks = new SolidBrush(Color.White);
        string label = SisaNyawa.ToString();
        SizeF ukuran = g.MeasureString(label, font);
        g.DrawString(
            label,
            font,
            kuasTeks,
            Area.X + (Area.Width - ukuran.Width) / 2,
            Area.Y + (Area.Height - ukuran.Height) / 2);
    }
}
