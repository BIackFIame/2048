using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using System.Collections.ObjectModel;

namespace Game2048
{
    public partial class GameWindow2048 : Window
    {
        private GameField2048 _gameField;
        private int _score;
        private TextBlock? _scoreTextBlock;
        public ObservableCollection<GameTile2048> GameTiles { get; set; }

        public GameWindow2048()
        {
            GameTiles = new ObservableCollection<GameTile2048>();
            InitializeComponent();
            DataContext = this;
            _gameField = new GameField2048();
            StartGame();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
            this.KeyDown += OnKeyDown;
            _scoreTextBlock = this.FindControl<TextBlock>("ScoreTextBlock");
        }

        private void StartGame()
        {
            _score = 0;
            _gameField.ClearField();
            GameTiles.Clear();

            for (int i = 0; i < GameField2048.Size; i++)
            {
                for (int j = 0; j < GameField2048.Size; j++)
                {
                    GameTiles.Add(new GameTile2048 { Value = _gameField.Field[i, j] });
                }
            }

            _gameField.AddNewNumber();
            UpdateUI();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Left:
                    Movable2048.MoveLeft(_gameField, ref _score);
                    break;
                case Key.Right:
                    Movable2048.MoveRight(_gameField, ref _score);
                    break;
                case Key.Up:
                    Movable2048.MoveUp(_gameField, ref _score);
                    break;
                case Key.Down:
                    Movable2048.MoveDown(_gameField, ref _score);
                    break;
            }

            if (_gameField.CanMove())
            {
                UpdateUI();
            }
            else
            {
                CheckGameOver();
            }
        }

        private void UpdateUI()
        {
            for (int i = 0; i < GameField2048.Size; i++)
            {
                for (int j = 0; j < GameField2048.Size; j++)
                {
                    GameTiles[i * GameField2048.Size + j].Value = _gameField.Field[i, j];
                }
            }
            if (_scoreTextBlock != null)
            {
                _scoreTextBlock.Text = $"Score: {_score}";
            }
        }


        private void CheckGameOver()
        {
            if (!_gameField.CanMove())
            {
                ShowEndGameDialog();
            }
        }

        private void ShowEndGameDialog()
        {
            var dialog = new Window
            {
                Title = "Игра закончилась",
                Width = 300,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false
            };

            var stackPanel = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            stackPanel.Children.Add(new TextBlock { Text = $"Ваш счет: {_score}", Margin = new Thickness(10) });

            var restartButton = new Button { Content = "Сыграть ещё раз", Margin = new Thickness(10) };
            restartButton.Click += (_, __) =>
            {
                StartGame();
                dialog.Close();
            };
            stackPanel.Children.Add(restartButton);

            var exitButton = new Button { Content = "Выход", Margin = new Thickness(10) };
            exitButton.Click += (_, __) => this.Close();
            stackPanel.Children.Add(exitButton);

            dialog.Content = stackPanel;
            dialog.ShowDialog(this);
        }

    }
}
