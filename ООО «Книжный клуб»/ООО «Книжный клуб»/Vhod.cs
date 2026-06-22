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
    public partial class Vhod : Form
    {
        DB db = new DB();
        SqlDataAdapter adapter1 = new SqlDataAdapter();
        DataTable table1 = new DataTable();

        public Vhod()
        {
            InitializeComponent();
        }

        private void buttonVhod_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Select * from Пользователи Where Почта=@login and Пароль=@password ", db.GetConnection());
            command.Parameters.Add("@login", SqlDbType.NVarChar).Value = Convert.ToString(textBoxLogin.Text);
            command.Parameters.Add("@password", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPassword.Text);
            adapter1.SelectCommand = command;
            adapter1.Fill(table1);
            if (table1.Rows.Count > 0)
            {
                if (table1.Rows[0]["Роль"].ToString() == "Администратор")
                {
                    Glavnaiya frm = new Glavnaiya();
                    frm.labelFIO.Text = "Добро пожаловать! " + table1.Rows[0]["Роль"].ToString() + " - " + table1.Rows[0]["Фамилия"].ToString() + " " + table1.Rows[0]["Имя"].ToString() + " " + table1.Rows[0]["Отчество"].ToString() + ".";
                    frm.labelID.Text = table1.Rows[0]["Код_пользователя"].ToString();
                    frm.labelFIO.Visible = true;
                    frm.buttonDobavitTovar.Visible = true;
                    frm.buttonRedactirovatTovar.Visible = true;
                    frm.buttonUdalitTovar.Visible = true;
                    frm.buttonRedactirovatZacaz.Visible = true;
                    frm.buttonSformirovatZacaz.Visible = true;
                    frm.otobrZacaziAdmin();
                    frm.otobrPolzovatel();
                    frm.otobrPunktVidachi();
                    frm.groupBoxZacazi.Visible = true;
                    frm.buttonProsmotrZakaza.Visible = true;
                    frm.Show();
                    Hide();
                }
                if (table1.Rows[0]["Роль"].ToString() == "Менеджер")
                {
                    Glavnaiya frm = new Glavnaiya();
                    frm.labelFIO.Text = "Добро пожаловать! " + table1.Rows[0]["Роль"].ToString() + " - " + table1.Rows[0]["Фамилия"].ToString() + " " + table1.Rows[0]["Имя"].ToString() + " " + table1.Rows[0]["Отчество"].ToString() + ".";
                    frm.labelID.Text = table1.Rows[0]["Код_пользователя"].ToString();
                    frm.labelFIO.Visible = true;
                    frm.buttonRedactirovatZacaz.Visible = true;
                    frm.buttonSformirovatZacaz.Visible = true;
                    frm.otobrZacaziAdmin();
                    frm.otobrPolzovatel();
                    frm.otobrPunktVidachi();
                    frm.groupBoxZacazi.Visible = true;
                    frm.buttonProsmotrZakaza.Visible = true;
                    frm.Show();
                    Hide();
                }
                if (table1.Rows[0]["Роль"].ToString() == "Клиент")
                {
                    Glavnaiya frm = new Glavnaiya();
                    frm.labelFIO.Text = "Добро пожаловать! " + table1.Rows[0]["Роль"].ToString() + " - " + table1.Rows[0]["Фамилия"].ToString() + " " + table1.Rows[0]["Имя"].ToString() + " " + table1.Rows[0]["Отчество"].ToString() + ".";
                    frm.labelID.Text = table1.Rows[0]["Код_пользователя"].ToString();
                    frm.labelFIO.Visible = true;
                    frm.buttonSformirovatZacaz.Visible = true;
                    frm.otobrZacazi();
                    frm.Show();
                    Hide();
                }
            }
            else MessageBox.Show("Вы ввели неверный логин или пароль");
        }
    }
    }

