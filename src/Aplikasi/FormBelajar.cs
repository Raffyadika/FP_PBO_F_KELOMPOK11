using Logika;

namespace Aplikasi;
public class FormBelajar : Form
{
    private static readonly Color Hijau = Color.FromArgb(34, 139, 34);

    private readonly SesiLatihan _sesi;
    private readonly Label _header = new();
    private readonly PanelGrid _grid = new();
    private readonly FlowLayoutPanel _kanan = new();
    private readonly Label _pertanyaan = new();
    private readonly Label _petunjukIsian = new();
    private readonly TextBox _naik = BuatKotak();
    private readonly TextBox _maju = BuatKotak();
    private readonly TextBox _gradien = BuatKotak();
    private readonly Button _periksa = BuatTombol("Periksa");
    private readonly FlowLayoutPanel _panelPrediksi = new();
    private readonly Label _pertanyaanPrediksi = new();
    private readonly TextBox _tinggi = BuatKotak();
    private readonly Button _periksaPrediksi = BuatTombol("Periksa prediksi");
    private readonly Label _umpanBalik = new();
    private readonly Button _lanjut = BuatTombol("Soal berikutnya");

    private bool _prediksiDimulai;
    public HasilLevel? HasilLevel { get; private set; }

    public FormBelajar(SesiLatihan sesi)
    {
        ArgumentNullException.ThrowIfNull(sesi);
        _sesi = sesi;

        BuatTampilan();

        _sesi.JawabanDiperiksa += SaatJawabanDiperiksa;
        _sesi.PrediksiDiperiksa += SaatPrediksiDiperiksa;
        _sesi.SoalBerganti += SaatSoalBerganti;
        _sesi.SkorBerubah += SaatSkorBerubah;
        _sesi.LevelSelesai += SaatLevelSelesai;

        _periksa.Click += (_, _) => _sesi.KirimJawaban(_naik.Text, _maju.Text, _gradien.Text);
        _periksaPrediksi.Click += (_, _) => _sesi.KirimPrediksi(_tinggi.Text);
        _lanjut.Click += (_, _) => _sesi.LanjutKeSoalBerikutnya();

        TampilkanSoal();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _sesi.JawabanDiperiksa -= SaatJawabanDiperiksa;
        _sesi.PrediksiDiperiksa -= SaatPrediksiDiperiksa;
        _sesi.SoalBerganti -= SaatSoalBerganti;
        _sesi.SkorBerubah -= SaatSkorBerubah;
        _sesi.LevelSelesai -= SaatLevelSelesai;
        base.OnFormClosed(e);
    }

    private void SaatJawabanDiperiksa(object? pengirim, HasilPeriksa hasil)
    {
        _umpanBalik.Text = hasil.Pesan;
        _umpanBalik.ForeColor = !hasil.Valid ? Color.DarkOrange : hasil.Benar ? Hijau : Color.Firebrick;

        if (hasil.Valid)
        {
            Warnai(_naik, hasil.NaikBenar);
            Warnai(_maju, hasil.MajuBenar);
            Warnai(_gradien, hasil.GradienBenar);
            if (hasil.Benar || _sesi.Tahap == TahapSoal.SoalSelesai)
                _grid.TampilkanBukti();
        }
        AturTahap();
    }

    private void SaatPrediksiDiperiksa(object? pengirim, HasilPeriksa hasil)
    {
        _umpanBalik.Text = hasil.Pesan;
        _umpanBalik.ForeColor = !hasil.Valid ? Color.DarkOrange : hasil.Benar ? Hijau : Color.Firebrick;
        if (hasil.Valid)
        {
            Warnai(_tinggi, hasil.Benar);
            if (hasil.Benar || _sesi.Tahap == TahapSoal.SoalSelesai)
                _grid.TampilkanTitikPrediksi();
        }
        AturTahap();
    }

    private void SaatSoalBerganti(object? pengirim, EventArgs e) => TampilkanSoal();

    private void SaatSkorBerubah(object? pengirim, int skor) => PerbaruiHeader();

    private void SaatLevelSelesai(object? pengirim, HasilLevel hasil)
    {
        HasilLevel = hasil;
        DialogResult = DialogResult.OK;
    }

    private void TampilkanSoal()
    {
        var soal = _sesi.SoalSaatIni;
        _prediksiDimulai = false;
        _pertanyaan.Text = soal.Pertanyaan;
        foreach (var kotak in new[] { _naik, _maju, _gradien, _tinggi })
        {
            kotak.Clear();
            kotak.BackColor = Color.White;
        }
        _umpanBalik.Text = "";
        _grid.TampilkanSoal(soal);
        PerbaruiHeader();
        AturTahap();
    }

    private void PerbaruiHeader() =>
        _header.Text = $"Level {_sesi.Level.Nomor}   \u00b7   Soal {_sesi.NomorSoal} dari {_sesi.JumlahSoal}   \u00b7   Skor {_sesi.Skor}";
    private void AturTahap()
    {
        var tahap = _sesi.Tahap;

        if (tahap == TahapSoal.MenungguPrediksi && !_prediksiDimulai)
        {
            _prediksiDimulai = true;
            _pertanyaanPrediksi.Text = $"Tantangan prediksi: berapa tinggi (y) garis di x = {_sesi.SoalSaatIni.XPrediksi}?";
            _grid.TampilkanGarisPrediksi();
        }

        var menungguJawaban = tahap == TahapSoal.MenungguJawaban;
        _naik.Enabled = menungguJawaban;
        _maju.Enabled = menungguJawaban;
        _gradien.Enabled = menungguJawaban;
        _periksa.Enabled = menungguJawaban;

        _panelPrediksi.Visible = _prediksiDimulai;
        _tinggi.Enabled = tahap == TahapSoal.MenungguPrediksi;
        _periksaPrediksi.Enabled = tahap == TahapSoal.MenungguPrediksi;

        _lanjut.Visible = tahap == TahapSoal.SoalSelesai;
        _lanjut.Text = _sesi.TerakhirSoal ? "Lihat hasil" : "Soal berikutnya";

        switch (tahap)
        {
            case TahapSoal.MenungguJawaban:
                AcceptButton = _periksa;
                _naik.Focus();
                break;
            case TahapSoal.MenungguPrediksi:
                AcceptButton = _periksaPrediksi;
                _tinggi.Focus();
                break;
            case TahapSoal.SoalSelesai:
                AcceptButton = _lanjut;
                _lanjut.Focus();
                break;
            default:
                AcceptButton = null;
                break;
        }
    }

    private static void Warnai(TextBox kotak, bool benar) =>
        kotak.BackColor = benar ? Color.FromArgb(220, 245, 220) : Color.FromArgb(251, 227, 227);

    private void BuatTampilan()
    {
        Text = $"Penyelidik Garis - Level {_sesi.Level.Nomor}";
        ClientSize = new Size(1240, 690);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 14);

        var akar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        akar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        akar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        akar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _header.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        _header.AutoSize = true;
        _header.Margin = new Padding(16, 10, 16, 6);
        akar.Controls.Add(_header, 0, 0);

        var badan = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        badan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        badan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        badan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _grid.Dock = DockStyle.Fill;
        _grid.Margin = new Padding(12);
        badan.Controls.Add(_grid, 0, 0);

        _kanan.Dock = DockStyle.Fill;
        _kanan.FlowDirection = FlowDirection.TopDown;
        _kanan.WrapContents = false;
        _kanan.AutoScroll = true;
        _kanan.Padding = new Padding(8);

        _pertanyaan.AutoSize = true;
        _pertanyaan.Margin = new Padding(3, 3, 3, 10);
        _kanan.Controls.Add(_pertanyaan);

        var isian = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, RowCount = 2, Margin = new Padding(3, 0, 3, 0) };
        string[] judul = { "Naik (selisih y)", "Maju (selisih x)", "Gradien" };
        TextBox[] kotak = { _naik, _maju, _gradien };
        for (var i = 0; i < 3; i++)
        {
            isian.Controls.Add(new Label { Text = judul[i], AutoSize = true, Margin = new Padding(3, 3, 12, 0) }, i, 0);
            kotak[i].Margin = new Padding(3, 0, 12, 3);
            isian.Controls.Add(kotak[i], i, 1);
        }
        _kanan.Controls.Add(isian);

        _petunjukIsian.AutoSize = true;
        _petunjukIsian.ForeColor = Color.DimGray;
        _petunjukIsian.Margin = new Padding(3, 4, 3, 8);
        _petunjukIsian.Text = "Contoh isian: 2, -3, 2/3, atau 0,5. Bila garisnya tegak, tulis gradiennya: tak terdefinisi.";
        _kanan.Controls.Add(_petunjukIsian);

        _kanan.Controls.Add(_periksa);

        _panelPrediksi.FlowDirection = FlowDirection.TopDown;
        _panelPrediksi.WrapContents = false;
        _panelPrediksi.AutoSize = true;
        _panelPrediksi.Margin = new Padding(3, 14, 3, 0);
        _panelPrediksi.Visible = false;
        _pertanyaanPrediksi.AutoSize = true;
        _panelPrediksi.Controls.Add(_pertanyaanPrediksi);
        var barisPrediksi = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        barisPrediksi.Controls.Add(_tinggi);
        barisPrediksi.Controls.Add(_periksaPrediksi);
        _panelPrediksi.Controls.Add(barisPrediksi);
        _kanan.Controls.Add(_panelPrediksi);

        _umpanBalik.AutoSize = true;
        _umpanBalik.Margin = new Padding(3, 14, 3, 8);
        _kanan.Controls.Add(_umpanBalik);

        _lanjut.Visible = false;
        _kanan.Controls.Add(_lanjut);

        _kanan.SizeChanged += (_, _) => AturLebarTeks();
        badan.Controls.Add(_kanan, 1, 0);

        akar.Controls.Add(badan, 0, 1);
        Controls.Add(akar);
        Shown += (_, _) => AturLebarTeks();
    }

    private void AturLebarTeks()
    {
        var lebar = Math.Max(200, _kanan.ClientSize.Width - 40);
        foreach (var label in new[] { _pertanyaan, _petunjukIsian, _pertanyaanPrediksi, _umpanBalik })
            label.MaximumSize = new Size(lebar, 0);
    }

    private static TextBox BuatKotak() => new() { Width = 150, Font = new Font("Segoe UI", 16) };

    private static Button BuatTombol(string teks) => new()
    {
        Text = teks,
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(14, 6, 14, 6),
        Margin = new Padding(3, 3, 12, 3),
    };
}
