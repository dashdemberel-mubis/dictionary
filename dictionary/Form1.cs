using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace dictionary
{
    public partial class Form1 : Form
    {
        // Хоёр өгөгдлийн сан exe-тэй нэг хавтаст байна (Ubuntu дээрх ~/toli-db-тэй адил):
        //   toli.db  -> words хүснэгт (үндсэн толь)
        //  saved.db -> saved_words хүснэгт (санасан үгс)

        private readonly string toliDb  = Path.Combine(Application.StartupPath, "toli.db");
        private readonly string savedDb = Path.Combine(Application.StartupPath, "saved.db");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(toliDb) || !File.Exists(savedDb))
            {
                MessageBox.Show("Өгөгдлийн сан олдсонгүй:\n" + toliDb + "\n" + savedDb, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadWords(null);
        }

        // toli.db-тэй холбогдоно (терминал дээр: sqlite3 toli.db)
        private SQLiteConnection OpenToli()
        {
            var conn = new SQLiteConnection("Data Source=" + toliDb);
            conn.Open();
            return conn;
        }

        // ---------- Алхам 5. Харах, хайх ----------

        // Үгсийг уншиж хүснэгтэд харуулна. Хайлтын талбар хоосон биш бол шүүнэ.
        private void LoadWords(long? selectId)
        {
            try
            {
                var table = new DataTable();
                using (var conn = OpenToli())
                using (var cmd = conn.CreateCommand())
                {
                    string text = txtSearch.Text.Trim();
                    if (text.Length == 0)
                    {
                        cmd.CommandText = "SELECT * FROM words;";
                    }
                    else
                    {
                        // Терминал дээр: ... WHERE eng LIKE '%t%' OR mon LIKE '%т%';
                        cmd.CommandText = "SELECT * FROM words WHERE eng LIKE @q OR mon LIKE @q OR rus LIKE @q;";
                        cmd.Parameters.AddWithValue("@q", "%" + text + "%");
                    }

                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }

                dataGridView1.DataSource = table;
                dataGridView1.Columns["id"].Visible = false;
                dataGridView1.Columns["eng"].HeaderText = "Англи";
                dataGridView1.Columns["mon"].HeaderText = "Монгол";
                dataGridView1.Columns["rus"].HeaderText = "Орос";

                if (selectId.HasValue)
                    SelectRowById(selectId.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өгөгдөл уншихад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadWords(null);
        }

        // ---------- Мөр сонгох ----------

        private long? SelectedId()
        {
            var row = dataGridView1.CurrentRow;
            if (row == null || !row.Selected) return null;
            return Convert.ToInt64(row.Cells["id"].Value);
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            var row = dataGridView1.CurrentRow;
            if (row == null || !row.Selected) return;

            txtEng.Text = Convert.ToString(row.Cells["eng"].Value);
            txtMon.Text = Convert.ToString(row.Cells["mon"].Value);
            txtRus.Text = Convert.ToString(row.Cells["rus"].Value);
        }

        private void SelectRowById(long id)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (Convert.ToInt64(row.Cells["id"].Value) == id)
                {
                    dataGridView1.CurrentCell = row.Cells["eng"];
                    row.Selected = true;
                    return;
                }
            }
        }

        // words хүснэгтийн eng, mon, rus бүгд NOT NULL тул гурвууланг нь бөглөх ёстой
        private bool InputIsEmpty()
        {
            if (txtEng.Text.Trim().Length == 0 ||
                txtMon.Text.Trim().Length == 0 ||
                txtRus.Text.Trim().Length == 0)
            {
                MessageBox.Show("Англи, Монгол, Орос гурвыг бүгдийг бөглөнө үү.", "Анхааруулга",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEng.Focus();
                return true;
            }
            return false;
        }

        // ---------- Алхам 6. Нэмэх, засах, устгах ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
                if (InputIsEmpty()) return;

            try
            {
                long newId;
                using (var conn = OpenToli())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO words (eng, mon, rus) VALUES (@eng, @mon, @rus);";
                    cmd.Parameters.AddWithValue("@eng", txtEng.Text.Trim());
                    cmd.Parameters.AddWithValue("@mon", txtMon.Text.Trim());
                    cmd.Parameters.AddWithValue("@rus", txtRus.Text.Trim());
                    cmd.ExecuteNonQuery();
                    newId = conn.LastInsertRowId;
                }

                // Шинэ үг харагдахын тулд хайлтыг цэвэрлэнэ
                txtSearch.Text = "";
                LoadWords(newId);
            }
            catch (Exception ex)
            {
                ShowWriteError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            long? id = SelectedId();
            if (id == null)
            {
                MessageBox.Show("Засах үгээ жагсаалтаас сонгоно уу.", "Анхааруулга",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (InputIsEmpty()) return;

            try
            {
                using (var conn = OpenToli())
                using (var cmd = conn.CreateCommand())
                {
                    // WHERE заавал! Үгүй бол бүх мөр өөрчлөгдөнө.
                    cmd.CommandText = "UPDATE words SET eng = @eng, mon = @mon, rus = @rus WHERE id = @id;";
                    cmd.Parameters.AddWithValue("@eng", txtEng.Text.Trim());
                    cmd.Parameters.AddWithValue("@mon", txtMon.Text.Trim());
                    cmd.Parameters.AddWithValue("@rus", txtRus.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }
                LoadWords(id);
            }
            catch (Exception ex)
            {
                ShowWriteError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            long? id = SelectedId();
            if (id == null)
            {
                MessageBox.Show("Устгах үгээ жагсаалтаас сонгоно уу.", "Анхааруулга",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string word = Convert.ToString(dataGridView1.CurrentRow.Cells["eng"].Value);
            if (MessageBox.Show("\"" + word + "\" үгийг устгах уу?", "Баталгаажуулах",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = OpenToli())
                using (var cmd = conn.CreateCommand())
                {
                    // WHERE заавал! Үгүй бол бүх мөр устна.
                    cmd.CommandText = "DELETE FROM words WHERE id = @id;";
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }
                ClearInputs();
                LoadWords(null);
            }
            catch (Exception ex)
            {
                ShowWriteError(ex);
            }
        }

        // ---------- Алхам 7. Санах: toli.db -> saved.db руу хуулах ----------

        private void btnRemember_Click(object sender, EventArgs e)
        {
            long? id = SelectedId();
            if (id == null)
            {
                MessageBox.Show("Санах үгээ жагсаалтаас сонгоно уу.", "Анхааруулга",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int added;
                using (var conn = OpenToli())
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "ATTACH DATABASE @file AS sv;";
                        cmd.Parameters.AddWithValue("@file", savedDb);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = conn.CreateCommand())
                    {
                        // OR IGNORE: аль хэдийн санасан бол (id давхцвал) дахин нэмэхгүй
                        cmd.CommandText =
                            "INSERT OR IGNORE INTO sv.saved_words (id, eng, mon, rus) " +
                            "SELECT id, eng, mon, rus FROM words WHERE id = @id;";
                        cmd.Parameters.AddWithValue("@id", id.Value);
                        added = cmd.ExecuteNonQuery();
                    }
                }

                string word = Convert.ToString(dataGridView1.CurrentRow.Cells["eng"].Value);
                MessageBox.Show(added > 0
                        ? "\"" + word + "\" үгийг санасан үгс рүү нэмлээ."
                        : "\"" + word + "\" үг аль хэдийн санасан үгсэд байна.",
                    "Санах", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowWriteError(ex);
            }
        }

        private void btnSavedList_Click(object sender, EventArgs e)
        {
            using (var f = new SavedForm(savedDb))
            {
                f.ShowDialog(this);
            }
        }

        // ---------- Бусад товчнууд ----------

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Толь бичиг\n" +
                "Хувилбар: " + Application.ProductVersion + "\n\n" +
                "Англи – Орос – Монгол толь бичиг.\n" +
                "\n" +
                "Оюутны код: IT23D***\n" +
                "Оюутан: Оюутны нэр\n" +
                //"MZB-4MZB\n\n" +
                "Copyright © 2026",
                "Програмын тухай",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearInputs()
        {
            txtEng.Text = "";
            txtMon.Text = "";
            txtRus.Text = "";
            dataGridView1.ClearSelection();
            txtEng.Focus();
        }

        private void ShowWriteError(Exception ex)
        {
            MessageBox.Show("Хадгалахад алдаа гарлаа:\n" + ex.Message, "Алдаа",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
