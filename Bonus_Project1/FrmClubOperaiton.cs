using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Bonus_Project1
{
    public partial class FrmClubOperaiton : Form
    {
        public FrmClubOperaiton()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-RIL0VMV\SQLEXPRESS;Initial Catalog=BonusOkul;Integrated Security=True;TrustServerCertificate=True");

        void list()
        {
            //datagridview e kulüp verilerini çekme

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter("select * from Tbl_Clubs", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void FrmClubOperaiton_Load(object sender, EventArgs e)
        {
            
            list();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //datagridview de hücreye tıklanıldığında texboxlara verilerin gelmesi
            //Bu şekilde kullanımda hücre yerine başlığa tıklanırsa -1 döner ve ArgumentOutOfRangeException hatası alırız.
            //Bunun önüne geçmek için try-catch yapısını kullanıp programın çökmesinin önüne geçtik.
            try
            {
                TxtClubId.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                TxtClubName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Tablodaki hücrelerden birini seçinn...");
            }
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            list();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand command = new SqlCommand("insert into Tbl_Clubs (ClubName) values (@p1)", connection);
            command.Parameters.AddWithValue("@p1", TxtClubName.Text);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Club has been successfully added.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand command = new SqlCommand("delete from Tbl_Clubs where ClubId = @p1", connection);
            command.Parameters.AddWithValue("@p1", TxtClubId.Text);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Club has been successfully deleted.");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand command = new SqlCommand("update Tbl_Clubs set ClubName = @p2 where ClubId = @p1", connection);
            command.Parameters.AddWithValue("@p1", TxtClubId.Text);
            command.Parameters.AddWithValue("@p2", TxtClubName.Text);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Club has been successfully updated.");
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
