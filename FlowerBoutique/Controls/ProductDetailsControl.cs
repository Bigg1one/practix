using FlowerBoutique.Models;

namespace FlowerBoutique.Controls;

public partial class ProductDetailsControl : UserControl
{
    public ProductDetailsControl()
    {
        InitializeComponent();
    }

    public void DisplayProduct(ProductItem? item)
    {
        if (item is null)
        {
            labelTitle.Text = "Товар не выбран";
            labelPrice.Text = "Цена:";
            textBoxDescription.Text = string.Empty;
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;
            return;
        }

        labelTitle.Text = item.ProductName;
        labelPrice.Text = $"Цена: {item.Price:N0} руб.";
        textBoxDescription.Text = item.Description;

        string imagePath = Path.Combine(AppContext.BaseDirectory, "Images", item.ImageFileName);
        pictureBox1.Image?.Dispose();
        pictureBox1.Image = File.Exists(imagePath) ? Image.FromFile(imagePath) : null;
    }
}
