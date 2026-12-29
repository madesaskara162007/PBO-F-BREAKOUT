using System.Drawing;

namespace PemecahBalok;

public class BalokBonus : Balok
{
    public override bool MenjatuhkanBonus => true;

    public BalokBonus(int x, int y, int lebar, int tinggi)
        : base(x, y, lebar, tinggi, nyawaAwal: 1)
    {
    }

    public override int SaatKena()
    {
        KurangiNyawa();
        return 15;
    }

    protected override Color AmbilWarna() => Color.Gold;

    public override void Gambar(Graphics g)
    {
        base.Gambar(g);
        using var font = new Font("Segoe UI", 8, FontStyle.Bold);
        using var kuasTeks = new SolidBrush(Color.Black);
        const string simbol = "★";
        SizeF ukuran = g.MeasureString(simbol, font);
        g.DrawString(
            simbol,
            font,
            kuasTeks,
            Area.X + (Area.Width - ukuran.Width) / 2,
            Area.Y + (Area.Height - ukuran.Height) / 2);
    }
}
