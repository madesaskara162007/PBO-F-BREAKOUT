using System;
using System.Drawing;

namespace PemecahBalok;

public class Bola : IBisaDigambar
{
    private const int Ukuran = 16;

    private float _x;
    private float _y;
    private float _kecepatanX;
    private float _kecepatanY;
    private float _lajuDasar = 5.5f;

    public Rectangle Area => new((int)_x, (int)_y, Ukuran, Ukuran);
    public bool SedangTurun => _kecepatanY > 0;

    public void TempelDiPapan(Rectangle areaPapan)
    {
        _x = areaPapan.X + (areaPapan.Width - Ukuran) / 2f;
        _y = areaPapan.Top - Ukuran - 2;
        _kecepatanX = 0;
        _kecepatanY = 0;
    }

    public void Luncurkan(float laju)
    {
        _lajuDasar = Math.Clamp(laju, 4f, 10f);
        _kecepatanX = _lajuDasar * 0.65f;
        _kecepatanY = -_lajuDasar;
    }

    public void Bergerak(int lebarLayar, int batasAtas)
    {
        _x += _kecepatanX;
        _y += _kecepatanY;

        if (_x <= 0)
        {
            _x = 0;
            _kecepatanX = Math.Abs(_kecepatanX);
        }
        else if (_x + Ukuran >= lebarLayar)
        {
            _x = lebarLayar - Ukuran;
            _kecepatanX = -Math.Abs(_kecepatanX);
        }

        if (_y <= batasAtas)
        {
            _y = batasAtas;
            _kecepatanY = Math.Abs(_kecepatanY);
        }
    }

    public void PantulHorizontal() => _kecepatanX = -_kecepatanX;

    public void PantulVertikal() => _kecepatanY = -_kecepatanY;

    public void PantulDariPapan(Rectangle areaPapan)
    {
        float pusatBola = _x + Ukuran / 2f;
        float pusatPapan = areaPapan.X + areaPapan.Width / 2f;
        float rasio = (pusatBola - pusatPapan) / (areaPapan.Width / 2f);
        rasio = Math.Clamp(rasio, -0.95f, 0.95f);

        _kecepatanX = rasio * _lajuDasar * 1.15f;
        _kecepatanY = -Math.Abs(_lajuDasar);
        _y = areaPapan.Top - Ukuran;
    }

    public bool JatuhKeBawah(int tinggiLayar) => _y > tinggiLayar;

    public void Gambar(Graphics g)
    {
        using var kuas = new SolidBrush(Color.OrangeRed);
        g.FillEllipse(kuas, Area);
    }
}
