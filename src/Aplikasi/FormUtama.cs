using Aplikasi.Services;
using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly IReadOnlyList<Level> _daftarLevel = BankSoal.BuatSemuaLevel();

    private readonly IReadOnlyList<IPenjelasKesalahan> _penjelas = new List<IPenjelasKesalahan>
    {
        new PenjelasSelisihTertukar(),
        new PenjelasPenjumlahan(),
        new PenjelasTandaNegatif(),
        new PenjelasGradienBukanHasilBagi(),
    };

    private readonly RepositoriProgres _repositori;
    private readonly ProgresPemain _progres;
    private readonly List<Button> _tombolLevel = new();
    private readonly Label _status;

    public FormUtama()
    {
        _repositori = new RepositoriProgres(new PenyimpananBerkas("PenyelidikGaris"), _daftarLevel.Count);
        _progres = _repositori.MuatAtauBaru();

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
            ForeColor = Color.Black,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 6),
        };
        var subjudul = new Label
        {
            Text = "Latihan gradien garis untuk siswa SMP kelas 8",
            Font = new Font("Segoe UI", 16),
            ForeColor = Color.Black,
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

        var daftarTombol = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 12),
        };
        foreach (var level in _daftarLevel)
        {
            var tombol = new Button
            {
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(220, 110),
                Margin = new Padding(12),
            };
            var levelIni = level;
            tombol.Click += (_, _) => MulaiLevel(levelIni);
            _tombolLevel.Add(tombol);
            daftarTombol.Controls.Add(tombol);
        }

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
            ForeColor = Color.DimGray,
            AutoSize = true,
            Anchor = AnchorStyles.None,
        };

        susunan.Controls.Add(judul, 0, 1);
        susunan.Controls.Add(subjudul, 0, 2);
        susunan.Controls.Add(petunjuk, 0, 3);
        susunan.Controls.Add(daftarTombol, 0, 4);
        susunan.Controls.Add(keluar, 0, 5);
        susunan.Controls.Add(_status, 0, 6);
        Controls.Add(susunan);

        PerbaruiTombol();
        if (_repositori.ProgresDipulihkan)
            _status.Text = "Data progres sebelumnya tidak dapat dibaca, jadi permainan dimulai dari awal.";
    }

    private void PerbaruiTombol()
    {
        for (var i = 0; i < _daftarLevel.Count; i++)
        {
            var level = _daftarLevel[i];
            var terbuka = _progres.LevelTerbukaUntuk(level.Nomor);
            _tombolLevel[i].Enabled = terbuka;
            _tombolLevel[i].Text = terbuka
                ? $"Level {level.Nomor}{Environment.NewLine}{Bintang(_progres.BintangLevel(level.Nomor))}"
                : $"Level {level.Nomor}{Environment.NewLine}(terkunci)";
        }
    }

    private static string Bintang(int jumlah) =>
        string.Join(" ", Enumerable.Range(1, ProgresPemain.BintangMaksimal).Select(i => i <= jumlah ? "\u2605" : "\u2606"));


    private void MulaiLevel(Level level)
    {
        Hide();
        try
        {
            var lanjutMain = true;
            while (lanjutMain)
            {
                lanjutMain = false;
                var sesi = new SesiLatihan(level, _progres, _repositori, _penjelas);

                using var formBelajar = new FormBelajar(sesi);
                formBelajar.ShowDialog();
                if (formBelajar.HasilLevel is not { } hasil)
                    break;

                var adaBerikutnya = level.Nomor < _daftarLevel.Count && _progres.LevelTerbukaUntuk(level.Nomor + 1);
                using var formHasil = new FormHasil(hasil, adaBerikutnya);
                formHasil.ShowDialog();

                switch (formHasil.Pilihan)
                {
                    case PilihanHasil.Ulangi:
                        lanjutMain = true;
                        break;
                    case PilihanHasil.Berikutnya:
                        level = _daftarLevel[level.Nomor];
                        lanjutMain = true;
                        break;
                }
            }
        }
        finally
        {
            Show();
            PerbaruiTombol();
            _status.Text = "";
        }
    }
}
