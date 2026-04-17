namespace FlowerBoutique;

partial class Form3
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private TextBox textBoxName;
    private TextBox textBoxImage;
    private TextBox textBoxDescription;
    private NumericUpDown numericPrice;
    private Button buttonSave;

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
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        textBoxName = new TextBox();
        textBoxImage = new TextBox();
        textBoxDescription = new TextBox();
        numericPrice = new NumericUpDown();
        buttonSave = new Button();
        ((System.ComponentModel.ISupportInitialize)numericPrice).BeginInit();
        SuspendLayout();
        label1.AutoSize = true;
        label1.Location = new Point(24, 20);
        label1.Text = "Товар";
        textBoxName.Location = new Point(24, 43);
        textBoxName.Size = new Size(420, 27);
        label2.AutoSize = true;
        label2.Location = new Point(24, 84);
        label2.Text = "Файл фото";
        textBoxImage.Location = new Point(24, 107);
        textBoxImage.Size = new Size(420, 27);
        label3.AutoSize = true;
        label3.Location = new Point(24, 148);
        label3.Text = "Цена";
        numericPrice.Location = new Point(24, 171);
        numericPrice.Maximum = 100000000;
        numericPrice.Size = new Size(420, 27);
        label4.AutoSize = true;
        label4.Location = new Point(24, 213);
        label4.Text = "Описание";
        textBoxDescription.Location = new Point(24, 236);
        textBoxDescription.Multiline = true;
        textBoxDescription.ScrollBars = ScrollBars.Vertical;
        textBoxDescription.Size = new Size(420, 130);
        buttonSave.Location = new Point(24, 383);
        buttonSave.Size = new Size(420, 36);
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += buttonSave_Click;
        ClientSize = new Size(470, 446);
        Controls.Add(buttonSave);
        Controls.Add(textBoxDescription);
        Controls.Add(label4);
        Controls.Add(numericPrice);
        Controls.Add(label3);
        Controls.Add(textBoxImage);
        Controls.Add(label2);
        Controls.Add(textBoxName);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Редактирование товара";
        Load += Form3_Load;
        ((System.ComponentModel.ISupportInitialize)numericPrice).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
