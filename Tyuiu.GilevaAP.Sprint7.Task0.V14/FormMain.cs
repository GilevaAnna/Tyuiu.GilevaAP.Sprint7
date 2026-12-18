using System.Windows.Forms;
using System.Windows.Forms.DataVisualization;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.GilevaAP.Sprint7.Task0.V14.Lib;
namespace Tyuiu.GilevaAP.Sprint7.Task0.V14
{
    public partial class FormMain_GAP : Form
    {
        DataService ds = new DataService();
        public FormMain_GAP()
        {
            InitializeComponent();
        }
        private void FormMain_GAP_Load(object sender, EventArgs e)
        {
            string[] headers = { "Вид транспорта", "Номер маршрута", "Дата введения", "Начальная ост.", "Конечная ост.", "Время (мин)", "Примечание" };
            dataGridViewRoutes_GAP.ColumnCount = 7;
            for (int i = 0; i < 7; i++)
            {
                dataGridViewRoutes_GAP.Columns[i].HeaderText = headers[i];
                
            }
            comboBoxInputType_GAP.Items.AddRange(new string[] { "Автобус", "Трамвай", "Троллейбус", "Маршрутное такси" });
            comboBoxInputType_GAP.SelectedIndex = 0;
        }

        private void buttonOpenFile_GAP_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_GAP.ShowDialog() != DialogResult.OK) return;
            string[,] matrix = ds.LoadFormCsv(openFileDialogTask_GAP.FileName);
            string[] headers = { "Вид транспорта", "Номер маршрута", "Дата введения", "Начальная ост.", "Конечная ост.", "Время (мин)", "Примечание" };
            dataGridViewRoutes_GAP.ColumnCount = 7;
            for (int j = 0; j < 7; j++)
            {
                dataGridViewRoutes_GAP.Columns[j].HeaderText = headers[j];
            }

            dataGridViewRoutes_GAP.Rows.Clear();
            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                string[] row = new string[7];
                for (int j = 0; j < 7; j++)
                {
                    row[j] = matrix[i, j];
                }
                    dataGridViewRoutes_GAP.Rows.Add(row);
            }

        }

        private void buttonSaveFile_GAP_Click(object sender, EventArgs e)
        {
            if (saveFileDialogTask_GAP.ShowDialog() != DialogResult.OK) return;
            ds.SaveToCsv(saveFileDialogTask_GAP.FileName, GetMatrix());
            MessageBox.Show("Файл успешно сохранён!", "Сохранение");
        }
        private string[,] GetMatrix()
        {
            int rows = dataGridViewRoutes_GAP.RowCount;
            string[,] matrix = new string[rows + 1, 7];

            for (int j = 0; j < 7; j++)
            {
                matrix[0, j] = dataGridViewRoutes_GAP.Columns[j].HeaderText;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    matrix[i + 1, j] = Convert.ToString(dataGridViewRoutes_GAP.Rows[i].Cells[j].Value);
                }
            }

            return matrix;
        }

        private void buttonSortTime_GAP_Click(object sender, EventArgs e)
        {
            dataGridViewRoutes_GAP.Sort(dataGridViewRoutes_GAP.Columns[5], System.ComponentModel.ListSortDirection.Ascending);
        }

        private void buttonStatistics_GAP_Click(object sender, EventArgs e)
        {
            if (dataGridViewRoutes_GAP.RowCount == 0) return;
            string[,] matrix = GetMatrix();
            textBoxOutputStats_GAP.Text =
                $"Всего маршрутов: {matrix.GetLength(0) - 1}\r\n" +
                $"Общее время: {ds.GetSumTime(matrix)} мин.\r\n" +
                $"Среднее время: {ds.GetAverageTime(matrix)} мин.\r\n" +
                $"Минимум: {ds.GetMinTime(matrix)} мин.\r\n" +
                $" Максимум: {ds.GetMaxTime(matrix)} мин.";

            var series = chartRoutesTime_GAP.Series[0];
            series.Points.Clear();
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            chartRoutesTime_GAP.ChartAreas[0].AxisX.Interval = 1;

            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                if (int.TryParse(matrix[i, 5], out int time))
                {
                    int pointIndex = series.Points.AddXY(i, time);
                    series.Points[pointIndex].AxisLabel = matrix[i, 0] + " №" + matrix[i, 1];
                }
            }
        }

        private void buttonAddRoute_GAP_Click(object sender, EventArgs e)
        {
            dataGridViewRoutes_GAP.Rows.Add(comboBoxInputType_GAP.Text, textBoxInputNumber_GAP.Text, textBoxInputDate_GAP.Text, textBoxInputStart_GAP.Text, textBoxInputEnd_GAP.Text, textBoxInputTime_GAP.Text, textBoxInputNote_GAP.Text);
        }

        private void buttonDeleteRoute_GAP_Click(object sender, EventArgs e)
        {
            if (dataGridViewRoutes_GAP.CurrentRow != null)
            {
                dataGridViewRoutes_GAP.Rows.Remove(dataGridViewRoutes_GAP.CurrentRow);
            }
        }

        private void textBoxSearch_GAP_TextChanged(object sender, EventArgs e)
        {
            string query = textBoxSearch_GAP.Text.ToLower();
            foreach (DataGridViewRow row in dataGridViewRoutes_GAP.Rows)
            {
                bool found = false;
                for (int j = 0; j < 7; j++)
                {
                    if (Convert.ToString(row.Cells[j].Value).ToLower().Contains(query))
                    { found = true; break; }
                    row.Visible = found;
                }
            }
        }

        private void MenuItemGuide_GAP_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1. Откройте CSV.\n2. Добавьте или отредактируйте строки.\n3. Нажмите 'Статистика'.", "Руководство");
        }

        private void MenuItemAbout_GAP_Click(object sender, EventArgs e)
        {
            FormAbout_GAP formAbout = new FormAbout_GAP();
            formAbout.ShowDialog();
        }
    }
}
