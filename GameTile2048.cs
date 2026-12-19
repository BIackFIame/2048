using System.ComponentModel;

namespace Game2048
{
    public class GameTile2048 : INotifyPropertyChanged
    {
        private int _value;

        public int Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                    OnPropertyChanged(nameof(Label));
                    OnPropertyChanged(nameof(BackgroundColor));
                }
            }
        }

        public string Label => Value == 0 ? string.Empty : Value.ToString();

        public string BackgroundColor => Value switch
        {
            2 => "#eee4da",
            4 => "#ede0c8",
            8 => "#f2b179",
            16 => "#f59563",
            32 => "#f67c5f",
            64 => "#f65e3b",
            128 => "#edcf72",
            256 => "#edcc61",
            512 => "#edc850",
            1024 => "#edc53f",
            2048 => "#edc22e",
            4096 => "#3c3a32",
            8192 => "#3c3a33",
            16384 => "#3c3a34",
            32768 => "#3c3a35",
            65536 => "#3c3a36",
            131072 => "#3c3a37",
            262144 => "#3c3a38",
            524288 => "#3c3a39",
            1048576 => "#3c3a3a",
            2097152 => "#3c3a3b",
            4194304 => "#3c3a3c",
            8388608 => "#3c3a3d",
            16777216 => "#3c3a3e",
            33554432 => "#3c3a3f",
            67108864 => "#3c3a40",
            _ => "#808080", // Фон для значений выше 67108864 или для пустых плиток
        };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

