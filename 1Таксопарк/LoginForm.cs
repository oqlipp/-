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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Таксопарк — Вход";
            this.BackColor = Color.FromArgb(26, 35, 50);

            // Заголовок
            label1.Text = "🚕  Таксопарк";
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 14f, FontStyle.Bold);

            // Подписи полей
            label2.ForeColor = Color.FromArgb(138, 155, 176);
            label2.Font = new Font("Segoe UI", 9f);
            label3.ForeColor = Color.FromArgb(138, 155, 176);
            label3.Font = new Font("Segoe UI", 9f);

            // Поля ввода
            foreach (TextBox tb in new[] { textBox1, textBox2 })
            {
                tb.BackColor = Color.FromArgb(36, 51, 72);
                tb.ForeColor = Color.FromArgb(226, 232, 240);
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = new Font("Segoe UI", 10f);
            }

            // Кнопка Войти
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.BackColor = Color.FromArgb(245, 197, 24);
            button1.ForeColor = Color.FromArgb(26, 35, 50);
            button1.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            button1.Cursor = Cursors.Hand;
            button1.Text = "Войти";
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяем логин и пароль
            if (textBox1.Text == "admin" && textBox2.Text == "12345")
            {
                MessageBox.Show("Успешная авторизация!");
                // Открываем основную форму приложения
                MainForm mainForm = new MainForm(); // Создаём экземпляр главной формы
                mainForm.Show(); // Показываем главную форму
                this.Hide(); // Скрываем форму входа
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear(); // Очищаем поле логина
                textBox2.Clear(); // Очищаем поле пароля
                textBox2.Focus(); // Устанавливаем фокус на поле пароля
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
