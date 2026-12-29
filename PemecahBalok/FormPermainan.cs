using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PemecahBalok;

public class FormPermainan : Form
{
    private const int LebarLayar = 720;
    private const int TinggiLayar = 560;
    private const int BatasAtasArena = 48;
    private const string FileSkorTertinggi = "highscore.txt";

    private readonly PapanPemain _papan;
    private readonly Bola _bola = new();
    private readonly List<Balok> _daftarBalok = new();
    private readonly List<ItemBonus> _daftarBonus = new();
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Random _acak = new();

    private bool _gerakKiri;
    private bool _gerakKanan;
    private bool _bolaMeluncur;
    private bool _permainanBerakhir;

    private int _skor;
    private int _skorTertinggi;
    private int _nyawa = 3;
    private int _level = 1;

    public FormPermainan()
    {
        Text = "Pemecah Balok OOP - Breakout";
        ClientSize = new Size(LebarLayar, TinggiLayar);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(22, 24, 34);
        DoubleBuffered = true;
        KeyPreview = true;

        _papan = new PapanPemain(LebarLayar, TinggiLayar - 40);
        MuatSkorTertinggi();
        MulaiPermainanBaru();

        KeyDown += SaatTombolDitekan;
        KeyUp += SaatTombolDilepas;

        _timer = new System.Windows.Forms.Timer { Interval = 16 };
        _timer.Tick += (_, _) => PerbaruiPermainan();
        _timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
        }
        base.Dispose(disposing);
    }

    private void MulaiPermainanBaru()
    {
        _skor = 0;
        _nyawa = 3;
        _level = 1;
        _permainanBerakhir = false;
        SiapkanLevel();
    }

    private void SiapkanLevel()
    {
        _bolaMeluncur = false;
        _daftarBonus.Clear();
        _papan.Reset(LebarLayar);
        _bola.TempelDiPapan(_papan.Area);
        SusunBalokLevel();
    }

    private void SusunBalokLevel()
    {
        _daftarBalok.Clear();
        int jumlahBaris = Math.Min(3 + _level, 6);
        int jumlahKolom = 8;
        int lebarBalok = 78;
        int tinggiBalok = 24;
        Color[] warnaBaris = { Color.Coral, Color.MediumSeaGreen, Color.MediumPurple, Color.Tomato };

        for (int baris = 0; baris < jumlahBaris; baris++)
        {
            for (int kolom = 0; kolom < jumlahKolom; kolom++)
            {
                int x = 22 + kolom * (lebarBalok + 8);
                int y = 68 + baris * (tinggiBalok + 8);

                if (baris == 0 || (baris == 1 && _level >= 2))
                {
                    _daftarBalok.Add(new BalokKeras(x, y, lebarBalok, tinggiBalok));
                }
                else if ((baris + kolom) % 5 == 0)
                {
                    _daftarBalok.Add(new BalokBonus(x, y, lebarBalok, tinggiBalok));
                }
                else
                {
                    Color warna = warnaBaris[baris % warnaBaris.Length];
                    _daftarBalok.Add(new BalokBiasa(x, y, lebarBalok, tinggiBalok, warna));
                }
            }
        }
    }

    private void PerbaruiPermainan()
    {
        if (_permainanBerakhir)
        {
            Invalidate();
            return;
        }

        if (_gerakKiri) _papan.GerakKiri();
        if (_gerakKanan) _papan.GerakKanan(LebarLayar);
        _papan.PerbaruiEfek();

        if (!_bolaMeluncur)
        {
            _bola.TempelDiPapan(_papan.Area);
            Invalidate();
            return;
        }

        _bola.Bergerak(LebarLayar, BatasAtasArena);

        if (_bola.SedangTurun && _bola.Area.IntersectsWith(_papan.Area))
        {
            _bola.PantulDariPapan(_papan.Area);
        }

        CekTabrakanBalok();
        PerbaruiItemBonus();

        if (_bola.JatuhKeBawah(TinggiLayar))
        {
            _nyawa--;
            if (_nyawa <= 0)
            {
                _permainanBerakhir = true;
            }
            else
            {
                _bolaMeluncur = false;
                _bola.TempelDiPapan(_papan.Area);
            }
        }

        if (_daftarBalok.Count == 0)
        {
            _level++;
            SiapkanLevel();
        }

        Invalidate();
    }

    private void CekTabrakanBalok()
    {
        for (int i = _daftarBalok.Count - 1; i >= 0; i--)
        {
            Balok balok = _daftarBalok[i];
            if (!_bola.Area.IntersectsWith(balok.Area))
            {
                continue;
            }

            int tumpangX = Math.Min(_bola.Area.Right - balok.Area.Left, balok.Area.Right - _bola.Area.Left);
            int tumpangY = Math.Min(_bola.Area.Bottom - balok.Area.Top, balok.Area.Bottom - _bola.Area.Top);
            if (tumpangX < tumpangY)
                _bola.PantulHorizontal();
            else
                _bola.PantulVertikal();

            TambahSkor(balok.SaatKena());

            if (balok.SudahHancur)
            {
                if (balok.MenjatuhkanBonus)
                {
                    JenisBonus jenis = _acak.Next(2) == 0
                        ? JenisBonus.PerlebarPapan
                        : JenisBonus.TambahNyawa;
                    _daftarBonus.Add(new ItemBonus(
                        balok.Area.X + balok.Area.Width / 2,
                        balok.Area.Bottom,
                        jenis));
                }
                _daftarBalok.RemoveAt(i);
            }

            break;
        }
    }

    private void PerbaruiItemBonus()
    {
        for (int i = _daftarBonus.Count - 1; i >= 0; i--)
        {
            ItemBonus item = _daftarBonus[i];
            item.Bergerak();

            if (item.Area.IntersectsWith(_papan.Area))
            {
                if (item.Jenis == JenisBonus.PerlebarPapan)
                {
                    _papan.AktifkanPerlebar(LebarLayar);
                }
                else
                {
                    _nyawa = Math.Min(5, _nyawa + 1);
                }
                TambahSkor(20);
                _daftarBonus.RemoveAt(i);
            }
            else if (item.SudahLewatBawah(TinggiLayar))
            {
                _daftarBonus.RemoveAt(i);
            }
        }
    }

    private void TambahSkor(int poin)
    {
        _skor += poin;
        if (_skor > _skorTertinggi)
        {
            _skorTertinggi = _skor;
            SimpanSkorTertinggi();
        }
    }

    private void MuatSkorTertinggi()
    {
        if (File.Exists(FileSkorTertinggi) &&
            int.TryParse(File.ReadAllText(FileSkorTertinggi), out int nilai))
        {
            _skorTertinggi = Math.Max(0, nilai);
        }
    }

    private void SimpanSkorTertinggi()
    {
        try
        {
            File.WriteAllText(FileSkorTertinggi, _skorTertinggi.ToString());
        }
        catch
        {
            // Abaikan jika gagal menulis file
        }
    }

    private void SaatTombolDitekan(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Left or Keys.A) _gerakKiri = true;
        if (e.KeyCode is Keys.Right or Keys.D) _gerakKanan = true;

        if (e.KeyCode == Keys.Space && !_bolaMeluncur && !_permainanBerakhir)
        {
            _bolaMeluncur = true;
            float lajuLevel = 5.5f + (_level - 1) * 0.6f;
            _bola.Luncurkan(lajuLevel);
        }

        if (e.KeyCode == Keys.R && _permainanBerakhir)
        {
            MulaiPermainanBaru();
        }
    }

    private void SaatTombolDilepas(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Left or Keys.A) _gerakKiri = false;
        if (e.KeyCode is Keys.Right or Keys.D) _gerakKanan = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        GambarPanelInformasi(g);

        List<IBisaDigambar> semuaObjek = new() { _papan, _bola };
        semuaObjek.AddRange(_daftarBalok);
        semuaObjek.AddRange(_daftarBonus);

        foreach (IBisaDigambar objek in semuaObjek)
        {
            objek.Gambar(g);
        }

        if (_permainanBerakhir)
        {
            GambarPesanTengah(g, "PERMAINAN BERAKHIR — Tekan R untuk Main Lagi");
        }
        else if (!_bolaMeluncur)
        {
            GambarPesanTengah(g, $"LEVEL {_level} — Tekan SPASI untuk Meluncurkan Bola");
        }
    }

    private void GambarPanelInformasi(Graphics g)
    {
        using var kuasPanel = new SolidBrush(Color.FromArgb(35, 38, 54));
        g.FillRectangle(kuasPanel, 0, 0, LebarLayar, BatasAtasArena);

        using var font = new Font("Segoe UI", 11, FontStyle.Bold);
        using var kuasTeks = new SolidBrush(Color.White);
        string statusBonus = _papan.SedangMelebar ? " | BONUS: LEBAR" : "";
        string info = $"Skor: {_skor}   |   Tertinggi: {_skorTertinggi}   |   Level: {_level}   |   Nyawa: {_nyawa}{statusBonus}";
        g.DrawString(info, font, kuasTeks, 16, 13);
    }

    private void GambarPesanTengah(Graphics g, string pesan)
    {
        using var font = new Font("Segoe UI", 13, FontStyle.Bold);
        using var kuasLatar = new SolidBrush(Color.FromArgb(190, 0, 0, 0));
        using var kuasTeks = new SolidBrush(Color.Gold);

        SizeF ukuran = g.MeasureString(pesan, font);
        RectangleF kotak = new(
            (LebarLayar - ukuran.Width) / 2 - 16,
            TinggiLayar / 2f + 30,
            ukuran.Width + 32,
            ukuran.Height + 16);

        g.FillRectangle(kuasLatar, kotak);
        g.DrawString(pesan, font, kuasTeks, kotak.X + 16, kotak.Y + 8);
    }
}
