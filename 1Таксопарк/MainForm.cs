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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Text = "Таксопарк";
            this.BackColor = Color.FromArgb(26, 35, 50);

            // Иконки и текст кнопок
            button1.Text = "📋   Тарифы";
            button2.Text = "🚗   Автомобили";
            button3.Text = "👤   Водители";
            button4.Text = "👥   Клиенты";
            button5.Text = "📝   Заказы";

            // Стилизация всех кнопок
            foreach (Button btn in new[] { button1, button2, button3, button4, button5 })
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 107);
                btn.BackColor = Color.FromArgb(36, 51, 72);
                btn.ForeColor = Color.FromArgb(200, 212, 224);
                btn.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
                btn.Cursor = Cursors.Hand;
                btn.TextAlign = ContentAlignment.MiddleLeft;  // текст + иконка слева
                btn.Padding = new Padding(12, 0, 0, 0);       // отступ слева
                btn.Height = 42;
            }
            foreach (Button btn in new[] { button1, button2, button3, button4, button5 })
            {
                btn.MouseEnter += (s, e) => {
                    ((Button)s).BackColor = Color.FromArgb(245, 197, 24);
                    ((Button)s).ForeColor = Color.FromArgb(26, 35, 50);
                };
                btn.MouseLeave += (s, e) => {
                    ((Button)s).BackColor = Color.FromArgb(36, 51, 72);
                    ((Button)s).ForeColor = Color.FromArgb(200, 212, 224);
                };
            }
            // Заголовок формы
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            label1.Text = "Таксопарк";
        }
       
        private void label1_Click(object sender, EventArgs e)
        {
            
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TariffsForm tariffsForm = new TariffsForm();
            tariffsForm.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            CarForm carForm = new CarForm();
            carForm.Show();
            this.Hide();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DriversForm driversForm = new DriversForm();
            driversForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClientsForm clientsForm = new ClientsForm();
            clientsForm.Show();
            this.Hide();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
            this.Hide();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
