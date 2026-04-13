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

namespace Bonus_Project1
{
    public partial class FrmStudentNotes : Form
    {
        public FrmStudentNotes()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-RIL0VMV\SQLEXPRESS;Initial Catalog=BonusOkul;Integrated Security=True;TrustServerCertificate=True");
        public int loginNumber;
        private void FrmStudentNotes_Load(object sender, EventArgs e)
        {
            //Datagride notlar tablosunu getirme
            connection.Open();
            SqlCommand command = new SqlCommand("select LessonName, Exam1, Exam2, Exam3, Project, Gpa from Tbl_Notes\r\nInner join Tbl_Lessons on Tbl_Notes.LessonId = Tbl_Lessons.LessonId where StdId = @p1", connection);
            command.Parameters.AddWithValue("@p1", loginNumber);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            connection.Close();

            //Form başlığına id ye göre öğrenci ad soyad getirme
            connection.Open();
            SqlCommand command1 = new SqlCommand("select StdFirstName, StdLastName from Tbl_Students where StdId = @p1", connection);
            command1.Parameters.AddWithValue("@p1", loginNumber);
            SqlDataReader dr = command1.ExecuteReader();
            if (dr.Read())
            {
                this.Text = dr[0] + " " + dr[1];

            }
            connection.Close();
        }
    }
}
