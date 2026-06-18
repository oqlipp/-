using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace _1Таксопарк
{
    public partial class CarForm : Form
    {
        public CarForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(26, 35, 50);        // тёмно-синий фон
            this.ForeColor = Color.FromArgb(220, 220, 220);     // светлый текст
            this.Text = "Автомобили";
            this.BackColor = Color.FromArgb(26, 35, 50);

            // Заголовок формы
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 13f, FontStyle.Bold);

            // Подписи полей — label2, label3 и т.д.
            

            // Поля ввода
            foreach (TextBox tb in this.Controls.OfType<TextBox>())
            {
                tb.BackColor = Color.FromArgb(36, 51, 72);
                tb.ForeColor = Color.FromArgb(226, 232, 240);
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = new Font("Segoe UI", 10f);
            }

            // Кнопка Вернуться (button3)
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 1;
            button3.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 107);
            button3.BackColor = Color.Transparent;
            button3.ForeColor = Color.FromArgb(138, 155, 176);
            button3.Font = new Font("Segoe UI", 9f);
            button3.Cursor = Cursors.Hand;
            button3.Text = "← Вернуться";

            // Кнопки навигации — стрелки (button4=следующий, button5=предыдущий)
            button4.Text = "▶";
            button5.Text = "◀";
            foreach (Button btn in new[] { button4, button5 })
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 107);
                btn.BackColor = Color.FromArgb(36, 51, 72);
                btn.ForeColor = Color.FromArgb(138, 155, 176);
                btn.Font = new Font("Segoe UI", 11f);
                btn.Cursor = Cursors.Hand;
                btn.Width = 40;
            }

            // Кнопка Добавить (button1)
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 1;
            button1.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 107);
            button1.BackColor = Color.FromArgb(36, 51, 72);
            button1.ForeColor = Color.FromArgb(200, 212, 224);
            button1.Font = new Font("Segoe UI", 9f);
            button1.Cursor = Cursors.Hand;
            button1.Text = "+ Добавить";

            // Кнопка Сохранить (button2)
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.BackColor = Color.FromArgb(245, 197, 24);
            button2.ForeColor = Color.FromArgb(26, 35, 50);
            button2.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            button2.Cursor = Cursors.Hand;
            button2.Text = "Сохранить";
        }
        private void StyleButton(Button btn, bool isPrimary = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.BorderColor = Color.FromArgb(245, 197, 24);
            btn.BackColor = isPrimary
                ? Color.FromArgb(245, 197, 24)   // жёлтый — главное действие
                : Color.FromArgb(46, 63, 85);    // синий — второстепенное
            btn.ForeColor = isPrimary
                ? Color.FromArgb(26, 35, 50)     // тёмный текст на жёлтом
                : Color.FromArgb(220, 220, 220); // светлый на синем
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 35;
        }
       
        private void CarForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "таксопаркDataSet.Автомобили". При необходимости она может быть перемещена или удалена.
            this.автомобилиTableAdapter.Fill(this.таксопаркDataSet.Автомобили);
            if (статус_автомобиляTextBox.Text == "Свободен")
            {
                статус_автомобиляTextBox.BackColor = Color.FromArgb(20, 60, 45);
                статус_автомобиляTextBox.ForeColor = Color.FromArgb(93, 202, 165);
            }
            else if (статус_автомобиляTextBox.Text == "Занят")
            {
                статус_автомобиляTextBox.BackColor = Color.FromArgb(60, 20, 20);
                статус_автомобиляTextBox.ForeColor = Color.FromArgb(240, 100, 100);
            }
            else
            {
                // Если введено что-то другое — можно сделать нейтральный цвет
                статус_автомобиляTextBox.BackColor = SystemColors.Window;
                статус_автомобиляTextBox.ForeColor = SystemColors.ControlText;
            }
        }

        private void код_тарифаLabel_Click(object sender, EventArgs e)
        {

        }

        private void год_выпускаLabel_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            автомобилиBindingSource.MovePrevious(); // показывает предыдущую запись
        }

        private void button4_Click(object sender, EventArgs e)
        {
            автомобилиBindingSource.MoveNext();// показывает следующую запись
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрытие текущей формы
            MainForm mainForm = new MainForm();
            mainForm.Show(); // Открытие главной формы
        }



        private void button1_Click(object sender, EventArgs e)
        {
            автомобилиBindingSource.AddNew(); // Добавляет новую запись
           
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.автомобилиBindingSource.EndEdit();
                this.автомобилиTableAdapter.Update(this.таксопаркDataSet.Автомобили);
                MessageBox.Show("Данные успешно сохранены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message);
            }
        }

        private void код_автомобиляLabel_Click(object sender, EventArgs e)
        {

        }

        private void статус_автомобиляTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void модельLabel_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void код_автомобиляTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
      
   



