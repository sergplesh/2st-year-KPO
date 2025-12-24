using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WormsAndApples
{
    public partial class MainWindow : Window
    {
        private const int GridSize = 20;
        private const int CellSize = 20;
        private const int InitialWormsCount = 5;
        private const double AppleSpawnThresholdLow = 0.05;
        private const double AppleSpawnThresholdHigh = 0.20;
        private const int BaseAppleSpawnCount = 2;
        private const int MaxAppleSpawnCount = 10;

        private const int PopulationChangeDelay = 15;
        private DateTime _lastPopulationChangeTime = DateTime.MinValue;
        private bool _populationChangeAllowed = true;

        private readonly Random _random = new Random();
        private readonly object _lock = new object();
        private readonly object _fileLock = new object();
        private readonly string _logFilePath = "worms_log.txt";

        private List<Worm> _worms = new List<Worm>();
        private HashSet<Point> _apples = new HashSet<Point>();
        private bool _isRunning = false;
        private DispatcherTimer _timer;
        private Canvas _gameCanvas;
        private int _appleSpawnCounter = 0;
        private const int AppleSpawnFrequency = 3;

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            _gameCanvas = new Canvas
            {
                Width = GridSize * CellSize,
                Height = GridSize * CellSize,
                Background = Brushes.White
            };

            GameContainer.Content = _gameCanvas;

            lock (_fileLock)
            {
                File.WriteAllText(_logFilePath, string.Empty);
            }

            for (int i = 0; i < InitialWormsCount; i++)
            {
                var position = GetRandomEmptyPosition(ensureUnique: true);
                if (position.HasValue)
                {
                    AddWorm(position.Value);
                }
            }

            SpawnApples(50);

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };
            _timer.Tick += (s, e) => UpdateGame();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                _timer.Stop();
                StartButton.Content = "Start";
                _isRunning = false;
            }
            else
            {
                _timer.Start();
                StartButton.Content = "Stop";
                _isRunning = true;
            }
        }

        private void UpdateGame()
        {
            lock (_lock)
            {
                _populationChangeAllowed = (DateTime.Now - _lastPopulationChangeTime).TotalSeconds >= 3;

                _appleSpawnCounter++;

                if (_appleSpawnCounter % AppleSpawnFrequency == 0)
                {
                    int applesToSpawn = CalculateApplesToSpawn();
                    SpawnApples(applesToSpawn);
                    LogAction($"Заспавнено {applesToSpawn} яблок");
                }

                Parallel.ForEach(_worms, worm =>
                {
                    var oldPosition = worm.Position;
                    worm.Move(_apples, GridSize);

                    while (_worms.Any(w => w != worm && w.Position == worm.Position))
                    {
                        worm.Position = oldPosition;
                        worm.MoveRandomly(GridSize);
                    }

                    LogAction($"Червяк {worm.Id} переместился в позиции ({worm.Position.X}, {worm.Position.Y})");
                });

                var eatenApples = new HashSet<Point>();
                foreach (var worm in _worms)
                {
                    if (_apples.Contains(worm.Position))
                    {
                        eatenApples.Add(worm.Position);
                        worm.EatApple();
                        LogAction($"Червяк {worm.Id} съел яблоко в позиции ({worm.Position.X}, {worm.Position.Y})");
                    }
                }

                foreach (var apple in eatenApples)
                {
                    _apples.Remove(apple);
                }

                if (_populationChangeAllowed)
                {
                    AdjustWormPopulation();
                }

                DrawGame();
            }
        }

        private int CalculateApplesToSpawn()
        {
            double coverage = (double)_apples.Count / (GridSize * GridSize);

            if (coverage < AppleSpawnThresholdLow)
            {
                return Math.Min(MaxAppleSpawnCount, BaseAppleSpawnCount + 5);
            }
            else if (coverage < AppleSpawnThresholdHigh)
            {
                return BaseAppleSpawnCount + 2;
            }
            else
            {
                return BaseAppleSpawnCount;
            }
        }

        private void AdjustWormPopulation()
        {
            double coverage = (double)_apples.Count / (GridSize * GridSize);

            if (coverage < AppleSpawnThresholdLow && _worms.Count > 2)
            {
                _worms.RemoveRange(0, 2);
                _lastPopulationChangeTime = DateTime.Now;
                _populationChangeAllowed = false;
                LogAction("2 червяка покинули поле (слишком мало яблок)");
            }
            else if (coverage > AppleSpawnThresholdHigh)
            {
                for (int i = 0; i < 3; i++)
                {
                    var position = GetRandomEmptyPosition(ensureUnique: true);
                    if (position.HasValue)
                    {
                        AddWorm(position.Value);
                    }
                }
                _lastPopulationChangeTime = DateTime.Now;
                _populationChangeAllowed = false;
                LogAction("3 новых червяка прибыло на поле (слишком много яблок)");
            }
        }

        private void SpawnApples(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var position = GetRandomEmptyPosition();
                if (position.HasValue)
                {
                    _apples.Add(position.Value);
                }
            }
        }

        private Point? GetRandomEmptyPosition(bool ensureUnique = false)
        {
            List<Point> emptyPositions = new List<Point>();

            for (int x = 0; x < GridSize; x++)
            {
                for (int y = 0; y < GridSize; y++)
                {
                    var point = new Point(x, y);
                    bool positionOccupied = _apples.Contains(point) ||
                                         _worms.Any(w => w.Position == point);

                    if (!positionOccupied)
                    {
                        emptyPositions.Add(point);
                    }
                }
            }

            if (emptyPositions.Count == 0)
                return null;

            if (ensureUnique && _worms.Count > 0)
            {
                return emptyPositions.OrderByDescending(p =>
                    _worms.Min(w => Math.Pow(w.Position.X - p.X, 2) +
                    Math.Pow(w.Position.Y - p.Y, 2)))
                    .FirstOrDefault();
            }

            return emptyPositions[_random.Next(emptyPositions.Count)];
        }

        private void AddWorm(Point position)
        {
            var worm = new Worm(_worms.Count + 1, position);
            _worms.Add(worm);
        }

        private void DrawGame()
        {
            _gameCanvas.Children.Clear();

            for (int i = 0; i <= GridSize; i++)
            {
                var verticalLine = new Line
                {
                    X1 = i * CellSize,
                    Y1 = 0,
                    X2 = i * CellSize,
                    Y2 = GridSize * CellSize,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                _gameCanvas.Children.Add(verticalLine);

                var horizontalLine = new Line
                {
                    X1 = 0,
                    Y1 = i * CellSize,
                    X2 = GridSize * CellSize,
                    Y2 = i * CellSize,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                _gameCanvas.Children.Add(horizontalLine);
            }

            foreach (var apple in _apples)
            {
                var ellipse = new Ellipse
                {
                    Width = CellSize - 4,
                    Height = CellSize - 4,
                    Fill = Brushes.Red,
                    Stroke = Brushes.DarkRed,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(ellipse, apple.X * CellSize + 2);
                Canvas.SetTop(ellipse, apple.Y * CellSize + 2);
                _gameCanvas.Children.Add(ellipse);
            }

            foreach (var worm in _worms.OrderBy(w => w.Id))
            {
                var ellipse = new Ellipse
                {
                    Width = CellSize - 4,
                    Height = CellSize - 4,
                    Fill = Brushes.Green,
                    Stroke = Brushes.DarkGreen,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(ellipse, worm.Position.X * CellSize + 2);
                Canvas.SetTop(ellipse, worm.Position.Y * CellSize + 2);
                _gameCanvas.Children.Add(ellipse);

                var text = new TextBlock
                {
                    Text = worm.Id.ToString(),
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Canvas.SetLeft(text, worm.Position.X * CellSize + CellSize / 2 - 5);
                Canvas.SetTop(text, worm.Position.Y * CellSize + CellSize / 2 - 7);
                _gameCanvas.Children.Add(text);
            }

            StatsTextBlock.Text = $"Worms: {_worms.Count} | Apples: {_apples.Count} | Coverage: {(_apples.Count * 100.0 / (GridSize * GridSize)):0.00}% | Next Spawn in: {AppleSpawnFrequency - (_appleSpawnCounter % AppleSpawnFrequency)}";
        }

        private void LogAction(string message)
        {
            lock (_fileLock)
            {
                try
                {
                    File.AppendAllText(_logFilePath, $"{DateTime.Now:HH:mm:ss.fff} - {message}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка записи в файл с логгированием: {ex.Message}");
                }
            }
        }
    }

    public class Worm
    {
        public int Id { get; }
        public Point Position { get; set; }
        public int ApplesEaten { get; private set; }

        private readonly Random _random = new Random();

        public Worm(int id, Point initialPosition)
        {
            Id = id;
            Position = initialPosition;
            ApplesEaten = 0;
        }

        public void Move(HashSet<Point> apples, int gridSize)
        {
            Point? nearestApple = FindNearestApple(apples);
            if (nearestApple.HasValue)
            {
                MoveTowards(nearestApple.Value);
            }
            else
            {
                MoveRandomly(gridSize);
            }
        }

        private Point? FindNearestApple(HashSet<Point> apples)
        {
            if (apples.Count == 0)
                return null;

            Point nearest = apples.First();
            double minDistance = double.MaxValue;

            foreach (var apple in apples)
            {
                double distance = Math.Pow(Position.X - apple.X, 2) + Math.Pow(Position.Y - apple.Y, 2);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = apple;
                }
            }

            return nearest;
        }

        private void MoveTowards(Point target)
        {
            int dx = Math.Sign(target.X - Position.X);
            int dy = Math.Sign(target.Y - Position.Y);

            if (_random.NextDouble() < 0.3)
            {
                if (dx != 0 && dy != 0)
                {
                    if (_random.NextDouble() < 0.5)
                        dx = 0;
                    else
                        dy = 0;
                }
            }

            Position = new Point(
                Math.Max(0, Math.Min(Position.X + dx, 19)),
                Math.Max(0, Math.Min(Position.Y + dy, 19)));
        }

        public void MoveRandomly(int gridSize)
        {
            int dx = _random.Next(-1, 2);
            int dy = _random.Next(-1, 2);

            Position = new Point(
                Math.Max(0, Math.Min(Position.X + dx, gridSize - 1)),
                Math.Max(0, Math.Min(Position.Y + dy, gridSize - 1)));
        }

        public void EatApple()
        {
            ApplesEaten++;
        }
    }
}