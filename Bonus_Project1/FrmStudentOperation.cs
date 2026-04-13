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


namespace Bonus_Project1
{
    public partial class FrmStudentOperation : Form
    {
        public FrmStudentOperation()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-RIL0VMV\SQLEXPRESS;Initial Catalog=BonusOkul;Integrated Security=True;TrustServerCertificate=True");
        DataSet1TableAdapters.DataTable1TableAdapter ds = new DataSet1TableAdapters.DataTable1TableAdapter();
        private void FrmStudentOperation_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ds.GetStudentList();
            SqlCommand cmd = new SqlCommand("select * from Tbl_Clubs", connection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            CmbStudentClub.DisplayMember = "ClubName";  //Comboboxda görünecek olan kısım
            CmbStudentClub.ValueMember = "ClubId"; //Göürnen kısmın arka planındaki değer
            CmbStudentClub.DataSource = dt; 

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        string c = "";
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            
            
           
            ds.AddStudent(TxtStudentName.Text, TxtStudentSurname.Text, byte.Parse(CmbStudentClub.SelectedValue.ToString()), c);
            MessageBox.Show("Student has been suuccessfully added.");
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ds.GetStudentList();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                TxtStudentId.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                TxtStudentName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                TxtStudentSurname.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();


                string gender = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString(); //Sonuç kız ya da erkek dönecek

                if (gender == "Kız")
                {
                    radioButton1.Checked = true;
                }
                if (gender == "Erkek")
                {
                    radioButton2.Checked = true;
                }

                CmbStudentClub.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Please select a cell from the list");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            ds.DeleteStudent(Convert.ToInt16(TxtStudentId.Text));
            MessageBox.Show("Student has been suuccessfully deleted.");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            
            ds.UpdateStudent(TxtStudentName.Text, TxtStudentSurname.Text, byte.Parse(CmbStudentClub.SelectedValue.ToString()), c, int.Parse(TxtStudentId.Text));
            MessageBox.Show("Student has been suuccessfully updated.");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                c = "Kız";
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                c = "Erkek";
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ds.GetStudent(TxtStdNameSearch.Text);
        }
    }
}
