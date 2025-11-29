namespace Employee_Mnagment_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Add_Click(object sender, EventArgs e)
        {
            using (var db = new EmployeeContext())
            {
                var emp = new Employee()
                {
                    Name = textBox2.Text,
                    FatherName = textBox3.Text,
                    CNIC = textBox4.Text,
                    desig = textBox5.Text,
                    salary = Convert.ToDecimal(textBox6.Text),
                    Depart = comboBox1.SelectedItem?.ToString(),
                    HireDate = dateTimePicker1.Value,
                };

                db.Employees.Add(emp);
                db.SaveChanges();
            }

            MessageBox.Show("Employee Added Successfully.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var db = new EmployeeContext())
            {
                int id = int.Parse(textBox1.Text);
                var emp = db.Employees.Find(id);
                if (emp != null)
                {
                    emp.Name = textBox1.Text;
                    emp.FatherName = textBox2.Text;
                    emp.CNIC = textBox3.Text;
                    emp.desig = textBox4.Text;
                    emp.salary = Convert.ToDecimal(textBox5.Text);
                    emp.Depart = comboBox1.SelectedItem?.ToString();
                    emp.HireDate = dateTimePicker1.Value;

                    db.SaveChanges();

                    MessageBox.Show("Employee updated successfully.");
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var db = new EmployeeContext())
            {
                int id = int.Parse(textBox1.Text);
                var emp = db.Employees.Find(id);
                if (emp != null)
                {
                    db.Employees.Remove(emp);
                    db.SaveChanges();

                    MessageBox.Show("Employee has been deleted successfully");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (var db = new EmployeeContext())
            {
                dataGridView1.DataSource = db.Employees.ToList();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        
            textBox1.Clear(); 
            textBox2.Clear(); 
            textBox3.Clear(); 
            textBox4.Clear(); 
            textBox5.Clear(); 
            textBox6.Clear();
            comboBox1.SelectedIndex = -1; 
            dateTimePicker1.Value = DateTime.Now; 
        }

    }
}


    

