using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp8
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;user=root;password=Aalyansh@u123;database=StudentDB;";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void LoadTable()
        {
            string query = "SELECT * FROM Studenta";

            using (var connection = new MySqlConnection(connectionString))
            {
                var adapter = new MySqlDataAdapter(query, connection);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("Connection Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Failed: " + ex.Message);
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            string StudentId = textBox3.Text;
            string fullName = textBox4.Text;
            string gpa = textBox5.Text;
            string major = textBox6.Text;
            string query = "INSERT INTO Studenta (student_id, fullname, gpa, major) VALUES (@id, @name, @gpa, @major)";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", StudentId);
                command.Parameters.AddWithValue("@name", fullName);
                command.Parameters.AddWithValue("@gpa", gpa);
                command.Parameters.AddWithValue("@major", major);
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("Data inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTable();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting data:"+ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
        }
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
