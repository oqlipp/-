namespace _1Таксопарк
{
    partial class OrdersForm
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
            System.Windows.Forms.Label код_заказаLabel;
            System.Windows.Forms.Label код_клиентаLabel;
            System.Windows.Forms.Label код_водителяLabel;
            System.Windows.Forms.Label адрес_подачиLabel;
            System.Windows.Forms.Label адрес_назначенияLabel;
            System.Windows.Forms.Label дата_заказаLabel;
            System.Windows.Forms.Label итоговая_стоимостьLabel;
            this.таксопаркDataSet = new _1Таксопарк.ТаксопаркDataSet();
            this.заказыTableAdapter = new _1Таксопарк.ТаксопаркDataSetTableAdapters.ЗаказыTableAdapter();
            this.код_заказаTextBox = new System.Windows.Forms.TextBox();
            this.заказыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.код_клиентаTextBox = new System.Windows.Forms.TextBox();
            this.код_водителяTextBox = new System.Windows.Forms.TextBox();
            this.адрес_подачиTextBox = new System.Windows.Forms.TextBox();
            this.адрес_назначенияTextBox = new System.Windows.Forms.TextBox();
            this.дата_заказаDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.итоговая_стоимостьTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.tableAdapterManager = new _1Таксопарк.ТаксопаркDataSetTableAdapters.TableAdapterManager();
            this.button5 = new System.Windows.Forms.Button();
            код_заказаLabel = new System.Windows.Forms.Label();
            код_клиентаLabel = new System.Windows.Forms.Label();
            код_водителяLabel = new System.Windows.Forms.Label();
            адрес_подачиLabel = new System.Windows.Forms.Label();
            адрес_назначенияLabel = new System.Windows.Forms.Label();
            дата_заказаLabel = new System.Windows.Forms.Label();
            итоговая_стоимостьLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.таксопаркDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // код_заказаLabel
            // 
            код_заказаLabel.AutoSize = true;
            код_заказаLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            код_заказаLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            код_заказаLabel.Location = new System.Drawing.Point(60, 76);
            код_заказаLabel.Name = "код_заказаLabel";
            код_заказаLabel.Size = new System.Drawing.Size(67, 15);
            код_заказаLabel.TabIndex = 0;
            код_заказаLabel.Text = "Код заказа:";
            // 
            // код_клиентаLabel
            // 
            код_клиентаLabel.AutoSize = true;
            код_клиентаLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            код_клиентаLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            код_клиентаLabel.Location = new System.Drawing.Point(299, 76);
            код_клиентаLabel.Name = "код_клиентаLabel";
            код_клиентаLabel.Size = new System.Drawing.Size(77, 15);
            код_клиентаLabel.TabIndex = 2;
            код_клиентаLabel.Text = "Код клиента:";
            // 
            // код_водителяLabel
            // 
            код_водителяLabel.AutoSize = true;
            код_водителяLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            код_водителяLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            код_водителяLabel.Location = new System.Drawing.Point(60, 140);
            код_водителяLabel.Name = "код_водителяLabel";
            код_водителяLabel.Size = new System.Drawing.Size(83, 15);
            код_водителяLabel.TabIndex = 4;
            код_водителяLabel.Text = "Код водителя:";
            // 
            // адрес_подачиLabel
            // 
            адрес_подачиLabel.AutoSize = true;
            адрес_подачиLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            адрес_подачиLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            адрес_подачиLabel.Location = new System.Drawing.Point(299, 138);
            адрес_подачиLabel.Name = "адрес_подачиLabel";
            адрес_подачиLabel.Size = new System.Drawing.Size(86, 15);
            адрес_подачиLabel.TabIndex = 6;
            адрес_подачиLabel.Text = "Адрес подачи:";
            // 
            // адрес_назначенияLabel
            // 
            адрес_назначенияLabel.AutoSize = true;
            адрес_назначенияLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            адрес_назначенияLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            адрес_назначенияLabel.Location = new System.Drawing.Point(60, 196);
            адрес_назначенияLabel.Name = "адрес_назначенияLabel";
            адрес_назначенияLabel.Size = new System.Drawing.Size(110, 15);
            адрес_назначенияLabel.TabIndex = 8;
            адрес_назначенияLabel.Text = "Адрес назначения:";
            // 
            // дата_заказаLabel
            // 
            дата_заказаLabel.AutoSize = true;
            дата_заказаLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            дата_заказаLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            дата_заказаLabel.Location = new System.Drawing.Point(299, 196);
            дата_заказаLabel.Name = "дата_заказаLabel";
            дата_заказаLabel.Size = new System.Drawing.Size(72, 15);
            дата_заказаLabel.TabIndex = 10;
            дата_заказаLabel.Text = "Дата заказа:";
            // 
            // итоговая_стоимостьLabel
            // 
            итоговая_стоимостьLabel.AutoSize = true;
            итоговая_стоимостьLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            итоговая_стоимостьLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            итоговая_стоимостьLabel.Location = new System.Drawing.Point(202, 254);
            итоговая_стоимостьLabel.Name = "итоговая_стоимостьLabel";
            итоговая_стоимостьLabel.Size = new System.Drawing.Size(122, 15);
            итоговая_стоимостьLabel.TabIndex = 12;
            итоговая_стоимостьLabel.Text = "Итоговая стоимость:";
            // 
            // таксопаркDataSet
            // 
            this.таксопаркDataSet.DataSetName = "ТаксопаркDataSet";
            this.таксопаркDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // заказыTableAdapter
            // 
            this.заказыTableAdapter.ClearBeforeFill = true;
            // 
            // код_заказаTextBox
            // 
            this.код_заказаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Код_заказа", true));
            this.код_заказаTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.код_заказаTextBox.Location = new System.Drawing.Point(60, 94);
            this.код_заказаTextBox.Name = "код_заказаTextBox";
            this.код_заказаTextBox.Size = new System.Drawing.Size(200, 26);
            this.код_заказаTextBox.TabIndex = 1;
            // 
            // заказыBindingSource
            // 
            this.заказыBindingSource.DataMember = "Заказы";
            this.заказыBindingSource.DataSource = this.таксопаркDataSet;
            // 
            // код_клиентаTextBox
            // 
            this.код_клиентаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Код_клиента", true));
            this.код_клиентаTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.код_клиентаTextBox.Location = new System.Drawing.Point(296, 92);
            this.код_клиентаTextBox.Name = "код_клиентаTextBox";
            this.код_клиентаTextBox.Size = new System.Drawing.Size(200, 26);
            this.код_клиентаTextBox.TabIndex = 3;
            // 
            // код_водителяTextBox
            // 
            this.код_водителяTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Код_водителя", true));
            this.код_водителяTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.код_водителяTextBox.Location = new System.Drawing.Point(60, 158);
            this.код_водителяTextBox.Name = "код_водителяTextBox";
            this.код_водителяTextBox.Size = new System.Drawing.Size(200, 26);
            this.код_водителяTextBox.TabIndex = 5;
            // 
            // адрес_подачиTextBox
            // 
            this.адрес_подачиTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Адрес_подачи", true));
            this.адрес_подачиTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.адрес_подачиTextBox.Location = new System.Drawing.Point(296, 158);
            this.адрес_подачиTextBox.Name = "адрес_подачиTextBox";
            this.адрес_подачиTextBox.Size = new System.Drawing.Size(200, 26);
            this.адрес_подачиTextBox.TabIndex = 7;
            // 
            // адрес_назначенияTextBox
            // 
            this.адрес_назначенияTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Адрес_назначения", true));
            this.адрес_назначенияTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.адрес_назначенияTextBox.Location = new System.Drawing.Point(60, 214);
            this.адрес_назначенияTextBox.Name = "адрес_назначенияTextBox";
            this.адрес_назначенияTextBox.Size = new System.Drawing.Size(200, 26);
            this.адрес_назначенияTextBox.TabIndex = 9;
            // 
            // дата_заказаDateTimePicker
            // 
            this.дата_заказаDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.заказыBindingSource, "Дата_заказа", true));
            this.дата_заказаDateTimePicker.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.дата_заказаDateTimePicker.Location = new System.Drawing.Point(296, 214);
            this.дата_заказаDateTimePicker.Name = "дата_заказаDateTimePicker";
            this.дата_заказаDateTimePicker.Size = new System.Drawing.Size(200, 26);
            this.дата_заказаDateTimePicker.TabIndex = 11;
            // 
            // итоговая_стоимостьTextBox
            // 
            this.итоговая_стоимостьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Итоговая_стоимость", true));
            this.итоговая_стоимостьTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.итоговая_стоимостьTextBox.Location = new System.Drawing.Point(171, 282);
            this.итоговая_стоимостьTextBox.Name = "итоговая_стоимостьTextBox";
            this.итоговая_стоимостьTextBox.Size = new System.Drawing.Size(200, 26);
            this.итоговая_стоимостьTextBox.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(54, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 31);
            this.label1.TabIndex = 14;
            this.label1.Text = "Заказы";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(571, 20);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 50);
            this.button1.TabIndex = 15;
            this.button1.Text = "Вернуться";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(262, 328);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(135, 50);
            this.button2.TabIndex = 16;
            this.button2.Text = "Следующий заказ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(108, 328);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(135, 50);
            this.button3.TabIndex = 17;
            this.button3.Text = "Предыдущий заказ";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(580, 123);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(120, 53);
            this.button4.TabIndex = 18;
            this.button4.Text = "Добавить заказ";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.UpdateOrder = _1Таксопарк.ТаксопаркDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.АвтомобилиTableAdapter = null;
            this.tableAdapterManager.ВодителиTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ТарифыTableAdapter = null;
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button5.Location = new System.Drawing.Point(580, 197);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(120, 53);
            this.button5.TabIndex = 19;
            this.button5.Text = "Сохранить";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // OrdersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(702, 389);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(итоговая_стоимостьLabel);
            this.Controls.Add(this.итоговая_стоимостьTextBox);
            this.Controls.Add(дата_заказаLabel);
            this.Controls.Add(this.дата_заказаDateTimePicker);
            this.Controls.Add(адрес_назначенияLabel);
            this.Controls.Add(this.адрес_назначенияTextBox);
            this.Controls.Add(адрес_подачиLabel);
            this.Controls.Add(this.адрес_подачиTextBox);
            this.Controls.Add(код_водителяLabel);
            this.Controls.Add(this.код_водителяTextBox);
            this.Controls.Add(код_клиентаLabel);
            this.Controls.Add(this.код_клиентаTextBox);
            this.Controls.Add(код_заказаLabel);
            this.Controls.Add(this.код_заказаTextBox);
            this.Name = "OrdersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OrdersForm";
            this.Load += new System.EventHandler(this.OrdersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.таксопаркDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ТаксопаркDataSet таксопаркDataSet;
        private System.Windows.Forms.BindingSource заказыBindingSource;
        private ТаксопаркDataSetTableAdapters.ЗаказыTableAdapter заказыTableAdapter;
        private ТаксопаркDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox код_заказаTextBox;
        private System.Windows.Forms.TextBox код_клиентаTextBox;
        private System.Windows.Forms.TextBox код_водителяTextBox;
        private System.Windows.Forms.TextBox адрес_подачиTextBox;
        private System.Windows.Forms.TextBox адрес_назначенияTextBox;
        private System.Windows.Forms.DateTimePicker дата_заказаDateTimePicker;
        private System.Windows.Forms.TextBox итоговая_стоимостьTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
    }
}