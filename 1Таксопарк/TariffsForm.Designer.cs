namespace _1Таксопарк
{
    partial class TariffsForm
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
            System.Windows.Forms.Label код_тарифаLabel;
            System.Windows.Forms.Label название_тарифаLabel;
            System.Windows.Forms.Label цена_за_кмLabel;
            System.Windows.Forms.Label стоимость_посадкиLabel;
            this.таксопаркDataSet = new _1Таксопарк.ТаксопаркDataSet();
            this.тарифыTableAdapter = new _1Таксопарк.ТаксопаркDataSetTableAdapters.ТарифыTableAdapter();
            this.код_тарифаTextBox = new System.Windows.Forms.TextBox();
            this.тарифыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.название_тарифаTextBox = new System.Windows.Forms.TextBox();
            this.цена_за_кмTextBox = new System.Windows.Forms.TextBox();
            this.стоимость_посадкиTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tableAdapterManager = new _1Таксопарк.ТаксопаркDataSetTableAdapters.TableAdapterManager();
            this.button5 = new System.Windows.Forms.Button();
            код_тарифаLabel = new System.Windows.Forms.Label();
            название_тарифаLabel = new System.Windows.Forms.Label();
            цена_за_кмLabel = new System.Windows.Forms.Label();
            стоимость_посадкиLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.таксопаркDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.тарифыBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // код_тарифаLabel
            // 
            код_тарифаLabel.AutoSize = true;
            код_тарифаLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            код_тарифаLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            код_тарифаLabel.Location = new System.Drawing.Point(43, 74);
            код_тарифаLabel.Name = "код_тарифаLabel";
            код_тарифаLabel.Size = new System.Drawing.Size(73, 15);
            код_тарифаLabel.TabIndex = 0;
            код_тарифаLabel.Text = "Код тарифа:";
            // 
            // название_тарифаLabel
            // 
            название_тарифаLabel.AutoSize = true;
            название_тарифаLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            название_тарифаLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            название_тарифаLabel.Location = new System.Drawing.Point(273, 74);
            название_тарифаLabel.Name = "название_тарифаLabel";
            название_тарифаLabel.Size = new System.Drawing.Size(105, 15);
            название_тарифаLabel.TabIndex = 2;
            название_тарифаLabel.Text = "Название тарифа:";
            название_тарифаLabel.Click += new System.EventHandler(this.название_тарифаLabel_Click);
            // 
            // цена_за_кмLabel
            // 
            цена_за_кмLabel.AutoSize = true;
            цена_за_кмLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            цена_за_кмLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            цена_за_кмLabel.Location = new System.Drawing.Point(43, 149);
            цена_за_кмLabel.Name = "цена_за_кмLabel";
            цена_за_кмLabel.Size = new System.Drawing.Size(70, 15);
            цена_за_кмLabel.TabIndex = 4;
            цена_за_кмLabel.Text = "Цена за км:";
            // 
            // стоимость_посадкиLabel
            // 
            стоимость_посадкиLabel.AutoSize = true;
            стоимость_посадкиLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            стоимость_посадкиLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(127)))), ((int)(((byte)(147)))));
            стоимость_посадкиLabel.Location = new System.Drawing.Point(273, 149);
            стоимость_посадкиLabel.Name = "стоимость_посадкиLabel";
            стоимость_посадкиLabel.Size = new System.Drawing.Size(118, 15);
            стоимость_посадкиLabel.TabIndex = 6;
            стоимость_посадкиLabel.Text = "Стоимость посадки:";
            // 
            // таксопаркDataSet
            // 
            this.таксопаркDataSet.DataSetName = "ТаксопаркDataSet";
            this.таксопаркDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // тарифыTableAdapter
            // 
            this.тарифыTableAdapter.ClearBeforeFill = true;
            // 
            // код_тарифаTextBox
            // 
            this.код_тарифаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.тарифыBindingSource, "Код_тарифа", true));
            this.код_тарифаTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.код_тарифаTextBox.Location = new System.Drawing.Point(46, 92);
            this.код_тарифаTextBox.Name = "код_тарифаTextBox";
            this.код_тарифаTextBox.Size = new System.Drawing.Size(200, 26);
            this.код_тарифаTextBox.TabIndex = 1;
            this.код_тарифаTextBox.TextChanged += new System.EventHandler(this.код_тарифаTextBox_TextChanged);
            // 
            // тарифыBindingSource
            // 
            this.тарифыBindingSource.DataMember = "Тарифы";
            this.тарифыBindingSource.DataSource = this.таксопаркDataSet;
            // 
            // название_тарифаTextBox
            // 
            this.название_тарифаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.тарифыBindingSource, "Название_тарифа", true));
            this.название_тарифаTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.название_тарифаTextBox.Location = new System.Drawing.Point(276, 92);
            this.название_тарифаTextBox.Name = "название_тарифаTextBox";
            this.название_тарифаTextBox.Size = new System.Drawing.Size(200, 26);
            this.название_тарифаTextBox.TabIndex = 3;
            // 
            // цена_за_кмTextBox
            // 
            this.цена_за_кмTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.тарифыBindingSource, "Цена_за_км", true));
            this.цена_за_кмTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.цена_за_кмTextBox.Location = new System.Drawing.Point(46, 167);
            this.цена_за_кмTextBox.Name = "цена_за_кмTextBox";
            this.цена_за_кмTextBox.Size = new System.Drawing.Size(200, 26);
            this.цена_за_кмTextBox.TabIndex = 5;
            // 
            // стоимость_посадкиTextBox
            // 
            this.стоимость_посадкиTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.тарифыBindingSource, "Стоимость_посадки", true));
            this.стоимость_посадкиTextBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.стоимость_посадкиTextBox.Location = new System.Drawing.Point(276, 167);
            this.стоимость_посадкиTextBox.Name = "стоимость_посадкиTextBox";
            this.стоимость_посадкиTextBox.Size = new System.Drawing.Size(200, 26);
            this.стоимость_посадкиTextBox.TabIndex = 7;
            this.стоимость_посадкиTextBox.TextChanged += new System.EventHandler(this.стоимость_посадкиTextBox_TextChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(548, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 50);
            this.button1.TabIndex = 8;
            this.button1.Text = "Вернуться";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(281, 238);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(110, 50);
            this.button2.TabIndex = 9;
            this.button2.Text = "Следующий тариф";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(136, 238);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(110, 50);
            this.button3.TabIndex = 10;
            this.button3.Text = "Предыдущий тариф";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(548, 79);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(110, 50);
            this.button4.TabIndex = 11;
            this.button4.Text = "Добавить тариф";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(40, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 31);
            this.label1.TabIndex = 13;
            this.label1.Text = "Тарифы";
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
            this.button5.Location = new System.Drawing.Point(548, 143);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(110, 50);
            this.button5.TabIndex = 14;
            this.button5.Text = "Сохранить";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // TariffsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(690, 313);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(стоимость_посадкиLabel);
            this.Controls.Add(this.стоимость_посадкиTextBox);
            this.Controls.Add(цена_за_кмLabel);
            this.Controls.Add(this.цена_за_кмTextBox);
            this.Controls.Add(название_тарифаLabel);
            this.Controls.Add(this.название_тарифаTextBox);
            this.Controls.Add(код_тарифаLabel);
            this.Controls.Add(this.код_тарифаTextBox);
            this.Name = "TariffsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TariffsForm";
            this.Load += new System.EventHandler(this.TariffsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.таксопаркDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.тарифыBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ТаксопаркDataSet таксопаркDataSet;
        private System.Windows.Forms.BindingSource тарифыBindingSource;
        private ТаксопаркDataSetTableAdapters.ТарифыTableAdapter тарифыTableAdapter;
        private ТаксопаркDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox код_тарифаTextBox;
        private System.Windows.Forms.TextBox название_тарифаTextBox;
        private System.Windows.Forms.TextBox цена_за_кмTextBox;
        private System.Windows.Forms.TextBox стоимость_посадкиTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button5;
    }
}