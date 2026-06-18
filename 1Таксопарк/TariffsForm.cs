using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1Таксопарк
{
    public partial class TariffsForm : Form
    {
        public TariffsForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(26, 35, 50);        // тёмно-синий фон
            this.ForeColor = Color.FromArgb(220, 220, 220);     // светлый текст
            this.Text = "Автомобили";
            this.BackColor = Color.FromArgb(26, 35, 50);

            // Заголовок формы
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 13f, FontStyle.Bold);



            // Поля ввода
            foreach (TextBox tb in this.Controls.OfType<TextBox>())
            {
                tb.BackColor = Color.FromArgb(36, 51, 72);
                tb.ForeColor = Color.FromArgb(226, 232, 240);
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = new Font("Segoe UI", 10f);
            }

            // Кнопка Вернуться (button3)
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 1;
            button1.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 107);
            button1.BackColor = Color.Transparent;
            button1.ForeColor = Color.FromArgb(138, 155, 176);
            button1.Font = new Font("Segoe UI", 9f);
            button1.Cursor = Cursors.Hand;
            button1.Text = "← Вернуться";

            // Кнопки навигации — стрелки (button4=следующий, button5=предыдущий)
            button2.Text = "▶";
            button3.Text = "◀";
            foreach (Button btn in new[] { button2, button3 })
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
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 1;
            button4.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 107);
            button4.BackColor = Color.FromArgb(36, 51, 72);
            button4.ForeColor = Color.FromArgb(200, 212, 224);
            button4.Font = new Font("Segoe UI", 9f);
            button4.Cursor = Cursors.Hand;
            button4.Text = "+ Добавить";

            // Кнопка Сохранить (button2)
            button5.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button5.BackColor = Color.FromArgb(245, 197, 24);
            button5.ForeColor = Color.FromArgb(26, 35, 50);
            button5.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            button5.Cursor = Cursors.Hand;
            button5.Text = "Сохранить";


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
        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void TariffsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "таксопаркDataSet.Тарифы". При необходимости она может быть перемещена или удалена.
            this.тарифыTableAdapter.Fill(this.таксопаркDataSet.Тарифы);

        }

        private void код_тарифаTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void стоимость_посадкиTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрытие текущей формы
            MainForm mainForm = new MainForm();
            mainForm.Show(); // Открытие главной формы
        }

        private void button2_Click(object sender, EventArgs e)
        {
            тарифыBindingSource.MoveNext();// показывает следующую запись
        }

        private void button3_Click(object sender, EventArgs e)
        {
            тарифыBindingSource.MovePrevious(); // показывает предыдущую запись
        }


        private void button4_Click(object sender, EventArgs e)
        {
            тарифыBindingSource.AddNew(); // Добавляет новую запись
            
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.тарифыBindingSource.EndEdit();
                this.тарифыTableAdapter.Update(this.таксопаркDataSet.Тарифы);
                MessageBox.Show("Данные успешно сохранены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message);
            }
        }

        private void название_тарифаLabel_Click(object sender, EventArgs e)
        {

        }
    }
}

