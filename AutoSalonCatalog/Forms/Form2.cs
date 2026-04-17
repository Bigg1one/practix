using AutoSalonCatalog.Controls;
using AutoSalonCatalog.Models;
using Microsoft.Data.SqlClient;

namespace AutoSalonCatalog.Forms;

public partial class Form2 : Form
{
    private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=AutoSalonCatalogDb;Trusted_Connection=True;TrustServerCertificate=True;";
    private readonly int _roleId;
    private readonly string _fio;
    private readonly List<CarItem> _cars = [];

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
        LoadColors();
        LoadCars();
    }

    private void ConfigureRights()
    {
        bool isAdmin = _roleId == 1;
        bool isManager = _roleId == 2;
        bool canFilterSort = isAdmin || isManager;

        comboBoxColor.Enabled = canFilterSort;
        comboBoxSort.Enabled = canFilterSort;
        buttonReset.Enabled = canFilterSort;

        buttonEdit.Visible = isAdmin;
        buttonDelete.Visible = isAdmin;
        buttonBack.Visible = canFilterSort;
    }

    private void LoadColors()
    {
        comboBoxColor.Items.Clear();
        comboBoxColor.Items.Add("Все");

        using SqlConnection con = new(ConnectionString);
        con.Open();
        SqlCommand cmd = new("SELECT ColorName FROM dbo.Colors ORDER BY ColorName", con);
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            comboBoxColor.Items.Add(r["ColorName"].ToString() ?? "");
        }
        comboBoxColor.SelectedIndex = 0;

        comboBoxSort.Items.Clear();
        comboBoxSort.Items.Add("По умолчанию");
        comboBoxSort.Items.Add("Цена по возрастанию");
        comboBoxSort.Items.Add("Цена по убыванию");
        comboBoxSort.SelectedIndex = 0;
    }

    private void LoadCars()
    {
        _cars.Clear();
        dataGridView1.DataSource = null;

        try
        {
            using SqlConnection con = new(ConnectionString);
            con.Open();

            string sql = """
                SELECT c.CarId, c.Article, b.BrandName, m.ModelName, c.ImageFileName, c.Description, c.Price, clr.ColorName
                FROM dbo.Cars c
                JOIN dbo.CarModels m ON c.ModelId = m.ModelId
                JOIN dbo.Brands b ON m.BrandId = b.BrandId
                JOIN dbo.Colors clr ON c.ColorId = clr.ColorId
                WHERE (b.BrandName LIKE @search OR m.ModelName LIKE @search OR c.Article LIKE @search)
                """;

            if (comboBoxColor.Enabled && comboBoxColor.SelectedItem?.ToString() != "Все")
            {
                sql += " AND clr.ColorName = @color";
            }

            if (comboBoxSort.Enabled && comboBoxSort.SelectedIndex == 1)
            {
                sql += " ORDER BY c.Price ASC";
            }
            else if (comboBoxSort.Enabled && comboBoxSort.SelectedIndex == 2)
            {
                sql += " ORDER BY c.Price DESC";
            }
            else
            {
                sql += " ORDER BY c.CarId";
            }

            SqlCommand cmd = new(sql, con);
            cmd.Parameters.AddWithValue("@search", "%" + textBoxSearch.Text.Trim() + "%");
            if (comboBoxColor.Enabled && comboBoxColor.SelectedItem?.ToString() != "Все")
            {
                cmd.Parameters.AddWithValue("@color", comboBoxColor.SelectedItem?.ToString() ?? "");
            }

            using SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                _cars.Add(new CarItem
                {
                    CarId = Convert.ToInt32(r["CarId"]),
                    Article = r["Article"].ToString() ?? "",
                    BrandName = r["BrandName"].ToString() ?? "",
                    ModelName = r["ModelName"].ToString() ?? "",
                    ImageFileName = r["ImageFileName"].ToString() ?? "",
                    Description = r["Description"].ToString() ?? "",
                    Price = Convert.ToDecimal(r["Price"]),
                    ColorName = r["ColorName"].ToString() ?? ""
                });
            }

            dataGridView1.DataSource = _cars.Select(x => new
            {
                x.CarId,
                Артикул = x.Article,
                Марка = x.BrandName,
                Модель = x.ModelName,
                Цена = x.Price,
                Цвет = x.ColorName
            }).ToList();

            if (dataGridView1.Columns["CarId"] != null)
            {
                dataGridView1.Columns["CarId"]!.Visible = false;
            }

            ShowSelectedCar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void ShowSelectedCar()
    {
        if (dataGridView1.CurrentRow?.Cells["CarId"].Value == null)
        {
            carDetailsControl1.DisplayCar(null);
            return;
        }

        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CarId"].Value);
        carDetailsControl1.DisplayCar(_cars.FirstOrDefault(x => x.CarId == id));
    }

    private void textBoxSearch_TextChanged(object sender, EventArgs e) => LoadCars();

    private void comboBoxColor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBoxColor.Enabled) LoadCars();
    }

    private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBoxSort.Enabled) LoadCars();
    }

    private void dataGridView1_SelectionChanged(object sender, EventArgs e) => ShowSelectedCar();

    private void buttonReset_Click(object sender, EventArgs e)
    {
        textBoxSearch.Clear();
        comboBoxColor.SelectedIndex = 0;
        comboBoxSort.SelectedIndex = 0;
        LoadCars();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        Form1 f = new();
        f.Show();
        Close();
    }

    private void buttonEdit_Click(object sender, EventArgs e)
    {
        if (dataGridView1.CurrentRow?.Cells["CarId"].Value == null) return;
        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CarId"].Value);

        Form3 f = new(id);
        if (f.ShowDialog() == DialogResult.OK)
        {
            LoadCars();
        }
    }

    private void buttonDelete_Click(object sender, EventArgs e)
    {
        if (dataGridView1.CurrentRow?.Cells["CarId"].Value == null) return;
        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CarId"].Value);

        if (MessageBox.Show("Удалить товар?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            using SqlConnection con = new(ConnectionString);
            con.Open();
            SqlCommand cmd = new("DELETE FROM dbo.Cars WHERE CarId = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            LoadCars();
        }
    }
}
