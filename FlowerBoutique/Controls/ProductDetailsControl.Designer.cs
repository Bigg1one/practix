namespace FlowerBoutique.Controls;

partial class ProductDetailsControl
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox pictureBox1;
    private Label labelTitle;
    private Label labelPrice;
    private TextBox textBoxDescription;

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
        pictureBox1 = new PictureBox();
        labelTitle = new Label();
        labelPrice = new Label();
        textBoxDescription = new TextBox();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        pictureBox1.Location = new Point(18, 18);
        pictureBox1.Size = new Size(320, 220);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        labelTitle.AutoSize = true;
        labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelTitle.Location = new Point(18, 253);
        labelTitle.Size = new Size(62, 28);
        labelTitle.Text = "Товар";
        labelPrice.AutoSize = true;
        labelPrice.Location = new Point(18, 292);
        labelPrice.Size = new Size(47, 20);
        labelPrice.Text = "Цена:";
        textBoxDescription.Location = new Point(18, 325);
        textBoxDescription.Multiline = true;
        textBoxDescription.ReadOnly = true;
        textBoxDescription.ScrollBars = ScrollBars.Vertical;
        textBoxDescription.Size = new Size(320, 150);
        Controls.Add(textBoxDescription);
        Controls.Add(labelPrice);
        Controls.Add(labelTitle);
        Controls.Add(pictureBox1);
        Name = "ProductDetailsControl";
        Size = new Size(357, 495);
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
