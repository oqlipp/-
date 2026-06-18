namespace _1Таксопарк
{
    partial class DriversForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label код_водителяLabel;
            System.Windows.Forms.Label код_автомобиляLabel;
            System.Windows.Forms.Label фИОLabel;
            System.Windows.Forms.Label номер_удостоверенияLabel;
            System.Windows.Forms.Label телефонLabel;
            System.Windows.Forms.Label дата_приемаLabel;
            this.таксопаркDataSet = new _1Таксопарк.ТаксопаркDataSet();
            this.водителиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.водителиTableAdapter = new _1Таксопарк.ТаксопаркDataSetTableAdapters.ВодителиTableAdapter();
            this.tableAdapterManager = new _1Таксопарк.ТаксопаркDataSetTableAdapters.TableAdapterManager();
            this.код_водителяTextBox = new System.Windows.Forms.TextBox();
            this.код_автомобиляTextBox = new System.Windows.Forms.TextBox();
            this.фИОTextBox = new System.Windows.Forms.TextBox();
            this.номер_удостоверенияTextBox = new System.Windows.Forms.TextBox();
            this.телефонTextBox = new System.Windows.Forms.TextBox();
            this.дата_приемаDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            код_водителяLabel = new System.Windows.Forms.Label();
            код_автомобиляLabel = new System.Windows.Forms.Label();
            фИОLabel = new System.Windows.Forms.Label();
            номер_удостоверенияLabel = new System.Windows.Forms.Label();
            телефонLabel = new System.Windows.Forms.Label();
            дата_приемаLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.таксопаркDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.водителиBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // код_водителяLabel
            // 
            код_водителяLabel.AutoSize = true;
            код_водителяLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            код_водителяLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            код_водителяLabel.Location = new System.Drawing.Point(70, 72);
            код_водителяLabel.Name = "код_водителяLabel";
            код_водителяLabel.Size = new System.Drawing.Size(83, 15);
            код_водителяLabel.TabIndex = 0;
            код_водителяLabel.Text = "Код водителя:";
            // 
            // код_автомобиляLabel
            // 
            код_автомобиляLabel.AutoSize = true;
            код_автомобиляLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            код_автомобиляLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            код_автомобиляLabel.Location = new System.Drawing.Point(296, 72);
            код_автомобиляLabel.Name = "код_автомобиляLabel";
            код_автомобиляLabel.Size = new System.Drawing.Size(100, 15);
            код_автомобиляLabel.TabIndex = 2;
            код_автомобиляLabel.Text = "Код автомобиля:";
            // 
            // фИОLabel
            // 
            фИОLabel.AutoSize = true;
            фИОLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            фИОLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            фИОLabel.Location = new System.Drawing.Point(70, 133);
            фИОLabel.Name = "фИОLabel";
            фИОLabel.Size = new System.Drawing.Size(37, 15);
            фИОLabel.TabIndex = 4;
            фИОLabel.Text = "ФИО:";
            // 
            // номер_удостоверенияLabel
            // 
            номер_удостоверенияLabel.AutoSize = true;
            номер_удостоверенияLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            номер_удостоверенияLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            номер_удостоверенияLabel.Location = new System.Drawing.Point(296, 133);
            номер_удостоверенияLabel.Name = "номер_удостоверенияLabel";
            номер_удостоверенияLabel.Size = new System.Drawing.Size(133, 15);
            номер_удостоверенияLabel.TabIndex = 6;
            номер_удостоверенияLabel.Text = "Номер удостоверения:";
            // 
            // телефонLabel
            // 
            телефонLabel.AutoSize = true;
            телефонLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            телефонLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            телефонLabel.Location = new System.Drawing.Point(70, 208);
            телефонLabel.Name = "телефонLabel";
            телефонLabel.Size = new System.Drawing.Size(59, 15);
            телефонLabel.TabIndex = 8;
            телефонLabel.Text = "Телефон:";
            // 
            // дата_приемаLabel
            // 
            дата_приемаLabel.AutoSize = true;
            дата_приемаLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            дата_приемаLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            дата_приемаLabel.Location = new System.Drawing.Point(296, 208);
            дата_приемаLabel.Name = "дата_приемаLabel";
            дата_приемаLabel.Size = new System.Drawing.Size(80, 15);
            дата_приемаLabel.TabIndex = 10;
            дата_приемаLabel.Text = "Дата приема:";
            // 
            // таксопаркDataSet
            // 
            this.таксопаркDataSet.DataSetName = "ТаксопаркDataSet";
            this.таксопаркDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // водителиBindingSource
            // 
            this.водителиBindingSource.DataMember = "Водители";
            this.водителиBindingSource.DataSource = this.таксопаркDataSet;
            // 
            // водителиTableAdapter
            // 
            this.водителиTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = _1Таксопарк.ТаксопаркDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.АвтомобилиTableAdapter = null;
            this.tableAdapterManager.ВодителиTableAdapter = this.водителиTableAdapter;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ТарифыTableAdapter = null;
            // 
            // код_водителяTextBox
            // 
            this.код_водителяTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.водителиBindingSource, "Код_водителя", true));
            this.код_водителяTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.код_водителяTextBox.Location = new System.Drawing.Point(73, 90);
            this.код_водителяTextBox.Name = "код_водителяTextBox";
            this.код_водителяTextBox.Size = new System.Drawing.Size(200, 26);
            this.код_водителяTextBox.TabIndex = 1;
            // 
            // код_автомобиляTextBox
            // 
            this.код_автомобиляTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.водителиBindingSource, "Код_автомобиля", true));
            this.код_автомобиляTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.код_автомобиляTextBox.Location = new System.Drawing.Point(299, 90);
            this.код_автомобиляTextBox.Name = "код_автомобиляTextBox";
            this.код_автомобиляTextBox.Size = new System.Drawing.Size(200, 26);
            this.код_автомобиляTextBox.TabIndex = 3;
            // 
            // фИОTextBox
            // 
            this.фИОTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.водителиBindingSource, "ФИО", true));
            this.фИОTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.фИОTextBox.Location = new System.Drawing.Point(73, 157);
            this.фИОTextBox.Name = "фИОTextBox";
            this.фИОTextBox.Size = new System.Drawing.Size(200, 26);
            this.фИОTextBox.TabIndex = 5;
            // 
            // номер_удостоверенияTextBox
            // 
            this.номер_удостоверенияTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.водителиBindingSource, "Номер_удостоверения", true));
            this.номер_удостоверенияTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.номер_удостоверенияTextBox.Location = new System.Drawing.Point(299, 157);
            this.номер_удостоверенияTextBox.Name = "номер_удостоверенияTextBox";
            this.номер_удостоверенияTextBox.Size = new System.Drawing.Size(200, 26);
            this.номер_удостоверенияTextBox.TabIndex = 7;
            // 
            // телефонTextBox
            // 
            this.телефонTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.водителиBindingSource, "Телефон", true));
            this.телефонTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.телефонTextBox.Location = new System.Drawing.Point(73, 226);
            this.телефонTextBox.Name = "телефонTextBox";
            this.телефонTextBox.Size = new System.Drawing.Size(200, 26);
            this.телефонTextBox.TabIndex = 9;
            this.телефонTextBox.TextChanged += new System.EventHandler(this.телефонTextBox_TextChanged);
            // 
            // дата_приемаDateTimePicker
            // 
            this.дата_приемаDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.водителиBindingSource, "Дата_приема", true));
            this.дата_приемаDateTimePicker.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.дата_приемаDateTimePicker.Location = new System.Drawing.Point(299, 226);
            this.дата_приемаDateTimePicker.Name = "дата_приемаDateTimePicker";
            this.дата_приемаDateTimePicker.Size = new System.Drawing.Size(200, 26);
            this.дата_приемаDateTimePicker.TabIndex = 11;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(575, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 50);
            this.button1.TabIndex = 12;
            this.button1.Text = "Вернуться";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(127, 284);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(110, 50);
            this.button2.TabIndex = 13;
            this.button2.Text = "Предыдущий водитель";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(263, 284);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(110, 50);
            this.button3.TabIndex = 14;
            this.button3.Text = "Следующий водитель";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(575, 112);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(110, 50);
            this.button4.TabIndex = 15;
            this.button4.Text = "Добавить водителя";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(31, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 31);
            this.label1.TabIndex = 17;
            this.label1.Text = "Водители";
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button5.Location = new System.Drawing.Point(575, 187);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(110, 50);
            this.button5.TabIndex = 18;
            this.button5.Text = "Сохранить";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // DriversForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(702, 357);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(дата_приемаLabel);
            this.Controls.Add(this.дата_приемаDateTimePicker);
            this.Controls.Add(телефонLabel);
            this.Controls.Add(this.телефонTextBox);
            this.Controls.Add(номер_удостоверенияLabel);
            this.Controls.Add(this.номер_удостоверенияTextBox);
            this.Controls.Add(фИОLabel);
            this.Controls.Add(this.фИОTextBox);
            this.Controls.Add(код_автомобиляLabel);
            this.Controls.Add(this.код_автомобиляTextBox);
            this.Controls.Add(код_водителяLabel);
            this.Controls.Add(this.код_водителяTextBox);
            this.Name = "DriversForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DriversForm";
            this.Load += new System.EventHandler(this.DriversForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.таксопаркDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.водителиBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ТаксопаркDataSet таксопаркDataSet;
        private System.Windows.Forms.BindingSource водителиBindingSource;
        private ТаксопаркDataSetTableAdapters.ВодителиTableAdapter водителиTableAdapter;
        private ТаксопаркDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox код_водителяTextBox;
        private System.Windows.Forms.TextBox код_автомобиляTextBox;
        private System.Windows.Forms.TextBox фИОTextBox;
        private System.Windows.Forms.TextBox номер_удостоверенияTextBox;
        private System.Windows.Forms.TextBox телефонTextBox;
        private System.Windows.Forms.DateTimePicker дата_приемаDateTimePicker;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button5;
    }
}