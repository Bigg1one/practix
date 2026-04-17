using Microsoft.Data.SqlClient;

namespace AutoSalonCatalog.Forms;

public partial class Form3 : Form
{
    private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=AutoSalonCatalogDb;Trusted_Connection=True;TrustServerCertificate=True;";
    private readonly int _carId;

    public Form3(int carId)
    {
        InitializeComponent();
        _carId = carId;
    }

    private void Form3_Load(object sender, EventArgs e)
    {
        LoadColors();
        LoadCar();
    }

    private void LoadColors()
    {
        comboBoxColor.Items.Clear();
        using SqlConnection con = new(ConnectionString);
        con.Open();
        SqlCommand cmd = new("SELECT ColorName FROM dbo.Colors ORDER BY ColorName", con);
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            comboBoxColor.Items.Add(r["ColorName"].ToString() ?? "");
        }
    }

    private void LoadCar()
    {
        using SqlConnection con = new(ConnectionString);
        con.Open();

        string sql = """
            SELECT c.Article, b.BrandName, m.ModelName, c.ImageFileName, c.Description, c.Price, clr.ColorName
            FROM dbo.Cars c
            JOIN dbo.CarModels m ON c.ModelId = m.ModelId
            JOIN dbo.Brands b ON m.BrandId = b.BrandId
            JOIN dbo.Colors clr ON c.ColorId = clr.ColorId
            WHERE c.CarId = @id;
            """;

        SqlCommand cmd = new(sql, con);
        cmd.Parameters.AddWithValue("@id", _carId);
        using SqlDataReader r = cmd.ExecuteReader();
        if (r.Read())
        {
            textBoxBrand.Text = r["BrandName"].ToString();
            textBoxModel.Text = r["ModelName"].ToString();
            textBoxArticle.Text = r["Article"].ToString();
            textBoxImage.Text = r["ImageFileName"].ToString();
            textBoxDescription.Text = r["Description"].ToString();
            numericPrice.Value = Convert.ToDecimal(r["Price"]);
            comboBoxColor.SelectedItem = r["ColorName"].ToString();
        }
    }

    private void buttonSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxArticle.Text) || comboBoxColor.SelectedItem == null)
        {
            MessageBox.Show("Заполните обязательные поля");
            return;
        }

        using SqlConnection con = new(ConnectionString);
        con.Open();

        string sql = """
            UPDATE c
            SET c.Article = @article,
                c.ImageFileName = @image,
                c.Description = @description,
                c.Price = @price,
                c.ColorId = clr.ColorId
            FROM dbo.Cars c
            JOIN dbo.Colors clr ON clr.ColorName = @color
            WHERE c.CarId = @id;
            """;

        SqlCommand cmd = new(sql, con);
        cmd.Parameters.AddWithValue("@article", textBoxArticle.Text.Trim());
        cmd.Parameters.AddWithValue("@image", textBoxImage.Text.Trim());
        cmd.Parameters.AddWithValue("@description", textBoxDescription.Text.Trim());
        cmd.Parameters.AddWithValue("@price", numericPrice.Value);
        cmd.Parameters.AddWithValue("@color", comboBoxColor.SelectedItem?.ToString() ?? "");
        cmd.Parameters.AddWithValue("@id", _carId);
        cmd.ExecuteNonQuery();

        DialogResult = DialogResult.OK;
    }
}
