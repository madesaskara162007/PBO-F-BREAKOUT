using System.Drawing;

namespace PemecahBalok;

public interface IBisaDigambar
{
    Rectangle Area { get; }
    void Gambar(Graphics g);
}
