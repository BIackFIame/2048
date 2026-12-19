namespace Game2048
{
    public static class Movable2048
    {
        private const int Size = GameField2048.Size;

        public static void MoveLeft(GameField2048 gameField, ref int score)
        {
            bool needToAddNewNumber = false;
            int[,] field = gameField.Field;

            for (int i = 0; i < Size; i++)
            {
                int lastMerged = -1;
                for (int j = 1; j < Size; j++)
                {
                    if (field[i, j] == 0) continue;

                    int k = j;
                    while (k > 0 && field[i, k - 1] == 0)
                    {
                        field[i, k - 1] = field[i, k];
                        field[i, k] = 0;
                        k--;
                        needToAddNewNumber = true;
                    }

                    if (k - 1 != lastMerged && k > 0 && field[i, k - 1] == field[i, k])
                    {
                        field[i, k - 1] *= 2;
                        field[i, k] = 0;
                        lastMerged = k - 1;
                        score += field[i, k - 1];
                        needToAddNewNumber = true;
                    }
                }
            }

            if (needToAddNewNumber) gameField.AddNewNumber();
        }

        public static void MoveRight(GameField2048 gameField, ref int score)
        {
            bool needToAddNewNumber = false;
            int[,] field = gameField.Field;

            for (int i = 0; i < Size; i++)
            {
                int lastMerged = -1;
                for (int j = Size - 2; j >= 0; j--)
                {
                    if (field[i, j] == 0) continue;

                    int k = j;
                    while (k < Size - 1 && field[i, k + 1] == 0)
                    {
                        field[i, k + 1] = field[i, k];
                        field[i, k] = 0;
                        k++;
                        needToAddNewNumber = true;
                    }

                    if (k + 1 != lastMerged && k < Size - 1 && field[i, k + 1] == field[i, k])
                    {
                        field[i, k + 1] *= 2;
                        field[i, k] = 0;
                        lastMerged = k + 1;
                        score += field[i, k + 1];
                        needToAddNewNumber = true;
                    }
                }
            }

            if (needToAddNewNumber) gameField.AddNewNumber();
        }

        public static void MoveUp(GameField2048 gameField, ref int score)
        {
            bool needToAddNewNumber = false;
            int[,] field = gameField.Field;

            for (int j = 0; j < Size; j++)
            {
                int lastMerged = -1;
                for (int i = 1; i < Size; i++)
                {
                    if (field[i, j] == 0) continue;

                    int k = i;
                    while (k > 0 && field[k - 1, j] == 0)
                    {
                        field[k - 1, j] = field[k, j];
                        field[k, j] = 0;
                        k--;
                        needToAddNewNumber = true;
                    }

                    if (k - 1 != lastMerged && k > 0 && field[k - 1, j] == field[k, j])
                    {
                        field[k - 1, j] *= 2;
                        field[k, j] = 0;
                        lastMerged = k - 1;
                        score += field[k - 1, j];
                        needToAddNewNumber = true;
                    }
                }
            }

            if (needToAddNewNumber) gameField.AddNewNumber();
        }

        public static void MoveDown(GameField2048 gameField, ref int score)
        {
            bool needToAddNewNumber = false;
            int[,] field = gameField.Field;

            for (int j = 0; j < Size; j++)
            {
                int lastMerged = -1;
                for (int i = Size - 2; i >= 0; i--)
                {
                    if (field[i, j] == 0) continue;

                    int k = i;
                    while (k < Size - 1 && field[k + 1, j] == 0)
                    {
                        field[k + 1, j] = field[k, j];
                        field[k, j] = 0;
                        k++;
                        needToAddNewNumber = true;
                    }

                    if (k + 1 != lastMerged && k < Size - 1 && field[k + 1, j] == field[k, j])
                    {
                        field[k + 1, j] *= 2;
                        field[k, j] = 0;
                        lastMerged = k + 1;
                        score += field[k + 1, j];
                        needToAddNewNumber = true;
                    }
                }
            }

            if (needToAddNewNumber) gameField.AddNewNumber();
        }
    }
}
