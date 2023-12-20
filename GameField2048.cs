using System.Collections.Generic;
using System;

namespace Game2048

{
    public class GameField2048
    {
        public const int Size = 4;
        public int[,] Field { get; private set; }
        private Random _random;
        public int NextNumber { get; private set; }

        public GameField2048()
        {
            Field = new int[Size, Size];
            _random = new Random();
        }

        public void ClearField()
        {
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    Field[i, j] = 0;
        }
        public void GenerateNextNumber()
        {
        NextNumber = _random.NextDouble() < 0.9 ? 2 : 4;
        }

        public void AddNewNumber()
        {
            List<(int x, int y)> emptyCells = new List<(int x, int y)>();
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (Field[i, j] == 0)
                    {
                        emptyCells.Add((i, j));
                    }
                }
            }

            if (emptyCells.Count > 0)
            {
                var (x, y) = emptyCells[_random.Next(emptyCells.Count)];
                Field[x, y] = NextNumber; // Использование предсгенерированного числа
                GenerateNextNumber(); // Генерация следующего числа для будущего хода
            }
        }


        public bool CanMove()
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (Field[i, j] == 0) return true; // Есть пустая клетка

                    // Проверка возможности объединения с правой клеткой
                    if (j < Size - 1 && Field[i, j] == Field[i, j + 1]) return true;

                    // Проверка возможности объединения с нижней клеткой
                    if (i < Size - 1 && Field[i, j] == Field[i + 1, j]) return true;
                }
            }
            return false; // Ходов больше нет
        }
    }
}
