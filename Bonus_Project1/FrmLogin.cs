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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FrmStudentNotes studentNotes = new FrmStudentNotes();
            studentNotes.loginNumber = Convert.ToInt16(textBox1.Text);
            studentNotes.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FrmTeacher teacher = new FrmTeacher();
            teacher.Show();
        }
    }
}
