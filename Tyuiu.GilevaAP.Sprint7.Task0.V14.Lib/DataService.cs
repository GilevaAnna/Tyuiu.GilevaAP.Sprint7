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
                int time = Convert.ToInt32(matrix[i, 5]); // время находится в 6-й колонке 
                sum += time;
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
            if (matrix.GetLength(0) <= 1) return 0; // если нет данных, возвращаем 0
            int min = Convert.ToInt32(matrix[1, 5]); // начинаем с первого элемента данных
            for (int i = 2; i < matrix.GetLength(0); i++)
            {
                int current = Convert.ToInt32(matrix[i, 5]);
                if (current < min)
                {
                    min = current;
                }
            }
            return min;
        }
        public int GetMaxTime(string[,] matrix)
        {
            if (matrix.GetLength(0) <= 1) return 0; // если нет данных, возвращаем 0
            int max = Convert.ToInt32(matrix[1, 5]); // начинаем с первого элемента данных
            for (int i = 2; i < matrix.GetLength(0); i++)
            {
                int current = Convert.ToInt32(matrix[i, 5]);
                if (current > max)
                {
                    max = current;
                }
            }
            return max;
        }
    }
}
    
            
    
               