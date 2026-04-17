using FlowerBoutique.Controls;
using FlowerBoutique.Models;
using Microsoft.Data.SqlClient;

namespace FlowerBoutique;

public partial class Form2 : Form
{
    private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=FlowerBoutiqueDb;Trusted_Connection=True;TrustServerCertificate=True;";
    private readonly int _roleId;
    private readonly string _fio;
    private readonly List<ProductItem> _products = [];

    public Form2(int roleId, string fio)
    {
        InitializeComponent();
        _roleId = roleId;
        _fio = fio;
    }

    private void Form2_Load(object sender, EventArgs e)
    {
        labelUser.Text = _fio;
        ConfigureRights();
        LoadProducts();
    }

    private void ConfigureRights()
    {
        bool isAdmin = _roleId == 1;
        bool isManager = _roleId == 2;
        bool canFilterSort = isAdmin || isManager;

        comboBoxSort.Enabled = canFilterSort;
        buttonReset.Enabled = canFilterSort;
        buttonBack.Visible = canFilterSort;
        buttonEdit.Visible = isAdmin;
        buttonDelete.Visible = isAdmin;
    }

    private void LoadProducts()
    {
        _products.Clear();
        dataGridView1.DataSource = null;

        try
        {
            using SqlConnection con = new(ConnectionString);
            con.Open();

            string sql = """
                SELECT p.ProductId, p.ProductName, p.ImageFileName, p.Description, p.Price
                FROM dbo.Products p
                WHERE p.ProductName LIKE @search OR p.Description LIKE @search
                """;

            if (comboBoxSort.Enabled && comboBoxSort.SelectedIndex == 1)
            {
                sql += " ORDER BY p.Price ASC";
            }
            else if (comboBoxSort.Enabled && comboBoxSort.SelectedIndex == 2)
            {
                sql += " ORDER BY p.Price DESC";
            }
            else
            {
                sql += " ORDER BY p.ProductId";
            }

            SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@search", "%" + textBoxSearch.Text.Trim() + "%");

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                _products.Add(new ProductItem
                {
                    ProductId = Convert.ToInt32(r["ProductId"]),
                    ProductName = r["ProductName"].ToString() ?? "",
                    ImageFileName = r["ImageFileName"].ToString() ?? "",
                    Description = r["Description"].ToString() ?? "",
                    Price = Convert.ToDecimal(r["Price"])
                });
            }

            dataGridView1.DataSource = _products.Select(x => new
            {
                x.ProductId,
                Товар = x.ProductName,
                Цена = x.Price
            }).ToList();

            if (dataGridView1.Columns["ProductId"] != null)
            {
                dataGridView1.Columns["ProductId"]!.Visible = false;
            }

            ShowSelectedProduct();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void ShowSelectedProduct()
    {
        if (dataGridView1.CurrentRow?.Cells["ProductId"].Value == null)
        {
            productDetailsControl1.DisplayProduct(null);
            return;
        }

        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ProductId"].Value);
        productDetailsControl1.DisplayProduct(_products.FirstOrDefault(x => x.ProductId == id));
    }

    private void textBoxSearch_TextChanged(object sender, EventArgs e) => LoadProducts();

    private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBoxSort.Enabled) LoadProducts();
    }

    private void dataGridView1_SelectionChanged(object sender, EventArgs e) => ShowSelectedProduct();

    private void buttonReset_Click(object sender, EventArgs e)
    {
        textBoxSearch.Clear();
        comboBoxSort.SelectedIndex = 0;
        LoadProducts();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        Form1 f = new();
        f.Show();
        Close();
    }

    private void buttonEdit_Click(object sender, EventArgs e)
    {
        if (dataGridView1.CurrentRow?.Cells["ProductId"].Value == null) return;
        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ProductId"].Value);

        Form3 f = new(id);
        if (f.ShowDialog() == DialogResult.OK)
        {
            LoadProducts();
        }
    }

    private void buttonDelete_Click(object sender, EventArgs e)
    {
        if (dataGridView1.CurrentRow?.Cells["ProductId"].Value == null) return;
        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ProductId"].Value);

        if (MessageBox.Show("Удалить товар?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            using SqlConnection con = new(ConnectionString);
            con.Open();
            SqlCommand cmd = new("DELETE FROM dbo.Products WHERE ProductId = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            LoadProducts();
        }
    }
}
