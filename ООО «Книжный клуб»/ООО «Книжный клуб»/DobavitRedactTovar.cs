using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace ООО__Книжный_клуб_
{
    public partial class DobavitRedactTovar : Form
    {
        DB db = new DB();
        public DobavitRedactTovar()
        {
            InitializeComponent();
        }

        private void buttonDobavitTovar_Click(object sender, EventArgs e)
        {
            if (textBoxNazvaniyeTovara.Text == "" || textBoxOpisaniye.Text == "" || textBoxCena.Text == "" || comboBoxScidka.Text == "")
            {
                MessageBox.Show("Вы ввели не все поля");
            }
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog(); // создаем диалоговое окно
                openFileDialog.ShowDialog(); // показываем
                byte[] image_bytes = File.ReadAllBytes(openFileDialog.FileName); // получаем байты выбранного файла
                SqlCommand command = new SqlCommand("Insert into Товары (Название_товара,Описание,Цена,Фото,Скидка) values (@Название_товара,@Описание,@Цена,@Фото,@Скидка)", db.GetConnection());

                command.Parameters.Add("@Название_товара", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNazvaniyeTovara.Text);
                command.Parameters.Add("@Описание", SqlDbType.NVarChar).Value = Convert.ToString(textBoxOpisaniye.Text);
                command.Parameters.Add("@Цена", SqlDbType.Int).Value = Convert.ToInt32(textBoxCena.Text);
                command.Parameters.Add("@Скидка", SqlDbType.Int).Value = Convert.ToInt32(comboBoxScidka.Text);
                command.Parameters.Add("@Фото", SqlDbType.Image, 1000000).Value = image_bytes;

                db.openConnection();
                SqlDataReader sqlDataReader = command.ExecuteReader();
                MessageBox.Show("Данные сохранены!");
                db.closeConnection();
               
            }
            catch
            {
                MessageBox.Show("Произошла ошибка, попробуйте ещё раз");
            }
        }

        private void buttonRedactirovatTovar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // создаем диалоговое окно
            openFileDialog.ShowDialog(); // показываем
            byte[] image_bytes = File.ReadAllBytes(openFileDialog.FileName); // получаем байты выбранного файла
            SqlCommand command = new SqlCommand("Update Товары set  Название_товара=@Название_товара,Описание=@Описание,Цена=@Цена,Фото=@Фото,Скидка=@Скидка where Код_товаров=@Код_товаров", db.GetConnection());
            command.Parameters.Add("@Код_товаров", SqlDbType.Int).Value = Convert.ToInt32(textBoxKodTovara.Text);
            command.Parameters.Add("@Название_товара", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNazvaniyeTovara.Text);
            command.Parameters.Add("@Описание", SqlDbType.NVarChar).Value = Convert.ToString(textBoxOpisaniye.Text);
            command.Parameters.Add("@Цена", SqlDbType.Int).Value = Convert.ToInt32(textBoxCena.Text);
            command.Parameters.Add("@Скидка", SqlDbType.Int).Value = Convert.ToInt32(comboBoxScidka.Text);
            command.Parameters.Add("@Фото", SqlDbType.Image, 1000000).Value = image_bytes;
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Данные сохранены!");
            db.closeConnection();
        }

       
        private void textBoxCena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsNumber(e.KeyChar) ||
            (!string.IsNullOrEmpty(textBoxCena.Text) && e.KeyChar == ','))
            {
                return;
            }

            e.Handled = true;
        }

        private void DobavitRedactTovar_Load(object sender, EventArgs e)
        {

        }

        
    }
}
