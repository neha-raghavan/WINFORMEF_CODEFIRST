using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WINFORMEF_CODEFIRST.Model;

namespace WINFORMEF_CODEFIRST
{
    public partial class Form1 : Form
    {
        Employee emp=new Employee();
        DatabaseContext db = new DatabaseContext();
        int id = 0;
        public Form1()
        {
            InitializeComponent();
            bindGridView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        void bindGridView()
        {
            dataGridView1.DataSource = db.Employees.ToList<Employee>();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            emp.Name=txtName.Text;
            emp.Age=Convert.ToInt32( txtAge.Text);
            emp.Gender=comboBox1.SelectedItem.ToString();
            emp.Designation=txtDesgn.Text;
            db.Employees.Add(emp);
            int a= db.SaveChanges();
            if (a > 0)
            {
                MessageBox.Show("Data  Inserted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bindGridView();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Data Not Inserted","Failure",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
           
        }
        void ResetControls()
        {
            txtName.Clear();
            txtAge.Clear();
            txtDesgn.Clear();
            comboBox1.SelectedItem = null;
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
            emp=db.Employees.Where(x=>x.Id==id).FirstOrDefault();
            txtName.Text = emp.Name;
            txtAge.Text=emp.Age.ToString();
            txtDesgn.Text=emp.Designation;
            comboBox1.SelectedItem=emp.Gender;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            emp.Id = id;
            emp.Name = txtName.Text;
            emp.Designation=txtDesgn.Text;
            emp.Age=Convert.ToInt32(txtAge.Text);
            emp.Gender=comboBox1.SelectedItem.ToString();
            db.Entry(emp).State = EntityState.Modified;
            int a = db.SaveChanges();
            if (a > 0)
            {
                MessageBox.Show("Data  Updated", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bindGridView();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Data Not Updated", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure to delete data ?","Alert",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if(dr==DialogResult.Yes)
            {
                emp = db.Employees.Where(x => x.Id == id).FirstOrDefault();
                db.Entry(emp).State = EntityState.Deleted;
                int a = db.SaveChanges();
                if (a > 0)
                {
                    MessageBox.Show("Data  Deleted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    bindGridView();
                    ResetControls();
                }
                else
                {
                    MessageBox.Show("Data Not Deleted", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("You have cancelled deleted operation");
            }
        }
    }
}
