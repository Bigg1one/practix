namespace AutoSalonCatalog.Controls;

partial class CarDetailsControl
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox pictureBox;
    private Label lblTitle;
    private Label lblArticle;
    private Label lblPrice;
    private Label lblColor;
    private TextBox txtDescription;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pictureBox = new PictureBox();
        lblTitle = new Label();
        lblArticle = new Label();
        lblPrice = new Label();
        lblColor = new Label();
        txtDescription = new TextBox();
        ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
        SuspendLayout();
        pictureBox.Location = new Point(18, 18);
        pictureBox.Name = "pictureBox";
        pictureBox.Size = new Size(320, 190);
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.Location = new Point(18, 222);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(154, 30);
        lblTitle.Text = "Автомобиль";
        lblArticle.AutoSize = true;
        lblArticle.Location = new Point(18, 267);
        lblArticle.Name = "lblArticle";
        lblArticle.Size = new Size(65, 20);
        lblArticle.Text = "Артикул:";
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(18, 298);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(47, 20);
        lblPrice.Text = "Цена:";
        lblColor.AutoSize = true;
        lblColor.Location = new Point(18, 329);
        lblColor.Name = "lblColor";
        lblColor.Size = new Size(42, 20);
        lblColor.Text = "Цвет:";
        txtDescription.Location = new Point(18, 363);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ReadOnly = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(320, 130);
        Controls.Add(txtDescription);
        Controls.Add(lblColor);
        Controls.Add(lblPrice);
        Controls.Add(lblArticle);
        Controls.Add(lblTitle);
        Controls.Add(pictureBox);
        Name = "CarDetailsControl";
        Size = new Size(357, 513);
        ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
