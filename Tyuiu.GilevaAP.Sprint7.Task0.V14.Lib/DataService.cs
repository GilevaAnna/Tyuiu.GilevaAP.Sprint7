using System;
using System.IO;
using System.Text;
namespace Tyuiu.GilevaAP.Sprint7.Task0.V14.Lib
{
    public class DataService
    {
        public string[,] LoadFormCsv(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int rows = lines.Length;
            int cols = 7; //7 характеристик
            string[,] matrix = new string[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    if (j < parts.Length)
                    {
                        matrix[i, j] = parts[j];
                    }
                    else
                    {
                        matrix[i, j] = ""; // Заполняем пустыми строками, если данных меньше 7
                    }
                }
            }
            return matrix;
        }
        public void SaveToCsv(string path, string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            
            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string rowText = "";
                for (int j = 0; j < cols; j++)
                {
                    rowText += matrix[i, j];
                    if (j < cols - 1)
                    {
                        rowText += ';';
                    }
                }
                lines[i] = rowText;
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public int GetSumTime(string[,] matrix)
        {
            int sum = 0;
            
            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                if (int.TryParse(matrix[i, 5], out int time)) // время находится в 6-й колонке 
                {
                    sum += time;
                }
            }
            return sum;
        }
        public int GetAverageTime(string[,] matrix)
        {
            int count = matrix.GetLength(0) - 1; // исключаем заголовок
            if (count <= 0) return 0; // избегаем деления на ноль
           
            
            int sum = GetSumTime(matrix);
            double avg = (double)sum / count;
            return (int)Math.Round(avg, 2);
        }
        public int GetMinTime(string[,] matrix)
        {
            int min = int.MaxValue;
            bool found = false;

            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                if (int.TryParse(matrix[i, 5], out int current))
                {
                    if (current < min) min = current;
                    found = true;
                }
            }

            return found ? min : 0;
        }

        public int GetMaxTime(string[,] matrix)
        {
            int max = int.MinValue;
            bool found = false;

            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                if (int.TryParse(matrix[i, 5], out int current))
                {
                    if (current > max) max = current;
                    found = true;
                }
            }

            return found ? max : 0;
        }
    }
}



