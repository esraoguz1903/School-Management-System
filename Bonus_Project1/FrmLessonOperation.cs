using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bonus_Project1
{
    public partial class FrmLessonOperation : Form
    {
        public FrmLessonOperation()
        {
            InitializeComponent();
        }
        DataSet1TableAdapters.Tbl_LessonsTableAdapter ds = new DataSet1TableAdapters.Tbl_LessonsTableAdapter();

        private void FrmLessonOperation_Load(object sender, EventArgs e)
        {
           
            dataGridView1.DataSource = ds.GetLessonList();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ds.AddLesson(TxtLessonName.Text);
            MessageBox.Show("Lesson has been successfuly added."); 
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ds.GetLessonList();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            ds.DeleteLesson(byte.Parse(TxtLessonId.Text));
            MessageBox.Show("Lesson has been successfuly deleted.");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtLessonId.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            TxtLessonName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            ds.UpdateLesson(TxtLessonName.Text, byte.Parse(TxtLessonId.Text));
            MessageBox.Show("Lesson has been successfuly updated.");
        }
    }
}
