using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CRUD
{
    public class Form1 : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=CRUDDB;Integrated Security=True;TrustServerCertificate=True;";

        private TextBox txtID, txtName, txtAge;
        private Button btnCreate, btnRead, btnUpdate, btnDelete, btnClear;
        private DataGridView dataGridView1;
        private int? selectedRowNo = null;

        public Form1()
        {
            BuildInterface();
            ReadRecords();
        }

        private void BuildInterface()
        {
            Text = "CrudApplication";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 650);
            MinimumSize = new Size(760, 560);
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10F);

            Label heading = new Label
            {
                Text = "CrudApplication",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 55, 90),
                AutoSize = true,
                Location = new Point(30, 20)
            };
            Controls.Add(heading);

            AddLabel("Label1 = ID", 35, 85);
            txtID = AddTextBox(160, 80);

            AddLabel("Label2 = Name", 35, 130);
            txtName = AddTextBox(160, 125);

            AddLabel("Label3 = Age", 35, 175);
            txtAge = AddTextBox(160, 170);

            btnCreate = AddButton("Create", 35, 225, Color.SeaGreen);
            btnRead = AddButton("Read", 155, 225, Color.SteelBlue);
            btnUpdate = AddButton("Update", 275, 225, Color.DarkOrange);
            btnDelete = AddButton("Delete", 395, 225, Color.Firebrick);
            btnClear = AddButton("Clear", 515, 225, Color.DimGray);

            btnCreate.Click += (s, e) => CreateRecord();
            btnRead.Click += (s, e) => ReadRecords();
            btnUpdate.Click += (s, e) => UpdateRecord();
            btnDelete.Click += (s, e) => DeleteRecord();
            btnClear.Click += (s, e) => ClearInputs();

            dataGridView1 = new DataGridView
            {
                Name = "dataGridView1",
                Location = new Point(35, 285),
                Size = new Size(810, 290),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            Controls.Add(dataGridView1);

            Label note = new Label
            {
                Text = "Tip: Select a row in the table before using Update or Delete.",
                AutoSize = true,
                ForeColor = Color.DimGray,
                Location = new Point(35, 585),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            Controls.Add(note);
        }

        private void AddLabel(string caption, int x, int y)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(x, y + 5), AutoSize = true });
        }

        private TextBox AddTextBox(int x, int y)
        {
            TextBox box = new TextBox
            {
                Location = new Point(x, y),
                Width = 260,
                Name = "txt" + y
            };
            Controls.Add(box);
            return box;
        }

        private Button AddButton(string caption, int x, int y, Color color)
        {
            Button button = new Button
            {
                Text = caption,
                Location = new Point(x, y),
                Size = new Size(105, 38),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            Controls.Add(button);
            return button;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private object TextOrDbNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private object AgeOrDbNull()
        {
            if (string.IsNullOrWhiteSpace(txtAge.Text))
                return DBNull.Value;

            int age;
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age < 0)
                throw new Exception("Age must be a whole number (0 or greater), or leave it empty.");
            return age;
        }

        private void CreateRecord()
        {
            try
            {
                object ageValue = AgeOrDbNull();
                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.Students (ID, [Name], Age) VALUES (@ID, @Name, @Age);", con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.VarChar, 50).Value = TextOrDbNull(txtID.Text);
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = TextOrDbNull(txtName.Text);
                    cmd.Parameters.Add("@Age", SqlDbType.Int).Value = ageValue;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Record created successfully.", "Create", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReadRecords();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Create failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Create failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ReadRecords()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT RowNo, ID, [Name], Age FROM dbo.Students ORDER BY RowNo DESC;", con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                    if (dataGridView1.Columns["RowNo"] != null)
                        dataGridView1.Columns["RowNo"].Visible = false;
                    if (dataGridView1.Columns["ID"] != null)
                        dataGridView1.Columns["ID"].HeaderText = "ID";
                    if (dataGridView1.Columns["Name"] != null)
                        dataGridView1.Columns["Name"].HeaderText = "Name";
                    if (dataGridView1.Columns["Age"] != null)
                        dataGridView1.Columns["Age"].HeaderText = "Age";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read records. First run SQL_Setup.sql in SSMS.\n\n" + ex.Message,
                    "Read failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateRecord()
        {
            if (selectedRowNo == null)
            {
                MessageBox.Show("Please select a record from the table first.");
                return;
            }

            try
            {
                object ageValue = AgeOrDbNull();
                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE dbo.Students SET ID=@ID, [Name]=@Name, Age=@Age WHERE RowNo=@RowNo;", con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.VarChar, 50).Value = TextOrDbNull(txtID.Text);
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = TextOrDbNull(txtName.Text);
                    cmd.Parameters.Add("@Age", SqlDbType.Int).Value = ageValue;
                    cmd.Parameters.Add("@RowNo", SqlDbType.Int).Value = selectedRowNo.Value;
                    con.Open();
                    if (cmd.ExecuteNonQuery() == 0)
                        MessageBox.Show("The selected record was not found.");
                    else
                        MessageBox.Show("Record updated successfully.");
                }
                ReadRecords();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRecord()
        {
            if (selectedRowNo == null)
            {
                MessageBox.Show("Please select a record from the table first.");
                return;
            }

            DialogResult answer = MessageBox.Show("Are you sure you want to delete this record?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Students WHERE RowNo=@RowNo;", con))
                {
                    cmd.Parameters.Add("@RowNo", SqlDbType.Int).Value = selectedRowNo.Value;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Record deleted successfully.");
                ReadRecords();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;

            object rowNo = dataGridView1.CurrentRow.Cells["RowNo"].Value;
            if (rowNo == null || rowNo == DBNull.Value) return;

            selectedRowNo = Convert.ToInt32(rowNo);
            txtID.Text = CellText("ID");
            txtName.Text = CellText("Name");
            txtAge.Text = CellText("Age");
        }

        private string CellText(string columnName)
        {
            object value = dataGridView1.CurrentRow.Cells[columnName].Value;
            return value == null || value == DBNull.Value ? "" : Convert.ToString(value);
        }

        private void ClearInputs()
        {
            txtID.Clear();
            txtName.Clear();
            txtAge.Clear();
            selectedRowNo = null;
            dataGridView1.ClearSelection();
            txtID.Focus();
        }
    }
}
