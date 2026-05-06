namespace SaperGame;

public partial class Form1 : Form
{
    private const int BoardWidth = 8;
    private const int BoardHeight = 8;
    private const int MinesCount = 10;
    private readonly Button[,] _mineButtons = new Button[BoardHeight, BoardWidth];
    private readonly bool[,] _isMine = new bool[BoardHeight, BoardWidth];
    private readonly bool[,] _isOpen = new bool[BoardHeight, BoardWidth];
    private readonly bool[,] _isFlagged = new bool[BoardHeight, BoardWidth];
    private readonly Random _random = new();
    private readonly Panel _minePanel = new();
    private readonly Label _mineInfoLabel = new();
    private bool _gameOver;

    public Form1()
    {
        InitializeComponent();
        Text = "Сапер (простий)";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 500;
        Height = 550;

        BuildLayout();
        StartNewGame();
    }

    private void BuildLayout()
    {
        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(10),
            WrapContents = false
        };

        var newGameButton = new Button
        {
            Text = "Нова гра",
            Width = 130,
            Height = 35
        };
        newGameButton.Click += (_, _) => StartNewGame();

        _mineInfoLabel.AutoSize = true;
        _mineInfoLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        _mineInfoLabel.Margin = new Padding(15, 8, 0, 0);

        topPanel.Controls.Add(newGameButton);
        topPanel.Controls.Add(_mineInfoLabel);

        _minePanel.Dock = DockStyle.Fill;
        _minePanel.Padding = new Padding(20);

        Controls.Add(_minePanel);
        Controls.Add(topPanel);

        CreateMineButtons();
    }

    private void CreateMineButtons()
    {
        _minePanel.Controls.Clear();
        const int size = 45;
        for (var y = 0; y < BoardHeight; y++)
        {
            for (var x = 0; x < BoardWidth; x++)
            {
                var button = new Button
                {
                    Width = size,
                    Height = size,
                    Left = 20 + x * size,
                    Top = 20 + y * size,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Tag = new Point(x, y)
                };
                button.MouseUp += MineButtonMouseUp;
                _mineButtons[y, x] = button;
                _minePanel.Controls.Add(button);
            }
        }
    }

    private void StartNewGame()
    {
        Array.Clear(_isMine);
        Array.Clear(_isOpen);
        Array.Clear(_isFlagged);
        _gameOver = false;

        for (var y = 0; y < BoardHeight; y++)
        {
            for (var x = 0; x < BoardWidth; x++)
            {
                var btn = _mineButtons[y, x];
                btn.Text = string.Empty;
                btn.BackColor = SystemColors.Control;
                btn.Enabled = true;
            }
        }

        var placed = 0;
        while (placed < MinesCount)
        {
            var x = _random.Next(BoardWidth);
            var y = _random.Next(BoardHeight);
            if (_isMine[y, x])
            {
                continue;
            }

            _isMine[y, x] = true;
            placed++;
        }

        UpdateMineInfo();
    }

    private void MineButtonMouseUp(object? sender, MouseEventArgs e)
    {
        if (_gameOver || sender is not Button btn || btn.Tag is not Point point)
        {
            return;
        }

        var x = point.X;
        var y = point.Y;

        if (e.Button == MouseButtons.Right)
        {
            if (_isOpen[y, x])
            {
                return;
            }

            _isFlagged[y, x] = !_isFlagged[y, x];
            btn.Text = _isFlagged[y, x] ? "F" : string.Empty;
            UpdateMineInfo();
            return;
        }

        if (_isFlagged[y, x] || _isOpen[y, x])
        {
            return;
        }

        OpenCell(x, y);
        CheckWin();
    }

    private void OpenCell(int x, int y)
    {
        if (!IsInsideBoard(x, y) || _isOpen[y, x] || _isFlagged[y, x])
        {
            return;
        }

        var btn = _mineButtons[y, x];
        _isOpen[y, x] = true;
        btn.Enabled = false;

        if (_isMine[y, x])
        {
            btn.Text = "*";
            btn.BackColor = Color.IndianRed;
            ShowAllMines();
            _gameOver = true;
            MessageBox.Show("ти взлетів на воздух", "Сапер");
            return;
        }

        var nearby = CountNearbyMines(x, y);
        if (nearby > 0)
        {
            btn.Text = nearby.ToString();
        }
        else
        {
            btn.Text = string.Empty;
            for (var dy = -1; dy <= 1; dy++)
            {
                for (var dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0)
                    {
                        continue;
                    }

                    OpenCell(x + dx, y + dy);
                }
            }
        }
    }

    private int CountNearbyMines(int x, int y)
    {
        var count = 0;
        for (var dy = -1; dy <= 1; dy++)
        {
            for (var dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                var nx = x + dx;
                var ny = y + dy;
                if (IsInsideBoard(nx, ny) && _isMine[ny, nx])
                {
                    count++;
                }
            }
        }

        return count;
    }

    private bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < BoardWidth && y >= 0 && y < BoardHeight;
    }

    private void ShowAllMines()
    {
        for (var y = 0; y < BoardHeight; y++)
        {
            for (var x = 0; x < BoardWidth; x++)
            {
                var btn = _mineButtons[y, x];
                btn.Enabled = false;
                if (_isMine[y, x])
                {
                    btn.Text = "*";
                    btn.BackColor = Color.LightPink;
                }
            }
        }
    }

    private void CheckWin()
    {
        var openedSafeCells = 0;
        for (var y = 0; y < BoardHeight; y++)
        {
            for (var x = 0; x < BoardWidth; x++)
            {
                if (_isOpen[y, x] && !_isMine[y, x])
                {
                    openedSafeCells++;
                }
            }
        }

        var safeCells = BoardWidth * BoardHeight - MinesCount;
        if (openedSafeCells == safeCells)
        {
            _gameOver = true;
            ShowAllMines();
            MessageBox.Show("Перемога! Ти відкрив усі безпечні клітинки.", "Сапер");
        }
    }

    private void UpdateMineInfo()
    {
        var flagsCount = 0;
        for (var y = 0; y < BoardHeight; y++)
        {
            for (var x = 0; x < BoardWidth; x++)
            {
                if (_isFlagged[y, x])
                {
                    flagsCount++;
                }
            }
        }

        _mineInfoLabel.Text = $"Міни: {MinesCount} | Прапорці: {flagsCount}";
    }
}
