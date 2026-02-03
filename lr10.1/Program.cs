using System;
using System.IO;
using System.Linq;

namespace MatrixSumDifference
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа для вычисления разности сумм элементов матриц из файлов");

            try
            {
                // Ввод путей к файлам
                Console.Write("Введите путь к первому файлу с матрицей: ");
                string filePath1 = Console.ReadLine();

                Console.Write("Введите путь ко второму файлу с матрицей: ");
                string filePath2 = Console.ReadLine();

                // Считывание матриц из файлов
                int[,] matrix1 = ReadMatrixFromFile(filePath1);
                int[,] matrix2 = ReadMatrixFromFile(filePath2);

                // Вычисление сумм элементов
                int sum1 = CalculateMatrixSum(matrix1);
                int sum2 = CalculateMatrixSum(matrix2);

                // Вычисление разности
                int difference = sum1 - sum2;

                // Вывод результатов
                Console.WriteLine("\nРезультаты:");
                Console.WriteLine($"Матрица 1 ({matrix1.GetLength(0)}x{matrix1.GetLength(1)}): сумма = {sum1}");
                Console.WriteLine($"Матрица 2 ({matrix2.GetLength(0)}x{matrix2.GetLength(1)}): сумма = {sum2}");
                Console.WriteLine($"Разность сумм (матрица1 - матрица2) = {difference}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        /// <summary>
        /// Считывает матрицу из файла
        /// </summary>
        /// <param name="filePath">Путь к файлу</param>
        /// <returns>Двумерный массив, представляющий матрицу</returns>
        static int[,] ReadMatrixFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
                throw new ArgumentException("Файл пуст");

            // Определение размерности матрицы
            int rowCount = lines.Length;
            string[] firstLineNumbers = lines[0].Split(new char[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int colCount = firstLineNumbers.Length;

            int[,] matrix = new int[rowCount, colCount];

            // Заполнение матрицы
            for (int i = 0; i < rowCount; i++)
            {
                string[] numbers = lines[i].Split(new char[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

                if (numbers.Length != colCount)
                    throw new ArgumentException($"Несовпадение количества элементов в строке {i + 1}");

                for (int j = 0; j < colCount; j++)
                {
                    if (!int.TryParse(numbers[j], out int value))
                        throw new ArgumentException($"Некорректное число в строке {i + 1}, столбце {j + 1}");

                    matrix[i, j] = value;
                }
            }

            Console.WriteLine($"Загружена матрица {rowCount}x{colCount} из файла: {Path.GetFileName(filePath)}");
            return matrix;
        }

        /// <summary>
        /// Вычисляет сумму всех элементов матрицы
        /// </summary>
        /// <param name="matrix">Матрица</param>
        /// <returns>Сумма всех элементов</returns>
        static int CalculateMatrixSum(int[,] matrix)
        {
            int sum = 0;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sum += matrix[i, j];
                }
            }

            return sum;
        }


    }
}