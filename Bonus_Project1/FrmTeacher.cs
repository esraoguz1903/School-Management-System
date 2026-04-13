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
    public partial class FrmTeacher : Form
    {
        public FrmTeacher()
        {
            InitializeComponent();
        }

        private void BtnClubOperation_Click(object sender, EventArgs e)
        {
            FrmClubOperaiton clubOperaiton = new FrmClubOperaiton();
            clubOperaiton.Show();
        }

        private void BtnLessonOperation_Click(object sender, EventArgs e)
        {
            FrmLessonOperation lessonOperation = new FrmLessonOperation();
            lessonOperation.Show();
        }

        private void BtnStudentOperation_Click(object sender, EventArgs e)
        {
            FrmStudentOperation studentOperation = new FrmStudentOperation();
            studentOperation.Show();
        }

        private void BtnExamNotes_Click(object sender, EventArgs e)
        {
            FrmExamNotes examNotes = new FrmExamNotes();
            examNotes.Show();
        }
    }
}
