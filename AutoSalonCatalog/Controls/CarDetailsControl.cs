using AutoSalonCatalog.Models;

namespace AutoSalonCatalog.Controls;

public partial class CarDetailsControl : UserControl
{
    public CarDetailsControl()
    {
        InitializeComponent();
    }

    public void DisplayCar(CarItem? car)
    {
        if (car is null)
        {
            lblTitle.Text = "Автомобиль не выбран";
            lblArticle.Text = "Артикул:";
            lblPrice.Text = "Цена:";
            lblColor.Text = "Цвет:";
            txtDescription.Text = string.Empty;
            pictureBox.Image = null;
            return;
        }

        lblTitle.Text = car.DisplayName;
        lblArticle.Text = $"Артикул: {car.Article}";
        lblPrice.Text = $"Цена: {car.Price:N0} руб.";
        lblColor.Text = $"Цвет: {car.ColorName}";
        txtDescription.Text = car.Description;

        var imagePath = Path.Combine(AppContext.BaseDirectory, "Images", car.ImageFileName);
        pictureBox.Image?.Dispose();
        pictureBox.Image = File.Exists(imagePath) ? Image.FromFile(imagePath) : null;
    }
}
