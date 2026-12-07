using System.Drawing.Drawing2D;
using Logika;

namespace Aplikasi;

public sealed class PanelGrid : Panel
{
    private const int N = BankSoal.UkuranGrid;

    private Soal? _soal;
    private bool _tampilkanBukti;
    private bool _tampilkanGarisPrediksi;
    private bool _tampilkanTitikPrediksi;

    public PanelGrid()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void TampilkanSoal(Soal soal)
    {
        _soal = soal;
        _tampilkanBukti = false;
        _tampilkanGarisPrediksi = false;
        _tampilkanTitikPrediksi = false;
        Invalidate();
    }

    public void TampilkanBukti()
    {
        _tampilkanBukti = true;
        Invalidate();
    }

    public void TampilkanGarisPrediksi()
    {
        _tampilkanGarisPrediksi = true;
        Invalidate();
    }

    public void TampilkanTitikPrediksi()
    {
        _tampilkanGarisPrediksi = true;
        _tampilkanTitikPrediksi = true;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        const float kiri = 44, kanan = 20, atas = 18, bawah = 40;
        var sisi = Math.Min(Width - kiri - kanan, Height - atas - bawah);
        if (sisi < 100)
            return;

        var sel = sisi / N;
        var x0 = kiri + (Width - kiri - kanan - sisi) / 2;
        var y0 = atas;
        float Px(double x) => x0 + (float)x * sel;
        float Py(double y) => y0 + (float)(N - y) * sel;

        using var penGrid = new Pen(Color.FromArgb(220, 224, 230), 1);
        using var penSumbu = new Pen(Color.FromArgb(40, 40, 40), 2);
        using var fontAngka = new Font("Segoe UI", 10);
        using var sikatAngka = new SolidBrush(Color.DimGray);
        for (var i = 0; i <= N; i++)
        {
            g.DrawLine(penGrid, Px(i), Py(0), Px(i), Py(N));
            g.DrawLine(penGrid, Px(0), Py(i), Px(N), Py(i));
            g.DrawString(i.ToString(), fontAngka, sikatAngka, Px(i) - 6, Py(0) + 4);
            g.DrawString(i.ToString(), fontAngka, sikatAngka, Px(0) - 26, Py(i) - 9);
        }
        g.DrawLine(penSumbu, Px(0), Py(0), Px(N), Py(0));
        g.DrawLine(penSumbu, Px(0), Py(0), Px(0), Py(N));

        if (_soal is null)
            return;

        var garis = _soal.Garis;
        var area = new RectangleF(Px(0), Py(N), sisi, sisi);

        if (_soal.GarisTerlihatSejakAwal || _tampilkanBukti)
            GambarGaris(g, garis, area, Px, Py);

        if (_tampilkanBukti)
            GambarSegitiga(g, garis, Px, Py);

        if (_tampilkanGarisPrediksi && _soal.XPrediksi is int xp)
            GambarPrediksi(g, _soal, xp, _tampilkanTitikPrediksi, area, Px, Py);

        GambarTitik(g, _soal, Px, Py);
    }

    private static void GambarGaris(Graphics g, Garis garis, RectangleF area, Func<double, float> px, Func<double, float> py)
    {
        using var pena = new Pen(Color.FromArgb(47, 109, 181), 3);
        var keadaan = g.Save();
        g.SetClip(area);
        if (garis.IsTegak)
        {
            g.DrawLine(pena, px(garis.A.X), py(0), px(garis.A.X), py(N));
        }
        else
        {
            var m = (double)garis.Naik / garis.Maju;
            double TinggiDi(double x) => garis.A.Y + m * (x - garis.A.X);
            g.DrawLine(pena, px(0), py(TinggiDi(0)), px(N), py(TinggiDi(N)));
        }
        g.Restore(keadaan);
    }

    private static void GambarSegitiga(Graphics g, Garis garis, Func<double, float> px, Func<double, float> py)
    {
        var a = new PointF(px(garis.A.X), py(garis.A.Y));
        var b = new PointF(px(garis.B.X), py(garis.B.Y));
        var c = new PointF(px(garis.B.X), py(garis.A.Y));
        using var isi = new SolidBrush(Color.FromArgb(110, 255, 233, 168));
        using var tepi = new Pen(Color.FromArgb(201, 138, 0), 2) { DashStyle = DashStyle.Dash };
        var titik = new[] { a, c, b };
        g.FillPolygon(isi, titik);
        g.DrawPolygon(tepi, titik);

        using var huruf = new Font("Segoe UI", 12, FontStyle.Bold);
        using var sikat = new SolidBrush(Color.FromArgb(138, 90, 0));
        g.DrawString($"maju = {garis.Maju}", huruf, sikat, (a.X + c.X) / 2 - 38, a.Y + 6);
        g.DrawString($"naik = {garis.Naik}", huruf, sikat, c.X + 8, (c.Y + b.Y) / 2 - 10);
    }

    private static void GambarPrediksi(Graphics g, Soal soal, int x, bool denganTitik, RectangleF area, Func<double, float> px, Func<double, float> py)
    {
        using var pena = new Pen(Color.SeaGreen, 2) { DashStyle = DashStyle.Dash };
        using var huruf = new Font("Segoe UI", 12, FontStyle.Bold);
        using var sikat = new SolidBrush(Color.SeaGreen);
        g.DrawLine(pena, px(x), py(0), px(x), py(N));
        g.DrawString($"x = {x}", huruf, sikat, px(x) - 22, area.Top - 2);

        if (denganTitik && soal.TinggiPrediksi is Pecahan tinggi)
        {
            var titikX = px(x);
            var titikY = py((double)tinggi.Pembilang / tinggi.Penyebut);
            g.FillEllipse(sikat, titikX - 7, titikY - 7, 14, 14);
            g.DrawString($"({x}, {tinggi})", huruf, sikat, titikX + 10, titikY - 26);
        }
    }

    private static void GambarTitik(Graphics g, Soal soal, Func<double, float> px, Func<double, float> py)
    {
        using var isi = new SolidBrush(Color.FromArgb(192, 57, 43));
        using var tepi = new Pen(Color.White, 2);
        using var huruf = new Font("Segoe UI", 12, FontStyle.Bold);
        foreach (var (nama, titik) in new[] { ("A", soal.A), ("B", soal.B) })
        {
            var x = px(titik.X);
            var y = py(titik.Y);
            g.FillEllipse(isi, x - 7, y - 7, 14, 14);
            g.DrawEllipse(tepi, x - 7, y - 7, 14, 14);
            var teks = soal.KoordinatTerlihat ? $"{nama}{titik}" : nama;
            g.DrawString(teks, huruf, isi, x + 10, y - 26);
        }
    }
}
