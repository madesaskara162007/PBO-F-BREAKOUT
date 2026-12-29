using System.Drawing;

namespace PemecahBalok;

public class BalokBiasa : Balok
{
    private readonly Color _warna;

    public BalokBiasa(int x, int y, int lebar, int tinggi, Color warna)
        : base(x, y, lebar, tinggi, nyawaAwal: 1)
    {
        _warna = warna;
    }

    public override int SaatKena()
    {
        KurangiNyawa();
        return 10;
    }

    protected override Color AmbilWarna() => _warna;
}
