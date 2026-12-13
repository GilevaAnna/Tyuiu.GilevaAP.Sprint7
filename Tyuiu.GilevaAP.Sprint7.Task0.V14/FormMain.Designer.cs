namespace Tyuiu.GilevaAP.Sprint7.Task0.V14
{
    partial class FormMain_GAP
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            menuStripMain_GAP = new MenuStrip();
            MenuItemFile_GAP = new ToolStripMenuItem();
            MenuItemOpen_GAP = new ToolStripMenuItem();
            MenuItemSave_GAP = new ToolStripMenuItem();
            MenuItemHelp_GAP = new ToolStripMenuItem();
            MenuItemGuide_GAP = new ToolStripMenuItem();
            MenuItemAbout_GAP = new ToolStripMenuItem();
            buttonOpenFile_GAP = new Button();
            buttonSaveFile_GAP = new Button();
            buttonSortTime_GAP = new Button();
            buttonStatistics_GAP = new Button();
            labelSearch_GAP = new Label();
            textBoxSearch_GAP = new TextBox();
            dataGridViewRoutes_GAP = new DataGridView();
            groupBoxInputData_GAP = new GroupBox();
            buttonDeleteRoute_GAP = new Button();
            buttonAddRoute_GAP = new Button();
            comboBoxInputType_GAP = new ComboBox();
            textBoxInputTime_GAP = new TextBox();
            textBoxInputEnd_GAP = new TextBox();
            textBoxInputStart_GAP = new TextBox();
            textBoxInputNote_GAP = new TextBox();
            textBoxInputDate_GAP = new TextBox();
            textBoxInputNumber_GAP = new TextBox();
            labelNote_GAP = new Label();
            labelTime_GAP = new Label();
            labelEnd_GAP = new Label();
            labelStart_GAP = new Label();
            labelDate_GAP = new Label();
            labelNumber_GAP = new Label();
            labelType_GAP = new Label();
            groupBoxStats_GAP = new GroupBox();
            textBoxOutputStats_GAP = new TextBox();
            chartRoutesTime_GAP = new System.Windows.Forms.DataVisualization.Charting.Chart();
            openFileDialogTask_GAP = new OpenFileDialog();
            saveFileDialogTask_GAP = new SaveFileDialog();
            toolTipInfo_GAP = new ToolTip(components);
            menuStripMain_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_GAP).BeginInit();
            groupBoxInputData_GAP.SuspendLayout();
            groupBoxStats_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartRoutesTime_GAP).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain_GAP
            // 
            menuStripMain_GAP.ImageScalingSize = new Size(32, 32);
            menuStripMain_GAP.Items.AddRange(new ToolStripItem[] { MenuItemFile_GAP, MenuItemHelp_GAP, MenuItemAbout_GAP });
            menuStripMain_GAP.Location = new Point(0, 0);
            menuStripMain_GAP.Name = "menuStripMain_GAP";
            menuStripMain_GAP.Size = new Size(1624, 40);
            menuStripMain_GAP.TabIndex = 0;
            menuStripMain_GAP.Text = "menuStrip1";
            // 
            // MenuItemFile_GAP
            // 
            MenuItemFile_GAP.DropDownItems.AddRange(new ToolStripItem[] { MenuItemOpen_GAP, MenuItemSave_GAP });
            MenuItemFile_GAP.Name = "MenuItemFile_GAP";
            MenuItemFile_GAP.Size = new Size(90, 36);
            MenuItemFile_GAP.Text = "Файл";
            MenuItemFile_GAP.ToolTipText = "Действия с файлом";
            // 
            // MenuItemOpen_GAP
            // 
            MenuItemOpen_GAP.Name = "MenuItemOpen_GAP";
            MenuItemOpen_GAP.Size = new Size(313, 44);
            MenuItemOpen_GAP.Text = "Открыть CSV";
            // 
            // MenuItemSave_GAP
            // 
            MenuItemSave_GAP.Name = "MenuItemSave_GAP";
            MenuItemSave_GAP.Size = new Size(313, 44);
            MenuItemSave_GAP.Text = "Сохранить CSV";
            // 
            // MenuItemHelp_GAP
            // 
            MenuItemHelp_GAP.DropDownItems.AddRange(new ToolStripItem[] { MenuItemGuide_GAP });
            MenuItemHelp_GAP.Name = "MenuItemHelp_GAP";
            MenuItemHelp_GAP.Size = new Size(126, 36);
            MenuItemHelp_GAP.Text = "Справка";
            MenuItemHelp_GAP.ToolTipText = "Подсказка";
            // 
            // MenuItemGuide_GAP
            // 
            MenuItemGuide_GAP.Name = "MenuItemGuide_GAP";
            MenuItemGuide_GAP.Size = new Size(451, 44);
            MenuItemGuide_GAP.Text = "Руководство пользователя ";
            MenuItemGuide_GAP.Click += MenuItemGuide_GAP_Click;
            // 
            // MenuItemAbout_GAP
            // 
            MenuItemAbout_GAP.Name = "MenuItemAbout_GAP";
            MenuItemAbout_GAP.Size = new Size(183, 36);
            MenuItemAbout_GAP.Text = "О программе";
            MenuItemAbout_GAP.ToolTipText = "Информация о программе";
            MenuItemAbout_GAP.Click += MenuItemAbout_GAP_Click;
            // 
            // buttonOpenFile_GAP
            // 
            buttonOpenFile_GAP.Location = new Point(0, 43);
            buttonOpenFile_GAP.Name = "buttonOpenFile_GAP";
            buttonOpenFile_GAP.Size = new Size(188, 46);
            buttonOpenFile_GAP.TabIndex = 1;
            buttonOpenFile_GAP.Text = "Открыть CSV";
            toolTipInfo_GAP.SetToolTip(buttonOpenFile_GAP, "Открыть нужный файл");
            buttonOpenFile_GAP.UseVisualStyleBackColor = true;
            buttonOpenFile_GAP.Click += buttonOpenFile_GAP_Click;
            // 
            // buttonSaveFile_GAP
            // 
            buttonSaveFile_GAP.Location = new Point(194, 43);
            buttonSaveFile_GAP.Name = "buttonSaveFile_GAP";
            buttonSaveFile_GAP.Size = new Size(208, 46);
            buttonSaveFile_GAP.TabIndex = 2;
            buttonSaveFile_GAP.Text = "Сохранить CSV";
            toolTipInfo_GAP.SetToolTip(buttonSaveFile_GAP, " Сохранить нужный файл");
            buttonSaveFile_GAP.UseVisualStyleBackColor = true;
            buttonSaveFile_GAP.Click += buttonSaveFile_GAP_Click;
            // 
            // buttonSortTime_GAP
            // 
            buttonSortTime_GAP.Location = new Point(408, 43);
            buttonSortTime_GAP.Name = "buttonSortTime_GAP";
            buttonSortTime_GAP.Size = new Size(169, 46);
            buttonSortTime_GAP.TabIndex = 3;
            buttonSortTime_GAP.Text = "Сортировать ";
            toolTipInfo_GAP.SetToolTip(buttonSortTime_GAP, "Сортировать таблицу по времени");
            buttonSortTime_GAP.UseVisualStyleBackColor = true;
            buttonSortTime_GAP.Click += buttonSortTime_GAP_Click;
            // 
            // buttonStatistics_GAP
            // 
            buttonStatistics_GAP.Location = new Point(583, 43);
            buttonStatistics_GAP.Name = "buttonStatistics_GAP";
            buttonStatistics_GAP.Size = new Size(150, 46);
            buttonStatistics_GAP.TabIndex = 4;
            buttonStatistics_GAP.Text = "Статистика";
            toolTipInfo_GAP.SetToolTip(buttonStatistics_GAP, "Показывает диаграмму по таблице");
            buttonStatistics_GAP.UseVisualStyleBackColor = true;
            buttonStatistics_GAP.Click += buttonStatistics_GAP_Click;
            // 
            // labelSearch_GAP
            // 
            labelSearch_GAP.AutoSize = true;
            labelSearch_GAP.Location = new Point(762, 50);
            labelSearch_GAP.Name = "labelSearch_GAP";
            labelSearch_GAP.Size = new Size(94, 32);
            labelSearch_GAP.TabIndex = 5;
            labelSearch_GAP.Text = "Поиск: ";
            // 
            // textBoxSearch_GAP
            // 
            textBoxSearch_GAP.Location = new Point(862, 47);
            textBoxSearch_GAP.Name = "textBoxSearch_GAP";
            textBoxSearch_GAP.Size = new Size(267, 39);
            textBoxSearch_GAP.TabIndex = 6;
            textBoxSearch_GAP.TextChanged += textBoxSearch_GAP_TextChanged;
            // 
            // dataGridViewRoutes_GAP
            // 
            dataGridViewRoutes_GAP.AllowUserToAddRows = false;
            dataGridViewRoutes_GAP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRoutes_GAP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRoutes_GAP.Location = new Point(0, 95);
            dataGridViewRoutes_GAP.Name = "dataGridViewRoutes_GAP";
            dataGridViewRoutes_GAP.RowHeadersVisible = false;
            dataGridViewRoutes_GAP.RowHeadersWidth = 82;
            dataGridViewRoutes_GAP.Size = new Size(1129, 612);
            dataGridViewRoutes_GAP.TabIndex = 7;
            // 
            // groupBoxInputData_GAP
            // 
            groupBoxInputData_GAP.Controls.Add(buttonDeleteRoute_GAP);
            groupBoxInputData_GAP.Controls.Add(buttonAddRoute_GAP);
            groupBoxInputData_GAP.Controls.Add(comboBoxInputType_GAP);
            groupBoxInputData_GAP.Controls.Add(textBoxInputTime_GAP);
            groupBoxInputData_GAP.Controls.Add(textBoxInputEnd_GAP);
            groupBoxInputData_GAP.Controls.Add(textBoxInputStart_GAP);
            groupBoxInputData_GAP.Controls.Add(textBoxInputNote_GAP);
            groupBoxInputData_GAP.Controls.Add(textBoxInputDate_GAP);
            groupBoxInputData_GAP.Controls.Add(textBoxInputNumber_GAP);
            groupBoxInputData_GAP.Controls.Add(labelNote_GAP);
            groupBoxInputData_GAP.Controls.Add(labelTime_GAP);
            groupBoxInputData_GAP.Controls.Add(labelEnd_GAP);
            groupBoxInputData_GAP.Controls.Add(labelStart_GAP);
            groupBoxInputData_GAP.Controls.Add(labelDate_GAP);
            groupBoxInputData_GAP.Controls.Add(labelNumber_GAP);
            groupBoxInputData_GAP.Controls.Add(labelType_GAP);
            groupBoxInputData_GAP.Location = new Point(1135, 95);
            groupBoxInputData_GAP.Name = "groupBoxInputData_GAP";
            groupBoxInputData_GAP.Size = new Size(481, 612);
            groupBoxInputData_GAP.TabIndex = 8;
            groupBoxInputData_GAP.TabStop = false;
            groupBoxInputData_GAP.Text = "Добавить маршрут";
            // 
            // buttonDeleteRoute_GAP
            // 
            buttonDeleteRoute_GAP.Location = new Point(268, 492);
            buttonDeleteRoute_GAP.Name = "buttonDeleteRoute_GAP";
            buttonDeleteRoute_GAP.Size = new Size(207, 52);
            buttonDeleteRoute_GAP.TabIndex = 16;
            buttonDeleteRoute_GAP.Text = "Удалить";
            buttonDeleteRoute_GAP.UseVisualStyleBackColor = true;
            buttonDeleteRoute_GAP.Click += buttonDeleteRoute_GAP_Click;
            // 
            // buttonAddRoute_GAP
            // 
            buttonAddRoute_GAP.Location = new Point(6, 492);
            buttonAddRoute_GAP.Name = "buttonAddRoute_GAP";
            buttonAddRoute_GAP.Size = new Size(203, 52);
            buttonAddRoute_GAP.TabIndex = 15;
            buttonAddRoute_GAP.Text = "Добавить";
            buttonAddRoute_GAP.UseVisualStyleBackColor = true;
            buttonAddRoute_GAP.Click += buttonAddRoute_GAP_Click;
            // 
            // comboBoxInputType_GAP
            // 
            comboBoxInputType_GAP.FormattingEnabled = true;
            comboBoxInputType_GAP.Location = new Point(239, 49);
            comboBoxInputType_GAP.Name = "comboBoxInputType_GAP";
            comboBoxInputType_GAP.Size = new Size(242, 40);
            comboBoxInputType_GAP.TabIndex = 14;
            // 
            // textBoxInputTime_GAP
            // 
            textBoxInputTime_GAP.Location = new Point(239, 338);
            textBoxInputTime_GAP.Name = "textBoxInputTime_GAP";
            textBoxInputTime_GAP.Size = new Size(242, 39);
            textBoxInputTime_GAP.TabIndex = 12;
            // 
            // textBoxInputEnd_GAP
            // 
            textBoxInputEnd_GAP.Location = new Point(239, 278);
            textBoxInputEnd_GAP.Name = "textBoxInputEnd_GAP";
            textBoxInputEnd_GAP.Size = new Size(242, 39);
            textBoxInputEnd_GAP.TabIndex = 11;
            // 
            // textBoxInputStart_GAP
            // 
            textBoxInputStart_GAP.Location = new Point(239, 221);
            textBoxInputStart_GAP.Name = "textBoxInputStart_GAP";
            textBoxInputStart_GAP.Size = new Size(242, 39);
            textBoxInputStart_GAP.TabIndex = 10;
            // 
            // textBoxInputNote_GAP
            // 
            textBoxInputNote_GAP.Location = new Point(239, 395);
            textBoxInputNote_GAP.Name = "textBoxInputNote_GAP";
            textBoxInputNote_GAP.Size = new Size(242, 39);
            textBoxInputNote_GAP.TabIndex = 9;
            // 
            // textBoxInputDate_GAP
            // 
            textBoxInputDate_GAP.Location = new Point(239, 162);
            textBoxInputDate_GAP.Name = "textBoxInputDate_GAP";
            textBoxInputDate_GAP.Size = new Size(242, 39);
            textBoxInputDate_GAP.TabIndex = 8;
            // 
            // textBoxInputNumber_GAP
            // 
            textBoxInputNumber_GAP.Location = new Point(239, 105);
            textBoxInputNumber_GAP.Name = "textBoxInputNumber_GAP";
            textBoxInputNumber_GAP.Size = new Size(242, 39);
            textBoxInputNumber_GAP.TabIndex = 7;
            // 
            // labelNote_GAP
            // 
            labelNote_GAP.AutoSize = true;
            labelNote_GAP.Location = new Point(6, 395);
            labelNote_GAP.Name = "labelNote_GAP";
            labelNote_GAP.Size = new Size(161, 32);
            labelNote_GAP.TabIndex = 6;
            labelNote_GAP.Text = "Примечание:";
            // 
            // labelTime_GAP
            // 
            labelTime_GAP.AutoSize = true;
            labelTime_GAP.Location = new Point(6, 338);
            labelTime_GAP.Name = "labelTime_GAP";
            labelTime_GAP.Size = new Size(232, 32);
            labelTime_GAP.TabIndex = 5;
            labelTime_GAP.Text = "Время в пути (мин):";
            // 
            // labelEnd_GAP
            // 
            labelEnd_GAP.AutoSize = true;
            labelEnd_GAP.Location = new Point(6, 278);
            labelEnd_GAP.Name = "labelEnd_GAP";
            labelEnd_GAP.Size = new Size(180, 32);
            labelEnd_GAP.TabIndex = 4;
            labelEnd_GAP.Text = "Конечная ост. :";
            // 
            // labelStart_GAP
            // 
            labelStart_GAP.AutoSize = true;
            labelStart_GAP.Location = new Point(6, 221);
            labelStart_GAP.Name = "labelStart_GAP";
            labelStart_GAP.Size = new Size(191, 32);
            labelStart_GAP.TabIndex = 3;
            labelStart_GAP.Text = "Начальная ост. :";
            // 
            // labelDate_GAP
            // 
            labelDate_GAP.AutoSize = true;
            labelDate_GAP.Location = new Point(6, 162);
            labelDate_GAP.Name = "labelDate_GAP";
            labelDate_GAP.Size = new Size(182, 32);
            labelDate_GAP.TabIndex = 2;
            labelDate_GAP.Text = "Дата введения:";
            // 
            // labelNumber_GAP
            // 
            labelNumber_GAP.AutoSize = true;
            labelNumber_GAP.Location = new Point(6, 105);
            labelNumber_GAP.Name = "labelNumber_GAP";
            labelNumber_GAP.Size = new Size(211, 32);
            labelNumber_GAP.TabIndex = 1;
            labelNumber_GAP.Text = "Номер маршрута:";
            // 
            // labelType_GAP
            // 
            labelType_GAP.AutoSize = true;
            labelType_GAP.Location = new Point(6, 49);
            labelType_GAP.Name = "labelType_GAP";
            labelType_GAP.Size = new Size(199, 32);
            labelType_GAP.TabIndex = 0;
            labelType_GAP.Text = "Вид транспорта: ";
            // 
            // groupBoxStats_GAP
            // 
            groupBoxStats_GAP.Controls.Add(textBoxOutputStats_GAP);
            groupBoxStats_GAP.Location = new Point(2, 713);
            groupBoxStats_GAP.Name = "groupBoxStats_GAP";
            groupBoxStats_GAP.Size = new Size(854, 387);
            groupBoxStats_GAP.TabIndex = 9;
            groupBoxStats_GAP.TabStop = false;
            groupBoxStats_GAP.Text = "Статистика";
            // 
            // textBoxOutputStats_GAP
            // 
            textBoxOutputStats_GAP.Location = new Point(10, 38);
            textBoxOutputStats_GAP.Multiline = true;
            textBoxOutputStats_GAP.Name = "textBoxOutputStats_GAP";
            textBoxOutputStats_GAP.Size = new Size(825, 343);
            textBoxOutputStats_GAP.TabIndex = 10;
            // 
            // chartRoutesTime_GAP
            // 
            chartArea1.Name = "ChartArea1";
            chartRoutesTime_GAP.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartRoutesTime_GAP.Legends.Add(legend1);
            chartRoutesTime_GAP.Location = new Point(862, 713);
            chartRoutesTime_GAP.Name = "chartRoutesTime_GAP";
            chartRoutesTime_GAP.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartRoutesTime_GAP.Series.Add(series1);
            chartRoutesTime_GAP.Size = new Size(754, 387);
            chartRoutesTime_GAP.TabIndex = 10;
            chartRoutesTime_GAP.Text = "chart1";
            // 
            // openFileDialogTask_GAP
            // 
            openFileDialogTask_GAP.FileName = "openFileDialogTask";
            // 
            // FormMain_GAP
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1624, 1112);
            Controls.Add(chartRoutesTime_GAP);
            Controls.Add(groupBoxStats_GAP);
            Controls.Add(groupBoxInputData_GAP);
            Controls.Add(dataGridViewRoutes_GAP);
            Controls.Add(textBoxSearch_GAP);
            Controls.Add(labelSearch_GAP);
            Controls.Add(buttonStatistics_GAP);
            Controls.Add(buttonSortTime_GAP);
            Controls.Add(buttonSaveFile_GAP);
            Controls.Add(buttonOpenFile_GAP);
            Controls.Add(menuStripMain_GAP);
            MainMenuStrip = menuStripMain_GAP;
            Name = "FormMain_GAP";
            Text = "Городской транспорт | Спринт 7 | Таск 0 | Вариант 14 | Гилёва А. П.";
            Load += FormMain_GAP_Load;
            menuStripMain_GAP.ResumeLayout(false);
            menuStripMain_GAP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_GAP).EndInit();
            groupBoxInputData_GAP.ResumeLayout(false);
            groupBoxInputData_GAP.PerformLayout();
            groupBoxStats_GAP.ResumeLayout(false);
            groupBoxStats_GAP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartRoutesTime_GAP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain_GAP;
        private ToolStripMenuItem MenuItemFile_GAP;
        private ToolStripMenuItem MenuItemOpen_GAP;
        private ToolStripMenuItem MenuItemSave_GAP;
        private ToolStripMenuItem MenuItemHelp_GAP;
        private ToolStripMenuItem MenuItemGuide_GAP;
        private ToolStripMenuItem MenuItemAbout_GAP;
        private Button buttonOpenFile_GAP;
        private Button buttonSaveFile_GAP;
        private Button buttonSortTime_GAP;
        private Button buttonStatistics_GAP;
        private Label labelSearch_GAP;
        private TextBox textBoxSearch_GAP;
        private DataGridView dataGridViewRoutes_GAP;
        private GroupBox groupBoxInputData_GAP;
        private Button buttonDeleteRoute_GAP;
        private Button buttonAddRoute_GAP;
        private ComboBox comboBoxInputType_GAP;
        private TextBox textBoxInputTime_GAP;
        private TextBox textBoxInputEnd_GAP;
        private TextBox textBoxInputStart_GAP;
        private TextBox textBoxInputNote_GAP;
        private TextBox textBoxInputDate_GAP;
        private TextBox textBoxInputNumber_GAP;
        private Label labelNote_GAP;
        private Label labelTime_GAP;
        private Label labelEnd_GAP;
        private Label labelStart_GAP;
        private Label labelDate_GAP;
        private Label labelNumber_GAP;
        private Label labelType_GAP;
        private GroupBox groupBoxStats_GAP;
        private TextBox textBoxOutputStats_GAP;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRoutesTime_GAP;
        private OpenFileDialog openFileDialogTask_GAP;
        private SaveFileDialog saveFileDialogTask_GAP;
        private ToolTip toolTipInfo_GAP;
    }
}
