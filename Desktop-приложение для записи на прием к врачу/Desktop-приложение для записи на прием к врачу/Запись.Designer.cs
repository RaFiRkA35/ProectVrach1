namespace Desktop_приложение_для_записи_на_прием_к_врачу
{
    partial class Form1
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
            TabControl tabControl1;
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            Пациенты = new TabPage();
            button3 = new Button();
            button2 = new Button();
            Добавить = new Button();
            dataGridView1 = new DataGridView();
            fullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            birthDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            phoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            patientBindingSource = new BindingSource(components);
            Врачи = new TabPage();
            button5 = new Button();
            button4 = new Button();
            button1 = new Button();
            dataGridView2 = new DataGridView();
            doctorBindingSource = new BindingSource(components);
            Записи = new TabPage();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            dataGridView3 = new DataGridView();
            appointmentBindingSource = new BindingSource(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fullNameDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            specializationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            officeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            scheduleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            idDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            doctorIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            patientIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            timeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tabControl1 = new TabControl();
            tabControl1.SuspendLayout();
            Пациенты.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)patientBindingSource).BeginInit();
            Врачи.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)doctorBindingSource).BeginInit();
            Записи.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)appointmentBindingSource).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Пациенты);
            tabControl1.Controls.Add(Врачи);
            tabControl1.Controls.Add(Записи);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(569, 291);
            tabControl1.TabIndex = 0;
            // 
            // Пациенты
            // 
            Пациенты.Controls.Add(button3);
            Пациенты.Controls.Add(button2);
            Пациенты.Controls.Add(Добавить);
            Пациенты.Controls.Add(dataGridView1);
            Пациенты.Location = new Point(4, 24);
            Пациенты.Name = "Пациенты";
            Пациенты.Padding = new Padding(3);
            Пациенты.Size = new Size(561, 263);
            Пациенты.TabIndex = 0;
            Пациенты.Text = "Пациенты";
            Пациенты.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.BackColor = Color.CornflowerBlue;
            button3.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button3.Location = new Point(461, 208);
            button3.Name = "button3";
            button3.Size = new Size(94, 33);
            button3.TabIndex = 3;
            button3.Text = "Удалить";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.CornflowerBlue;
            button2.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button2.Location = new Point(223, 208);
            button2.Name = "button2";
            button2.Size = new Size(128, 33);
            button2.TabIndex = 2;
            button2.Text = "Редактировать";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Добавить
            // 
            Добавить.BackColor = Color.CornflowerBlue;
            Добавить.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            Добавить.ForeColor = SystemColors.ControlText;
            Добавить.Location = new Point(6, 208);
            Добавить.Name = "Добавить";
            Добавить.Size = new Size(94, 33);
            Добавить.TabIndex = 1;
            Добавить.Text = "Добавить";
            Добавить.UseVisualStyleBackColor = false;
            Добавить.Click += Добавить_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.BackgroundColor = SystemColors.InactiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { fullNameDataGridViewTextBoxColumn, birthDateDataGridViewTextBoxColumn, phoneDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn });
            dataGridView1.DataSource = patientBindingSource;
            dataGridView1.Location = new Point(6, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(549, 199);
            dataGridView1.TabIndex = 0;
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            fullNameDataGridViewTextBoxColumn.DataPropertyName = "FullName";
            dataGridViewCellStyle1.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle1.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.Blue;
            fullNameDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            fullNameDataGridViewTextBoxColumn.HeaderText = "ФИО";
            fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            // 
            // birthDateDataGridViewTextBoxColumn
            // 
            birthDateDataGridViewTextBoxColumn.DataPropertyName = "BirthDate";
            dataGridViewCellStyle2.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle2.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Blue;
            birthDateDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            birthDateDataGridViewTextBoxColumn.HeaderText = "Дата рождения";
            birthDateDataGridViewTextBoxColumn.Name = "birthDateDataGridViewTextBoxColumn";
            // 
            // phoneDataGridViewTextBoxColumn
            // 
            phoneDataGridViewTextBoxColumn.DataPropertyName = "Phone";
            dataGridViewCellStyle3.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle3.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Blue;
            phoneDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            phoneDataGridViewTextBoxColumn.HeaderText = "Телефон";
            phoneDataGridViewTextBoxColumn.Name = "phoneDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            dataGridViewCellStyle4.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle4.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle4.SelectionForeColor = Color.Blue;
            emailDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle4;
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // patientBindingSource
            // 
            patientBindingSource.DataSource = typeof(Models.Patient);
            // 
            // Врачи
            // 
            Врачи.Controls.Add(button5);
            Врачи.Controls.Add(button4);
            Врачи.Controls.Add(button1);
            Врачи.Controls.Add(dataGridView2);
            Врачи.Location = new Point(4, 24);
            Врачи.Name = "Врачи";
            Врачи.Padding = new Padding(3);
            Врачи.Size = new Size(561, 263);
            Врачи.TabIndex = 1;
            Врачи.Text = "Врачи";
            Врачи.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.BackColor = Color.CornflowerBlue;
            button5.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button5.Location = new Point(455, 162);
            button5.Name = "button5";
            button5.Size = new Size(94, 33);
            button5.TabIndex = 3;
            button5.Text = "Удалить";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.CornflowerBlue;
            button4.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button4.Location = new Point(227, 162);
            button4.Name = "button4";
            button4.Size = new Size(128, 33);
            button4.TabIndex = 2;
            button4.Text = "Редактировать";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button1.Location = new Point(6, 162);
            button1.Name = "button1";
            button1.Size = new Size(94, 33);
            button1.TabIndex = 1;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.BackgroundColor = SystemColors.InactiveCaption;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, fullNameDataGridViewTextBoxColumn1, specializationDataGridViewTextBoxColumn, officeDataGridViewTextBoxColumn, scheduleDataGridViewTextBoxColumn });
            dataGridView2.DataSource = doctorBindingSource;
            dataGridView2.Location = new Point(6, 6);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(543, 150);
            dataGridView2.TabIndex = 0;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // doctorBindingSource
            // 
            doctorBindingSource.DataSource = typeof(Models.Doctor);
            // 
            // Записи
            // 
            Записи.Controls.Add(button8);
            Записи.Controls.Add(button7);
            Записи.Controls.Add(button6);
            Записи.Controls.Add(dataGridView3);
            Записи.Location = new Point(4, 24);
            Записи.Name = "Записи";
            Записи.Padding = new Padding(3);
            Записи.Size = new Size(561, 263);
            Записи.TabIndex = 2;
            Записи.Text = "Записи";
            Записи.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.BackColor = Color.CornflowerBlue;
            button8.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button8.Location = new Point(461, 194);
            button8.Name = "button8";
            button8.Size = new Size(94, 33);
            button8.TabIndex = 3;
            button8.Text = "Удалить";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.CornflowerBlue;
            button7.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button7.Location = new Point(221, 194);
            button7.Name = "button7";
            button7.Size = new Size(128, 33);
            button7.TabIndex = 2;
            button7.Text = "Редактировать";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.CornflowerBlue;
            button6.Font = new Font("Calibri", 11.25F, FontStyle.Bold | FontStyle.Italic);
            button6.Location = new Point(6, 194);
            button6.Name = "button6";
            button6.Size = new Size(94, 33);
            button6.TabIndex = 1;
            button6.Text = "Добавить";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // dataGridView3
            // 
            dataGridView3.AutoGenerateColumns = false;
            dataGridView3.BackgroundColor = SystemColors.InactiveCaption;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn1, doctorIdDataGridViewTextBoxColumn, patientIdDataGridViewTextBoxColumn, dateDataGridViewTextBoxColumn, timeDataGridViewTextBoxColumn });
            dataGridView3.DataSource = appointmentBindingSource;
            dataGridView3.Location = new Point(6, 6);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.Size = new Size(549, 182);
            dataGridView3.TabIndex = 0;
            dataGridView3.CellContentClick += dataGridView3_CellContentClick;
            // 
            // appointmentBindingSource
            // 
            appointmentBindingSource.DataSource = typeof(Models.Appointment);
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            dataGridViewCellStyle5.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle5.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle5.SelectionForeColor = Color.Blue;
            idDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle5;
            idDataGridViewTextBoxColumn.HeaderText = "Номер врача";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // fullNameDataGridViewTextBoxColumn1
            // 
            fullNameDataGridViewTextBoxColumn1.DataPropertyName = "FullName";
            dataGridViewCellStyle6.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle6.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle6.SelectionForeColor = Color.Blue;
            fullNameDataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle6;
            fullNameDataGridViewTextBoxColumn1.HeaderText = "ФИО";
            fullNameDataGridViewTextBoxColumn1.Name = "fullNameDataGridViewTextBoxColumn1";
            // 
            // specializationDataGridViewTextBoxColumn
            // 
            specializationDataGridViewTextBoxColumn.DataPropertyName = "Specialization";
            dataGridViewCellStyle7.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle7.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle7.ForeColor = Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle7.SelectionForeColor = Color.Blue;
            specializationDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle7;
            specializationDataGridViewTextBoxColumn.HeaderText = "Специальность";
            specializationDataGridViewTextBoxColumn.Name = "specializationDataGridViewTextBoxColumn";
            // 
            // officeDataGridViewTextBoxColumn
            // 
            officeDataGridViewTextBoxColumn.DataPropertyName = "Office";
            dataGridViewCellStyle8.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle8.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle8.ForeColor = Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle8.SelectionForeColor = Color.Blue;
            officeDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle8;
            officeDataGridViewTextBoxColumn.HeaderText = "Кабинет";
            officeDataGridViewTextBoxColumn.Name = "officeDataGridViewTextBoxColumn";
            // 
            // scheduleDataGridViewTextBoxColumn
            // 
            scheduleDataGridViewTextBoxColumn.DataPropertyName = "Schedule";
            dataGridViewCellStyle9.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle9.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle9.ForeColor = Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle9.SelectionForeColor = Color.Blue;
            scheduleDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle9;
            scheduleDataGridViewTextBoxColumn.HeaderText = "Расписание";
            scheduleDataGridViewTextBoxColumn.Name = "scheduleDataGridViewTextBoxColumn";
            // 
            // idDataGridViewTextBoxColumn1
            // 
            idDataGridViewTextBoxColumn1.DataPropertyName = "Id";
            dataGridViewCellStyle10.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle10.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle10.ForeColor = Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle10.SelectionForeColor = Color.Blue;
            idDataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle10;
            idDataGridViewTextBoxColumn1.HeaderText = "Номер";
            idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            // 
            // doctorIdDataGridViewTextBoxColumn
            // 
            doctorIdDataGridViewTextBoxColumn.DataPropertyName = "DoctorId";
            dataGridViewCellStyle11.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle11.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle11.ForeColor = Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle11.SelectionForeColor = Color.Blue;
            doctorIdDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle11;
            doctorIdDataGridViewTextBoxColumn.HeaderText = "Врач";
            doctorIdDataGridViewTextBoxColumn.Name = "doctorIdDataGridViewTextBoxColumn";
            // 
            // patientIdDataGridViewTextBoxColumn
            // 
            patientIdDataGridViewTextBoxColumn.DataPropertyName = "PatientId";
            dataGridViewCellStyle12.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle12.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle12.ForeColor = Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle12.SelectionForeColor = Color.Blue;
            patientIdDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle12;
            patientIdDataGridViewTextBoxColumn.HeaderText = "Пациент";
            patientIdDataGridViewTextBoxColumn.Name = "patientIdDataGridViewTextBoxColumn";
            // 
            // dateDataGridViewTextBoxColumn
            // 
            dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            dataGridViewCellStyle13.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle13.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle13.ForeColor = Color.Black;
            dataGridViewCellStyle13.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle13.SelectionForeColor = Color.Blue;
            dateDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle13;
            dateDataGridViewTextBoxColumn.HeaderText = "Дата приема";
            dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            // 
            // timeDataGridViewTextBoxColumn
            // 
            timeDataGridViewTextBoxColumn.DataPropertyName = "Time";
            dataGridViewCellStyle14.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle14.Font = new Font("Calibri", 12F);
            dataGridViewCellStyle14.ForeColor = Color.Black;
            dataGridViewCellStyle14.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle14.SelectionForeColor = Color.Blue;
            timeDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle14;
            timeDataGridViewTextBoxColumn.HeaderText = "Время приема";
            timeDataGridViewTextBoxColumn.Name = "timeDataGridViewTextBoxColumn";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(594, 315);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            Пациенты.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)patientBindingSource).EndInit();
            Врачи.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)doctorBindingSource).EndInit();
            Записи.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ((System.ComponentModel.ISupportInitialize)appointmentBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Пациенты;
        private TabPage Врачи;
        private TabPage Записи;
        private DataGridView dataGridView1;
        private BindingSource patientBindingSource;
        private Button button3;
        private Button button2;
        private Button Добавить;
        private Button button5;
        private Button button4;
        private Button button1;
        private DataGridView dataGridView2;
        private BindingSource doctorBindingSource;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button button8;
        private Button button7;
        private Button button6;
        private DataGridView dataGridView3;
        private BindingSource appointmentBindingSource;
        private DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn birthDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn specializationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn officeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn scheduleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn doctorIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn patientIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn timeDataGridViewTextBoxColumn;
    }
}
