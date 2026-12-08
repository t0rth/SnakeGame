using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using SnakeGame.Game;
using SnakeGame.Models;
using SnakeGame.Storage;

namespace SnakeGame;

public partial class MainWindow : Window
{
    private const string ScoresPath = "highscores.json";

    private readonly GameSettings _settings = new();
    private readonly IScoreStorage _scores = new HighScoreManager(); // зависимость от интерфейса
    private readonly DispatcherTimer _timer = new();

    private GameEngine? _engine;
    private GameMode _mode = GameMode.Classic;
    private bool _isPaused;

    public MainWindow()
    {
        InitializeComponent();

        _scores.Load(ScoresPath);

        _timer.Tick += Timer_Tick;
        KeyDown += MainWindow_KeyDown;

        GameCanvas.Width = _settings.FieldWidth * _settings.CellSize;
        GameCanvas.Height = _settings.FieldHeight * _settings.CellSize;

        Loaded += (_, _) => StartGame(GameMode.Classic);
    }

    // ===== Запуск / перезапуск =====

    private void StartGame(GameMode mode)
    {
        _timer.Stop();

        // Отписываемся от старого движка, чтобы не текли подписки
        if (_engine is not null)
        {
            _engine.ScoreChanged -= OnScoreChanged;
            _engine.GameOver -= OnGameOver;
            _engine.FoodEaten -= OnFoodEaten;
            _engine.DirectionChanged -= OnDirectionChanged;
        }

        _mode = mode;
        _isPaused = false;
        BtnPause.Content = "Пауза";

        _engine = new GameEngine(_settings, mode);

        // Подписка на события движка
        _engine.ScoreChanged += OnScoreChanged;
        _engine.GameOver += OnGameOver;
        _engine.FoodEaten += OnFoodEaten;
        _engine.DirectionChanged += OnDirectionChanged;

        _timer.Interval = TimeSpan.FromMilliseconds(_engine.CurrentTickMs);
        _timer.Start();

        ModeText.Text = mode == GameMode.Classic
            ? "Режим: Классический"
            : "Режим: Усложнённый";

        UpdateBestText();
        Render();
    }

    // ===== Обработчики событий движка =====
    private void UpdateBestText()
    {
        if (_engine is null) return;
        BestText.Text = $"Рекорд: {_scores.GetBest(_mode)}";
    }
    private void OnScoreChanged(int score)
    {
        ScoreText.Text = $"Счёт: {score}";
        UpdateBestText(); // рекорд мог обновиться на лету
    }

    private void OnFoodEaten()
    {
        // Точка расширения: здесь можно проиграть звук или показать анимацию.
        // Событие уже реализовано; UI просто подписан — доказательство слабой связанности.
    }

    private void OnDirectionChanged(Direction dir)
    {
        // Точка расширения: например, отображать текущее направление в UI.
    }

    private void OnGameOver()
    {
        _timer.Stop();
        SaveScore();
        Render();

        MessageBox.Show(
            $"Игра окончена!\nСчёт: {_engine!.Score}\nРекорд: {_scores.GetBest(_mode)}",
            "Змейка",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    // ===== Тик таймера =====

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_engine is null || _isPaused || _engine.IsGameOver) return;

        _engine.Step();

        if (_engine.IsGameOver) return; // GameOver обработан в OnGameOver

        _timer.Interval = TimeSpan.FromMilliseconds(_engine.CurrentTickMs);
        Render();
    }

    private void SaveScore()
    {
        if (_engine is null) return;

        if (_engine.Score > _scores.GetBest(_mode))
        {
            _scores.AddScore(new HighScore
            {
                Score = _engine.Score,
                Mode = _mode,
                Date = DateTime.Now
            });
            _scores.Save(ScoresPath);
            UpdateBestText();
        }
    }

    // ===== Отрисовка =====

    private void Render()
    {
        if (_engine is null) return;
        GameCanvas.Children.Clear();

        int cs = _settings.CellSize;

        // Полиморфная отрисовка всех GameObject: препятствия + еда
        var objects = new List<GameObject>();
        objects.AddRange(_engine.Field.Obstacles);
        objects.Add(_engine.Food);

        foreach (GameObject obj in objects)
        {
            GameCanvas.Children.Add(MakeCell(obj.Position, cs, obj.Color, obj.IsEllipse));
        }

        // Змейка (голова светлее)
        var segs = _engine.Snake.Segments;
        for (int i = 0; i < segs.Count; i++)
        {
            Brush brush = i == 0 ? Brushes.LimeGreen : _engine.Snake.Color;
            GameCanvas.Children.Add(MakeCell(segs[i], cs, brush, _engine.Snake.IsEllipse));
        }

        ScoreText.Text = $"Счёт: {_engine.Score}";
    }

    private static Shape MakeCell(Point p, int size, Brush brush, bool ellipse)
    {
        Shape shape = ellipse
            ? new Ellipse { Width = size, Height = size }
            : new Rectangle { Width = size - 1, Height = size - 1 };

        shape.Fill = brush;
        Canvas.SetLeft(shape, p.X * size);
        Canvas.SetTop(shape, p.Y * size);
        return shape;
    }

    // ===== Управление =====

    private void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space)
        {
            TogglePause();
            e.Handled = true;
            return;
        }

        if (_engine is null || _engine.IsGameOver || _isPaused) return;

        switch (e.Key)
        {
            case Key.Up: _engine.SetDirection(Direction.Up); e.Handled = true; break;
            case Key.Down: _engine.SetDirection(Direction.Down); e.Handled = true; break;
            case Key.Left: _engine.SetDirection(Direction.Left); e.Handled = true; break;
            case Key.Right: _engine.SetDirection(Direction.Right); e.Handled = true; break;
        }
    }

    private void TogglePause()
    {
        if (_engine is null || _engine.IsGameOver) return;

        _isPaused = !_isPaused;
        BtnPause.Content = _isPaused ? "Продолжить" : "Пауза";
        if (_isPaused) _timer.Stop(); else _timer.Start();
    }

    // ===== Кнопки =====

    private void BtnClassic_Click(object sender, RoutedEventArgs e) => StartGame(GameMode.Classic);
    private void BtnHard_Click(object sender, RoutedEventArgs e) => StartGame(GameMode.Hard);
    private void BtnPause_Click(object sender, RoutedEventArgs e) => TogglePause();
    private void BtnRestart_Click(object sender, RoutedEventArgs e) => StartGame(_mode);
}