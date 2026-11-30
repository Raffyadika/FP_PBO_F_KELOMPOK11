namespace Aplikasi;

/// <summary>
/// Layar awal Penyelidik Garis (Tahap 1: kerangka). Hanya tampilan: judul, cara bermain, dan pilihan level.
/// Tidak berisi logika; level akan dihubungkan ke proyek Logika pada tahap berikutnya.
/// </summary>
public class FormUtama : Form
{
    private readonly Label _status;

    public FormUtama()
    {
        Text = "Penyelidik Garis";
        ClientSize = new Size(1200, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 14);

        var susunan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            Padding = new Padding(24),
        };
        susunan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        susunan.RowStyles.Add(new RowStyle(SizeType.Percent, 50));   // ruang atas
        for (var i = 0; i < 6; i++)
            susunan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        susunan.RowStyles.Add(new RowStyle(SizeType.Percent, 50));   // ruang bawah

        var judul = new Label
        {
            Text = "Penyelidik Garis",
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            ForeColor = Color.FromArgb(47, 109, 181),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 6),
        };
        var subjudul = new Label
        {
            Text = "Latihan gradien garis untuk siswa SMP kelas 8",
            Font = new Font("Segoe UI", 16),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 18),
        };

        var petunjuk = new GroupBox
        {
            Text = "Cara bermain",
            Size = new Size(800, 190),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 18),
        };
        petunjuk.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 8, 12, 8),
            Text = "1. Lihat dua titik atau garis di grid." + Environment.NewLine +
                   "2. Isi naik (selisih y), maju (selisih x), dan gradien." + Environment.NewLine +
                   "3. Tekan \"Periksa\", lalu baca penjelasannya.",
        });

        var daftarLevel = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 12),
        };
        var level1 = BuatTombolLevel("Level 1", true);
        level1.Click += (_, _) => _status!.Text = "Level 1 akan tersedia pada tahap berikutnya.";
        daftarLevel.Controls.Add(level1);
        daftarLevel.Controls.Add(BuatTombolLevel("Level 2" + Environment.NewLine + "(terkunci)", false));
        daftarLevel.Controls.Add(BuatTombolLevel("Level 3" + Environment.NewLine + "(terkunci)", false));

        var keluar = new Button
        {
            Text = "Keluar",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(200, 56),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 12),
        };
        keluar.Click += (_, _) => Close();

        _status = new Label
        {
            Text = "Tahap 1: kerangka aplikasi. Level dihubungkan ke logika pada tahap berikutnya.",
            ForeColor = Color.DimGray,
            AutoSize = true,
            Anchor = AnchorStyles.None,
        };

        susunan.Controls.Add(judul, 0, 1);
        susunan.Controls.Add(subjudul, 0, 2);
        susunan.Controls.Add(petunjuk, 0, 3);
        susunan.Controls.Add(daftarLevel, 0, 4);
        susunan.Controls.Add(keluar, 0, 5);
        susunan.Controls.Add(_status, 0, 6);
        Controls.Add(susunan);
    }

    private static Button BuatTombolLevel(string teks, bool aktif) => new()
    {
        Text = teks,
        Enabled = aktif,
        Font = new Font("Segoe UI", 16, FontStyle.Bold),
        Size = new Size(220, 110),
        Margin = new Padding(12),
    };
}
