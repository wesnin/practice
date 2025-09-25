using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class MainForm : Form
    {
        private readonly string _connectionString =
            "Data Source=ADCLG1;Initial Catalog=ДЭУПЗахарченко;Integrated Security=True";

        public MainForm()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Partners";
                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridViewPartners.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке партнеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnerHistory(int partnerId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Partner_services WHERE [ПартнерID] = @PartnerID";
                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@PartnerID", partnerId);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridViewHistory.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPartners();
            dataGridViewHistory.DataSource = null;
            lblHistory.Text = "История оказанных услуг:";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new PartnerForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var connection = new SqlConnection(_connectionString))
                        {
                            connection.Open();
                            string query = @"
                                INSERT INTO Partners 
                                (Тип_партнера, Наименование_партнера, Email, Телефон_партнера, 
                                 Юридический_адрес_партнера, ИНН, Рейтинг, Руководитель) 
                                VALUES (@Type, @Name, @Email, @Phone, @Address, @INN, @Rating, @Director)";

                            using (var cmd = new SqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@Type", form.PartnerType);
                                cmd.Parameters.AddWithValue("@Name", form.PartnerName);
                                cmd.Parameters.AddWithValue("@Email", form.Email);
                                cmd.Parameters.AddWithValue("@Phone", form.Phone);
                                cmd.Parameters.AddWithValue("@Address", form.LegalAddress);
                                cmd.Parameters.AddWithValue("@INN", form.INN);
                                cmd.Parameters.AddWithValue("@Rating", form.Rating);
                                cmd.Parameters.AddWithValue("@Director", form.Director);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Партнер успешно добавлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при добавлении партнера: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Выберите партнера для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridViewPartners.CurrentRow;
            if (row.Cells["ПартнерID"].Value == null)
            {
                MessageBox.Show("Невозможно определить ID партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = Convert.ToInt32(row.Cells["ПартнерID"].Value);

            using (var form = new PartnerForm())
            {
                form.PartnerType = row.Cells["Тип_партнера"]?.Value?.ToString() ?? "";
                form.PartnerName = row.Cells["Наименование_партнера"]?.Value?.ToString() ?? "";
                form.Email = row.Cells["Email"]?.Value?.ToString() ?? "";
                form.Phone = row.Cells["Телефон_партнера"]?.Value?.ToString() ?? "";
                form.LegalAddress = row.Cells["Юридический_адрес_партнера"]?.Value?.ToString() ?? "";
                form.INN = row.Cells["ИНН"]?.Value?.ToString() ?? "";
                form.Rating = row.Cells["Рейтинг"]?.Value != null
                    ? Convert.ToDecimal(row.Cells["Рейтинг"].Value) : 0;
                form.Director = row.Cells["Руководитель"]?.Value?.ToString() ?? "";

                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var connection = new SqlConnection(_connectionString))
                        {
                            connection.Open();
                            string query = @"
                                UPDATE Partners SET 
                                    Тип_партнера = @Type, 
                                    Наименование_партнера = @Name, 
                                    Email = @Email, 
                                    Телефон_партнера = @Phone, 
                                    Юридический_адрес_партнера = @Address, 
                                    ИНН = @INN, 
                                    Рейтинг = @Rating, 
                                    Руководитель = @Director 
                                WHERE ПартнерID = @ID";

                            using (var cmd = new SqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@ID", partnerId);
                                cmd.Parameters.AddWithValue("@Type", form.PartnerType);
                                cmd.Parameters.AddWithValue("@Name", form.PartnerName);
                                cmd.Parameters.AddWithValue("@Email", form.Email);
                                cmd.Parameters.AddWithValue("@Phone", form.Phone);
                                cmd.Parameters.AddWithValue("@Address", form.LegalAddress);
                                cmd.Parameters.AddWithValue("@INN", form.INN);
                                cmd.Parameters.AddWithValue("@Rating", form.Rating);
                                cmd.Parameters.AddWithValue("@Director", form.Director);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    MessageBox.Show("Партнер не найден для обновления", "Ошибка",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        MessageBox.Show("Данные партнера успешно обновлены!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении партнера: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnViewHistory_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Выберите партнера для просмотра истории", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridViewPartners.CurrentRow;
            if (row.Cells["ПартнерID"].Value == null)
            {
                MessageBox.Show("Невозможно определить ID партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = Convert.ToInt32(row.Cells["ПартнерID"].Value);
            string partnerName = row.Cells["Наименование_партнера"]?.Value?.ToString() ?? "Неизвестный";

            LoadPartnerHistory(partnerId);
            lblHistory.Text = $"История услуг для: {partnerName}";
        }
    }
}