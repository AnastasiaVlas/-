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
    public partial class Registraciya : Form
    {
        DB db = new DB();
        public Registraciya()
        {
            InitializeComponent();
        }
        private void buttonRegistraciya_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Insert into Пользователи(Фамилия, Имя, Отчество, Почта, Пароль, Роль) values (@Фамилия, @Имя, @Отчество, @Почта, @Пароль, @Роль)", db.GetConnection());
            command.Parameters.Add("@Фамилия", SqlDbType.NVarChar).Value = Convert.ToString(textBoxFamiliya.Text);
            command.Parameters.Add("@Имя", SqlDbType.NVarChar).Value = Convert.ToString(textBoxImya.Text);
            command.Parameters.Add("@Отчество", SqlDbType.NVarChar).Value = Convert.ToString(textBoxOtchestvo.Text);
            command.Parameters.Add("@Почта", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPochta.Text);
            command.Parameters.Add("@Пароль", SqlDbType.NVarChar).Value = Convert.ToString(textBoxParol.Text);
            command.Parameters.Add("@Роль", SqlDbType.NVarChar).Value = "Клиент";
            db.openConnection();
            SqlDataReader reader = command.ExecuteReader();
            db.closeConnection();

            MessageBox.Show("Запись добавлена!");
            this.Close();
        }
        private void Registraciya_Load(object sender, EventArgs e)
        {
            
        }

       
    }
}
