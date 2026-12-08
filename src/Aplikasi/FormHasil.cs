using Logika;

namespace Aplikasi;

public enum PilihanHasil
{
    MenuUtama,
    Ulangi,
    Berikutnya,
}

public class FormHasil : Form
{
    public PilihanHasil Pilihan { get; private set; } = PilihanHasil.MenuUtama;

    public FormHasil(HasilLevel hasil, bool adaLevelBerikutnya)
    {
        ArgumentNullException.ThrowIfNull(hasil);

        Text = $"Penyelidik Garis - Hasil Level {hasil.NomorLevel}";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 14);

        var susunan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            Padding = new Padding(24),
        };
        susunan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        susunan.Controls.Add(Tengah(new Label
        {
            Text = $"Level {hasil.NomorLevel} selesai!",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 139, 46),
            AutoSize = true,
        }), 0, 0);
        susunan.Controls.Add(Tengah(new Label
        {
            Text = Bintang(hasil.Bintang),
            Font = new Font("Segoe UI", 36),
            ForeColor = Color.FromArgb(242, 183, 5),
            AutoSize = true,
        }), 0, 1);
        susunan.Controls.Add(Tengah(new Label
        {
            Text = $"Skor: {hasil.Skor} dari {hasil.SkorMaksimal}",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
        }), 0, 2);

        var kotakKesalahan = new GroupBox
        {
            Text = "Kesalahan yang paling sering muncul",
            Size = new Size(720, 150),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 12, 0, 12),
        };
        kotakKesalahan.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 8, 12, 8),
            Text = RingkasKesalahan(hasil),
        });
        susunan.Controls.Add(kotakKesalahan, 0, 3);

        var catatan = hasil.LevelBerikutnyaBaruTerbuka
            ? $"Level {hasil.NomorLevel + 1} sekarang terbuka. Progresmu sudah tersimpan."
            : "Progresmu sudah tersimpan.";
        susunan.Controls.Add(Tengah(new Label { Text = catatan, AutoSize = true, ForeColor = Color.DimGray }), 0, 4);

        var tombol = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 16, 0, 0),
        };
        tombol.Controls.Add(BuatTombol("Ulangi level", PilihanHasil.Ulangi));
        if (adaLevelBerikutnya)
            tombol.Controls.Add(BuatTombol("Level berikutnya", PilihanHasil.Berikutnya));
        tombol.Controls.Add(BuatTombol("Menu utama", PilihanHasil.MenuUtama));
        susunan.Controls.Add(tombol, 0, 5);

        Controls.Add(susunan);
    }

    private static Label Tengah(Label label)
    {
        label.Anchor = AnchorStyles.None;
        label.Margin = new Padding(0, 0, 0, 6);
        return label;
    }

    private static string Bintang(int jumlah) =>
        string.Join(" ", Enumerable.Range(1, ProgresPemain.BintangMaksimal).Select(i => i <= jumlah ? "\u2605" : "\u2606"));

    private static string RingkasKesalahan(HasilLevel hasil)
    {
        if (hasil.Kesalahan.Count == 0)
            return "Tidak ada kesalahan. Hebat!";

        return string.Join(Environment.NewLine,
            hasil.Kesalahan
                .OrderByDescending(k => k.Value)
                .Take(3)
                .Select(k => $"\u2022  {k.Key}: {k.Value} kali"));
    }

    private Button BuatTombol(string teks, PilihanHasil pilihan)
    {
        var tombol = new Button
        {
            Text = teks,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(14, 6, 14, 6),
            Margin = new Padding(10),
        };
        tombol.Click += (_, _) =>
        {
            Pilihan = pilihan;
            DialogResult = DialogResult.OK;
        };
        return tombol;
    }
}
