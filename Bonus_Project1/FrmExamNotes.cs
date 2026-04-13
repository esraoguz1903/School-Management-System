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
    public partial class FrmExamNotes : Form
    {
        public FrmExamNotes()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-RIL0VMV\SQLEXPRESS;Initial Catalog=BonusOkul;Integrated Security=True;TrustServerCertificate=True");
        DataSet1TableAdapters.Tbl_NotesTableAdapter ds = new DataSet1TableAdapters.Tbl_NotesTableAdapter();
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ds.GetNotes(int.Parse(TxtStudentId.Text));
        }

        private void FrmExamNotes_Load(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("select * from Tbl_Lessons",connection);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            da.Fill(dt);
            CmbLesson.DisplayMember = "LessonName";
            CmbLesson.ValueMember = "LessonId";
            CmbLesson.DataSource = dt;

        }
        int notId;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            notId = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            CmbLesson.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            TxtExam1.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            TxtExam2.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            TxtExam3.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            TxtProject.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            TxtGpa.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            TxtStatus.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            int exam1, exam2,exam3,project;
            double gpa = 0;

            exam1 = Convert.ToInt16(TxtExam1.Text);
            exam2 = Convert.ToInt16(TxtExam2.Text);
            exam3 = Convert.ToInt16(TxtExam3.Text);
            project = Convert.ToInt16(TxtProject.Text);

            gpa = (exam1 + exam2 + exam3 + project) / 4.0;

            TxtGpa.Text = gpa.ToString();

            if(gpa > 50)
            {
                TxtStatus.Text = "True";
            }
            else
            {
                TxtStatus.Text = "False";   
            }

        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            ds.UpdateNotes(byte.Parse(TxtExam1.Text), byte.Parse(TxtExam2.Text), byte.Parse(TxtExam3.Text), byte.Parse(TxtProject.Text), decimal.Parse(TxtGpa.Text), bool.Parse(TxtStatus.Text), notId);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            TxtStudentId.Text = "";
            CmbLesson.Text = "";
            TxtExam1.Text = "";
            TxtExam2.Text = "";
            TxtExam3.Text = "";
            TxtProject.Text = "";
            TxtGpa.Text = "";
            TxtStatus.Text = "";

        }
    }
}
