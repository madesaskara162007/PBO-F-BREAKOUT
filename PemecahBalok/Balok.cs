using System;
using System.Drawing;

namespace PemecahBalok;

public abstract class Balok : IBisaDigambar
{
    private int _nyawa;

    public Rectangle Area { get; }
    public int SisaNyawa => _nyawa;
    public bool SudahHancur => _nyawa <= 0;
    public virtual bool MenjatuhkanBonus => false;

    protected Balok(int x, int y, int lebar, int tinggi, int nyawaAwal)
    {
        Area = new Rectangle(x, y, lebar, tinggi);
        _nyawa = Math.Max(1, nyawaAwal);
    }

    protected void KurangiNyawa()
    {
        if (_nyawa > 0)
        {
            _nyawa--;
        }
    }

    public abstract int SaatKena();

    protected abstract Color AmbilWarna();

    public virtual void Gambar(Graphics g)
    {
        using var kuas = new SolidBrush(AmbilWarna());
        using var penaTepi = new Pen(Color.FromArgb(40, 40, 55), 2);
        g.FillRectangle(kuas, Area);
        g.DrawRectangle(penaTepi, Area);
    }
}
