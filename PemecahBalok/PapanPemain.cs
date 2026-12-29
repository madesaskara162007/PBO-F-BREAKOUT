using System;
using System.Drawing;

namespace PemecahBalok;

public class PapanPemain : IBisaDigambar
{
    private const int LebarNormal = 110;
    private const int LebarBonus = 175;
    private const int Tinggi = 16;
    private const int KecepatanGerak = 9;

    private int _x;
    private readonly int _y;
    private int _lebar = LebarNormal;
    private int _sisaFrameLebar;

    public Rectangle Area => new(_x, _y, _lebar, Tinggi);
    public bool SedangMelebar => _sisaFrameLebar > 0;

    public PapanPemain(int lebarLayar, int y)
    {
        _y = y;
        Reset(lebarLayar);
    }

    public void Reset(int lebarLayar)
    {
        _lebar = LebarNormal;
        _sisaFrameLebar = 0;
        _x = (lebarLayar - _lebar) / 2;
    }

    public void GerakKiri()
    {
        _x = Math.Max(0, _x - KecepatanGerak);
    }

    public void GerakKanan(int batasKanan)
    {
        _x = Math.Min(batasKanan - _lebar, _x + KecepatanGerak);
    }

    public void AktifkanPerlebar(int batasKanan)
    {
        _lebar = LebarBonus;
        _sisaFrameLebar = 480;
        _x = Math.Clamp(_x, 0, Math.Max(0, batasKanan - _lebar));
    }

    public void PerbaruiEfek()
    {
        if (_sisaFrameLebar > 0)
        {
            _sisaFrameLebar--;
            if (_sisaFrameLebar == 0)
            {
                _lebar = LebarNormal;
            }
        }
    }

    public void Gambar(Graphics g)
    {
        Color warna = SedangMelebar ? Color.MediumSpringGreen : Color.WhiteSmoke;
        using var kuas = new SolidBrush(warna);
        g.FillRectangle(kuas, Area);
    }
}
