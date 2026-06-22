using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ООО__Книжный_клуб_
{
    public partial class Glavnaiya : Form
    {
        DB db = new DB();
        SqlDataAdapter adapter1 = new SqlDataAdapter();
        DataTable table1 = new DataTable();

        SqlDataAdapter adapter2 = new SqlDataAdapter();
        DataTable table2 = new DataTable();

        SqlDataAdapter adapter3 = new SqlDataAdapter();
        DataTable table3 = new DataTable();

        SqlDataAdapter adapter4 = new SqlDataAdapter();
        DataTable table4 = new DataTable();

        SqlDataAdapter adapter5 = new SqlDataAdapter();
        DataTable table5 = new DataTable();
        public Glavnaiya()
        {
            InitializeComponent();
        }

        private void Glavnaiya_Load(object sender, EventArgs e)
        {
            otobrTovari();

        }
        public void otobrTovari()
        {
            table1.Clear();
            SqlCommand command = new SqlCommand("select * from Товары", db.GetConnection());
            adapter1.SelectCommand = command;
            adapter1.Fill(table1);
            db.openConnection();
            this.dataGridViewSpisokTovarov.DataSource = table1;
            db.closeConnection();

        }
        public void otobrZacaziAdmin()
        {
            table2.Clear();
            SqlCommand command = new SqlCommand("select * from Заказ ", db.GetConnection());
        
            adapter2.SelectCommand = command;
            adapter2.Fill(table2);
            db.openConnection();
            this.dataGridViewZakazi.DataSource = table2;
            db.closeConnection();

        }
        public void otobrZacazi()
        {
            table3.Clear();
            SqlCommand command = new SqlCommand("select * from Заказ where Пользователь=@Пользователь", db.GetConnection());
            command.Parameters.Add("@Пользователь", SqlDbType.Int).Value = Convert.ToInt32(labelID.Text);
            adapter3.SelectCommand = command;
            adapter3.Fill(table3);
            db.openConnection();
            this.dataGridViewZakazi.DataSource = table3;
            db.closeConnection();

        }

        private void входToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Vhod frm = new Vhod();
            frm.ShowDialog();
            Hide();
        }

        private void регистрацияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Registraciya frm = new Registraciya();
            frm.Show();
        }

        private void dataGridViewZakazi_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBoxKodZacaza.Text = dataGridViewZakazi.CurrentRow.Cells[0].Value.ToString();
            dateTimePickerDataZacaza.Text = dataGridViewZakazi.CurrentRow.Cells[1].Value.ToString();
            textBoxSummaZacaza.Text = dataGridViewZakazi.CurrentRow.Cells[2].Value.ToString();
            comboBoxPunktVidachi.SelectedValue = dataGridViewZakazi.CurrentRow.Cells[3].Value.ToString();
            textBoxKodPolucheniya.Text = dataGridViewZakazi.CurrentRow.Cells[4].Value.ToString();
            comboBoxPolzovatel.SelectedValue = dataGridViewZakazi.CurrentRow.Cells[5].Value.ToString();
            textBoxStatusZakaza.Text = dataGridViewZakazi.CurrentRow.Cells[6].Value.ToString();
        }

        private void buttonDobavitTovar_Click(object sender, EventArgs e)
        {
            DobavitRedactTovar frm = new DobavitRedactTovar();
            frm.buttonDobavitTovar.Visible = true;
            frm.Show();
        }

        private void buttonRedactirovatTovar_Click(object sender, EventArgs e)
        {
            DobavitRedactTovar frm = new DobavitRedactTovar();
            frm.buttonRedactirovatTovar.Visible = true;
            frm.textBoxKodTovara.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[0].Value.ToString();
            frm.textBoxNazvaniyeTovara.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[1].Value.ToString();
            frm.textBoxOpisaniye.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[2].Value.ToString();
            frm.textBoxCena.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[3].Value.ToString();
            frm.pictureBoxFoto.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[4].Value.ToString();
            frm.comboBoxScidka.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[5].Value.ToString();

            frm.Show();
        }

        private void buttonUdalitTovar_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Delete from Товары where Код_товаров=@Код_товаров", db.GetConnection());
            command.Parameters.Add("@Код_товаров", SqlDbType.Int).Value = Convert.ToInt32(labelKodTovara.Text);
            db.openConnection();
            SqlDataReader reader11 = command.ExecuteReader();
            db.closeConnection();

            otobrTovari();
        }

        private void dataGridViewSpisokTovarov_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            labelKodTovara.Text = dataGridViewSpisokTovarov.CurrentRow.Cells[0].Value.ToString();
        }

        private void buttonPoiskTovarov_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridViewSpisokTovarov.ColumnCount - 1; i++)
            {
                for (int j = 0; j < dataGridViewSpisokTovarov.RowCount - 1; j++)
                {
                    dataGridViewSpisokTovarov[i, j].Style.BackColor = Color.White;
                    dataGridViewSpisokTovarov[i, j].Style.ForeColor = Color.Black;
                }
            }
            for (int i = 0; i < dataGridViewSpisokTovarov.ColumnCount; i++)
            {
                for (int j = 0; j < dataGridViewSpisokTovarov.RowCount - 1; j++)
                {
                    if (dataGridViewSpisokTovarov[i, j].Value.ToString().IndexOf(textBoxPoiskTovarov.Text) != -1)
                    {
                        dataGridViewSpisokTovarov[i, j].Style.BackColor = Color.FromArgb(253, 209, 112);
                        dataGridViewSpisokTovarov[i, j].Style.ForeColor = Color.Black;
                    }
                }
            }
            textBoxPoiskTovarov.Clear();
        }


        private void buttonRedactirovatZacaz_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Update Заказ set  Дата_заказа=@Дата_заказа,Сумма_заказа=@Сумма_заказа,Пункт_выдачи=@Пункт_выдачи,Код_получения=@Код_получения,Пользователь=@Пользователь,Статус_заказа=@Статус_заказа where Код_заказа=@Код_заказа", db.GetConnection());
            command.Parameters.Add("@Код_заказа", SqlDbType.Int).Value = Convert.ToInt32(textBoxKodZacaza.Text);
            command.Parameters.Add("@Дата_заказа", SqlDbType.DateTime).Value = Convert.ToDateTime(dateTimePickerDataZacaza.Value);
            command.Parameters.Add("@Сумма_заказа", SqlDbType.Int).Value = Convert.ToInt32(textBoxSummaZacaza.Text);
            command.Parameters.Add("@Пункт_выдачи", SqlDbType.Int).Value = Convert.ToInt32(a);
            command.Parameters.Add("@Код_получения", SqlDbType.Int).Value = Convert.ToInt32(textBoxKodPolucheniya.Text);
            command.Parameters.Add("@Пользователь", SqlDbType.Int).Value = Convert.ToInt32(b);
            command.Parameters.Add("@Статус_заказа", SqlDbType.NVarChar).Value = Convert.ToString(textBoxStatusZakaza.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Данные сохранены!");
            db.closeConnection();
            otobrZacaziAdmin();
        }
        public void otobrPunktVidachi()
        {
            table4.Clear();
            SqlCommand command = new SqlCommand("Select * from Пункт_выдачи", db.GetConnection());

            adapter4.SelectCommand = command;
            adapter4.Fill(table4);
            db.openConnection();
            comboBoxPunktVidachi.DataSource = table4.DefaultView;
            comboBoxPunktVidachi.ValueMember = "Код_пункта_выдачи";
            comboBoxPunktVidachi.DisplayMember = "Название";
            db.closeConnection();
        }
        string a;

        private void comboBoxPunktVidachi_SelectedIndexChanged(object sender, EventArgs e)
        {
            a = comboBoxPunktVidachi.SelectedValue.ToString();
        }
        public void otobrPolzovatel()
        {
            table5.Clear();
            SqlCommand command = new SqlCommand("Select Код_пользователя, Фамилия+' '+Имя+' '+Отчество as FIO from Пользователи", db.GetConnection());
            adapter5.SelectCommand = command;
            adapter5.Fill(table5);
            db.openConnection();
            comboBoxPolzovatel.DataSource = table5.DefaultView;
            comboBoxPolzovatel.ValueMember = "Код_пользователя";
            comboBoxPolzovatel.DisplayMember = "FIO";
            db.closeConnection();
        }
        string b;
        private void comboBoxPolzovatel_SelectedIndexChanged(object sender, EventArgs e)
        {
            b = comboBoxPolzovatel.SelectedValue.ToString();
        }
    }
}
