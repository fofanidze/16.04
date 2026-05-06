namespace MemeGallery;

public partial class Form1 : Form
{
    private readonly List<string> _memePaths = new();
    private readonly PictureBox _memePicture = new();
    private readonly Label _memeCounterLabel = new();
    private int _currentMemeIndex;

    public Form1()
    {
        InitializeComponent();
        Text = "Галерея мемів";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 900;
        Height = 700;

        BuildLayout();
        LoadMemes();
    }

    private void BuildLayout()
    {
        _memePicture.Dock = DockStyle.Fill;
        _memePicture.SizeMode = PictureBoxSizeMode.Zoom;
        _memePicture.BorderStyle = BorderStyle.FixedSingle;

        var buttonsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 70,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(12),
            WrapContents = false
        };

        var prevButton = new Button
        {
            Text = "Назад",
            Width = 120,
            Height = 40
        };
        prevButton.Click += (_, _) => ShowPreviousMeme();

        var nextButton = new Button
        {
            Text = "Вперед",
            Width = 120,
            Height = 40
        };
        nextButton.Click += (_, _) => ShowNextMeme();

        _memeCounterLabel.AutoSize = true;
        _memeCounterLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        _memeCounterLabel.Margin = new Padding(20, 10, 0, 0);

        buttonsPanel.Controls.Add(prevButton);
        buttonsPanel.Controls.Add(nextButton);
        buttonsPanel.Controls.Add(_memeCounterLabel);

        Controls.Add(_memePicture);
        Controls.Add(buttonsPanel);
    }

    private void LoadMemes()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var memeDir = Path.Combine(baseDir, "Memes");
        if (!Directory.Exists(memeDir))
        {
            _memeCounterLabel.Text = "Папка Memes не знайдена";
            return;
        }

        var extensions = new[] { "*.jpg", "*.jpeg", "*.png", "*.webp", "*.gif" };
        foreach (var ext in extensions)
        {
            _memePaths.AddRange(Directory.GetFiles(memeDir, ext));
        }

        _memePaths.Sort();
        if (_memePaths.Count == 0)
        {
            _memeCounterLabel.Text = "Меми не знайдені";
            return;
        }

        _currentMemeIndex = 0;
        ShowCurrentMeme();
    }

    private void ShowCurrentMeme()
    {
        if (_memePaths.Count == 0)
        {
            return;
        }

        _memePicture.Image?.Dispose();
        _memePicture.Image = Image.FromFile(_memePaths[_currentMemeIndex]);
        _memeCounterLabel.Text = $"Мем {_currentMemeIndex + 1} з {_memePaths.Count}";
    }

    private void ShowNextMeme()
    {
        if (_memePaths.Count == 0)
        {
            return;
        }

        _currentMemeIndex = (_currentMemeIndex + 1) % _memePaths.Count;
        ShowCurrentMeme();
    }

    private void ShowPreviousMeme()
    {
        if (_memePaths.Count == 0)
        {
            return;
        }

        _currentMemeIndex = (_currentMemeIndex - 1 + _memePaths.Count) % _memePaths.Count;
        ShowCurrentMeme();
    }
}
