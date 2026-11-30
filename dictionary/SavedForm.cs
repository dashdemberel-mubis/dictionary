using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace dictionary
{
    // Санасан үгсийн жагсаалт: saved.db -> saved_words хүснэгт
    public partial class SavedForm : Form
    {
        private readonly string savedDb;

        public SavedForm(string savedDb)
        {
            InitializeComponent();
            this.savedDb = savedDb;
        }

        private void SavedForm_Load(object sender, EventArgs e)
        {
            LoadSaved();
        }

        // saved.db-тэй холбогдоно (терминал дээр: sqlite3 saved.db)
        private SQLiteConnection OpenSaved()
        {
            var conn = new SQLiteConnection("Data Source=" + savedDb);
            conn.Open();
            return conn;
        }

        private void LoadSaved()
        {
            try
            {
                var table = new DataTable();
                using (var conn = OpenSaved())
                using (var adapter = new SQLiteDataAdapter("SELECT * FROM saved_words;", conn))
                {
                    adapter.Fill(table);
                }

                dataGridView1.DataSource = table;
                dataGridView1.Columns["id"].Visible = false;
                dataGridView1.Columns["eng"].HeaderText = "Англи";
                dataGridView1.Columns["mon"].HeaderText = "Монгол";
                dataGridView1.Columns["rus"].HeaderText = "Орос";
                dataGridView1.Columns["saved_at"].HeaderText = "Санасан огноо";

                lblCount.Text = "Нийт: " + table.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өгөгдөл уншихад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var row = dataGridView1.CurrentRow;
            if (row == null || !row.Selected)
            {
                MessageBox.Show("Хасах үгээ сонгоно уу.", "Анхааруулга",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = OpenSaved())
                using (var cmd = conn.CreateCommand())
                {
                    // WHERE заавал! Үгүй бол бүх мөр устна.
                    cmd.CommandText = "DELETE FROM saved_words WHERE id = @id;";
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt64(row.Cells["id"].Value));
                    cmd.ExecuteNonQuery();
                }
                LoadSaved();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveAll_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Санасан үг байхгүй байна.", "Мэдээлэл",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    "Санасан " + dataGridView1.Rows.Count + " үгийг бүгдийг нь устгах уу?\n" +
                    "(Толь бичгээс устгахгүй, зөвхөн санасан жагсаалтаас хасна.)",
                    "Баталгаажуулах", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = OpenSaved())
                using (var cmd = conn.CreateCommand())
                {
                    // Энд WHERE-гүй бичсэн нь зориуд: бүх санасан үгийг устгана
                    cmd.CommandText = "DELETE FROM saved_words;";
                    cmd.ExecuteNonQuery();
                }
                LoadSaved();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
