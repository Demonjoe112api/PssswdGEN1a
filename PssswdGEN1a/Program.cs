// ╔══════════════════════════════════════════════════════════════╗
// ║              Şifre Üretici — Tek Dosya Sürümü               ║
// ╚══════════════════════════════════════════════════════════════╝

ApplicationConfiguration.Initialize();
Application.Run(new PasswordForm());


// ═══════════════════════════════════════════════════════════════
//  ŞİFRE ÜRETİCİ MANTIĞI
// ═══════════════════════════════════════════════════════════════
static class PasswordGenerator
{
    const string Lower = "abcdefghijklmnopqrstuvwxyz";
    const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    const string Digits = "0123456789";
    const string Symbols = "!@#$%^&*()-_=+[]{}|;:,.<>?";

    public static string Generate(int length, bool useLower, bool useUpper, bool useDigits, bool useSymbols)
    {
        string pool = "";
        if (useLower) pool += Lower;
        if (useUpper) pool += Upper;
        if (useDigits) pool += Digits;
        if (useSymbols) pool += Symbols;

        if (pool.Length == 0) return "⚠ En az bir seçenek seç!";

        var rng = new Random();
        var result = new char[length];

        // Her seçili kategoriden en az 1 karakter garantile
        int i = 0;
        if (useLower && i < length) result[i++] = Lower[rng.Next(Lower.Length)];
        if (useUpper && i < length) result[i++] = Upper[rng.Next(Upper.Length)];
        if (useDigits && i < length) result[i++] = Digits[rng.Next(Digits.Length)];
        if (useSymbols && i < length) result[i++] = Symbols[rng.Next(Symbols.Length)];

        // Kalanı rastgele doldur
        for (; i < length; i++)
            result[i] = pool[rng.Next(pool.Length)];

        // Karıştır (Fisher-Yates)
        for (int j = result.Length - 1; j > 0; j--)
        {
            int k = rng.Next(j + 1);
            (result[j], result[k]) = (result[k], result[j]);
        }

        return new string(result);
    }

    // Şifre güç skoru (0-100)
    public static (string label, Color color) GetStrength(string password)
    {
        if (password.StartsWith("⚠")) return ("—", Color.Gray);

        int score = 0;
        if (password.Length >= 8) score += 20;
        if (password.Length >= 12) score += 20;
        if (password.Length >= 16) score += 10;
        if (password.Any(char.IsLower)) score += 15;
        if (password.Any(char.IsUpper)) score += 15;
        if (password.Any(char.IsDigit)) score += 10;
        if (password.Any(c => "!@#$%^&*()-_=+[]{}|;:,.<>?".Contains(c))) score += 10;

        return score switch
        {
            >= 80 => ("Çok Güçlü 💪", Color.FromArgb(104, 211, 145)),
            >= 60 => ("Güçlü ✅", Color.FromArgb(99, 179, 237)),
            >= 40 => ("Orta ⚠️", Color.FromArgb(214, 158, 46)),
            _ => ("Zayıf ❌", Color.FromArgb(252, 129, 129)),
        };
    }
}


// ═══════════════════════════════════════════════════════════════
//  ANA PENCERE
// ═══════════════════════════════════════════════════════════════
class PasswordForm : Form
{
    // ── Renkler ─────────────────────────────────────────────────
    static readonly Color BgColor = Color.FromArgb(18, 18, 30);
    static readonly Color CardColor = Color.FromArgb(30, 30, 50);
    static readonly Color Accent = Color.FromArgb(139, 92, 246);   // mor
    static readonly Color TextMain = Color.FromArgb(237, 237, 237);
    static readonly Color TextDim = Color.FromArgb(160, 160, 180);
    static readonly Color BtnHover = Color.FromArgb(109, 62, 216);

    // ── Kontroller ──────────────────────────────────────────────
    TextBox txtPassword;
    TrackBar slider;
    Label lblLength, lblStrength;
    CheckBox chkLower, chkUpper, chkDigits, chkSymbols;
    Button btnGenerate, btnCopy, btnRandom;
    Panel pnlStrengthBar;
    Label lblCopied;

    public PasswordForm()
    {
        BuildUI();
        GeneratePassword();   // Başlangıçta bir şifre göster
    }

    // ── Şifre Üret ──────────────────────────────────────────────
    void GeneratePassword()
    {
        string pwd = PasswordGenerator.Generate(
            slider.Value,
            chkLower.Checked, chkUpper.Checked,
            chkDigits.Checked, chkSymbols.Checked
        );
        txtPassword.Text = pwd;
        UpdateStrength(pwd);
        lblCopied.Visible = false;
    }

    void UpdateStrength(string pwd)
    {
        var (label, color) = PasswordGenerator.GetStrength(pwd);
        lblStrength.Text = "Güç: " + label;
        lblStrength.ForeColor = color;
        pnlStrengthBar.BackColor = color;

        // Bar genişliği (güce göre)
        int score = label switch
        {
            var s when s.StartsWith("Çok") => 100,
            var s when s.StartsWith("Güç") => 75,
            var s when s.StartsWith("Ort") => 50,
            var s when s.StartsWith("Zay") => 25,
            _ => 0
        };
        pnlStrengthBar.Width = (int)(540 * score / 100.0);
    }

    void CopyPassword()
    {
        if (!string.IsNullOrEmpty(txtPassword.Text) && !txtPassword.Text.StartsWith("⚠"))
        {
            Clipboard.SetText(txtPassword.Text);
            lblCopied.Visible = true;

            // 2 saniye sonra "Kopyalandı" mesajını gizle
            var t = new System.Windows.Forms.Timer { Interval = 2000 };
            t.Tick += (_, _) => { lblCopied.Visible = false; t.Stop(); };
            t.Start();
        }
    }

    // ── UI Kurulumu ─────────────────────────────────────────────
    void BuildUI()
    {
        Text = "🔐 Şifre Üretici";
        Size = new Size(600, 520);
        MinimumSize = new Size(600, 520);
        BackColor = BgColor;
        ForeColor = TextMain;
        Font = new Font("Segoe UI", 9.5f);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // ── Başlık ──
        var lblTitle = L("🔐  Şifre Üretici", new Font("Segoe UI", 18f, FontStyle.Bold), TextMain, new Point(20, 18), true);
        var lblSub = L("Güvenli, rastgele şifreler üret", new Font("Segoe UI", 9.5f), TextDim, new Point(22, 60), true);

        // ── Şifre kutusu + kopyala ──
        var pnlPwd = Card(new Point(20, 90), new Size(540, 70));

        txtPassword = new TextBox
        {
            Location = new Point(12, 18),
            Size = new Size(400, 32),
            Font = new Font("Consolas", 14f, FontStyle.Bold),
            BackColor = CardColor,
            ForeColor = Color.FromArgb(180, 255, 180),
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
        };

        btnCopy = Btn("📋 Kopyala", new Point(424, 16), new Size(104, 36), CardColor, Accent);
        btnCopy.Click += (_, _) => CopyPassword();

        lblCopied = L("✅ Kopyalandı!", new Font("Segoe UI", 8.5f), Color.FromArgb(104, 211, 145), new Point(424, 56), true);
        lblCopied.Visible = false;

        pnlPwd.Controls.AddRange(new Control[] { txtPassword, btnCopy, lblCopied });

        // ── Güç göstergesi ──
        var pnlStrengthBg = new Panel { Location = new Point(20, 168), Size = new Size(540, 6), BackColor = Color.FromArgb(50, 50, 70) };
        pnlStrengthBar = new Panel { Location = new Point(0, 0), Size = new Size(0, 6), BackColor = Accent };
        pnlStrengthBg.Controls.Add(pnlStrengthBar);

        lblStrength = L("Güç: —", new Font("Segoe UI", 9f), TextDim, new Point(20, 178), true);

        // ── Uzunluk slider ──
        var pnlLen = Card(new Point(20, 205), new Size(540, 75));
        lblLength = L("Uzunluk : 16", new Font("Segoe UI", 9.5f), TextMain, new Point(12, 12), true);

        slider = new TrackBar
        {
            Location = new Point(8, 35),
            Size = new Size(520, 28),
            Minimum = 6,
            Maximum = 64,
            Value = 16,
            TickFrequency = 4,
            BackColor = CardColor,
        };
        slider.ValueChanged += (_, _) =>
        {
            lblLength.Text = $"Uzunluk : {slider.Value}";
            GeneratePassword();
        };

        pnlLen.Controls.AddRange(new Control[] { lblLength, slider });

        // ── Seçenekler ──
        var pnlOpts = Card(new Point(20, 292), new Size(540, 75));
        var lblOpts = L("Karakter Seti", new Font("Segoe UI", 9f, FontStyle.Bold), TextDim, new Point(12, 10), true);

        chkLower = Chk("abc  Küçük harf", new Point(12, 35), true);
        chkUpper = Chk("ABC  Büyük harf", new Point(160, 35), true);
        chkDigits = Chk("123  Sayı", new Point(308, 35), true);
        chkSymbols = Chk("!@#  Sembol", new Point(415, 35), true);

        foreach (var c in new[] { chkLower, chkUpper, chkDigits, chkSymbols })
            c.CheckedChanged += (_, _) => GeneratePassword();

        pnlOpts.Controls.AddRange(new Control[] { lblOpts, chkLower, chkUpper, chkDigits, chkSymbols });

        // ── Butonlar ──
        btnGenerate = Btn("🔄  Yeni Şifre", new Point(20, 385), new Size(170, 46), Accent, Color.White);
        btnRandom = Btn("🎲  Tam Rastgele", new Point(204, 385), new Size(170, 46), CardColor, Accent);

        btnGenerate.Click += (_, _) => GeneratePassword();
        btnRandom.Click += (_, _) =>
        {
            // Tüm seçenekleri aç, rastgele uzunluk
            chkLower.Checked = chkUpper.Checked = chkDigits.Checked = chkSymbols.Checked = true;
            slider.Value = new Random().Next(12, 33);
            GeneratePassword();
        };

        // Buton hover efekti
        btnGenerate.MouseEnter += (_, _) => btnGenerate.BackColor = BtnHover;
        btnGenerate.MouseLeave += (_, _) => btnGenerate.BackColor = Accent;

        // ── Alt not ──
        var lblNote = L("💡 Şifren sadece bu cihazda üretilir, hiçbir yere gönderilmez.",
            new Font("Segoe UI", 8.5f), TextDim, new Point(20, 448), true);

        Controls.AddRange(new Control[]
        {
            lblTitle, lblSub,
            pnlPwd,
            pnlStrengthBg, lblStrength,
            pnlLen, pnlOpts,
            btnGenerate, btnRandom,
            lblNote
        });
    }

    // ── Yardımcı metodlar ───────────────────────────────────────
    static Label L(string text, Font font, Color color, Point loc, bool auto)
        => new() { Text = text, Font = font, ForeColor = color, Location = loc, AutoSize = auto, BackColor = Color.Transparent };

    static Panel Card(Point loc, Size size)
    {
        var p = new Panel { Location = loc, Size = size, BackColor = Color.FromArgb(30, 30, 50) };
        p.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(55, 55, 80), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        };
        return p;
    }

    static Button Btn(string text, Point loc, Size size, Color bg, Color fg)
        => new()
        {
            Text = text,
            Location = loc,
            Size = size,
            BackColor = bg,
            ForeColor = fg,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 }
        };

    static CheckBox Chk(string text, Point loc, bool isChecked)
        => new()
        {
            Text = text,
            Location = loc,
            AutoSize = true,
            Checked = isChecked,
            ForeColor = Color.FromArgb(210, 210, 220),
            BackColor = Color.Transparent,
        };
}