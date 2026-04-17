using Microsoft.Data.SqlClient;

namespace FlowerBoutique;

public partial class Form3 : Form
{
    private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=FlowerBoutiqueDb;Trusted_Connection=True;TrustServerCertificate=True;";
    private readonly int _productId;

    public Form3(int productId)
    {
        InitializeComponent();
        _productId = productId;
    }

    private void Form3_Load(object sender, EventArgs e)
    {
        using SqlConnection con = new(ConnectionString);
        con.Open();

        SqlCommand cmd = new("SELECT ProductName, ImageFileName, Description, Price FROM dbo.Products WHERE ProductId = @id", con);
        cmd.Parameters.AddWithValue("@id", _productId);
        using SqlDataReader r = cmd.ExecuteReader();
        if (r.Read())
        {
            textBoxName.Text = r["ProductName"].ToString();
            textBoxImage.Text = r["ImageFileName"].ToString();
            textBoxDescription.Text = r["Description"].ToString();
            numericPrice.Value = Convert.ToDecimal(r["Price"]);
        }
    }

    private void buttonSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxName.Text))
        {
            MessageBox.Show("Введите название товара");
            return;
        }

        using SqlConnection con = new(ConnectionString);
        con.Open();

        SqlCommand cmd = new(
            "UPDATE dbo.Products SET ProductName = @name, ImageFileName = @img, Description = @desc, Price = @price WHERE ProductId = @id",
            con);

        cmd.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
        cmd.Parameters.AddWithValue("@img", textBoxImage.Text.Trim());
        cmd.Parameters.AddWithValue("@desc", textBoxDescription.Text.Trim());
        cmd.Parameters.AddWithValue("@price", numericPrice.Value);
        cmd.Parameters.AddWithValue("@id", _productId);
        cmd.ExecuteNonQuery();

        DialogResult = DialogResult.OK;
    }
}
