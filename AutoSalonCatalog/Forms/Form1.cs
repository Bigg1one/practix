using Microsoft.Data.SqlClient;

namespace AutoSalonCatalog.Forms;

public partial class Form1 : Form
{
    private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=AutoSalonCatalogDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public Form1()
    {
        InitializeComponent();
    }

    private void buttonLogin_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxLogin.Text) || string.IsNullOrWhiteSpace(textBoxPassword.Text))
        {
            MessageBox.Show("Введите логин и пароль");
            return;
        }

        try
        {
            using SqlConnection con = new(ConnectionString);
            con.Open();

            string sql = """
                SELECT u.RoleId, u.FullName
                FROM dbo.Users u
                WHERE u.Login = @log AND u.PasswordHash = @pass;
                """;

            SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@log", textBoxLogin.Text.Trim());
            cmd.Parameters.AddWithValue("@pass", textBoxPassword.Text);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int roleId = Convert.ToInt32(reader["RoleId"]);
                string fio = reader["FullName"].ToString() ?? "";

                Form2 f = new(roleId, fio);
                f.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка подключения: " + ex.Message);
        }
    }
}
