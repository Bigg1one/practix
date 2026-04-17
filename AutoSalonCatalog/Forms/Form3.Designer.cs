namespace AutoSalonCatalog.Forms;

partial class Form3
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label6;
    private Label label7;
    private TextBox textBoxBrand;
    private TextBox textBoxModel;
    private TextBox textBoxArticle;
    private TextBox textBoxImage;
    private TextBox textBoxDescription;
    private ComboBox comboBoxColor;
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
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        textBoxBrand = new TextBox();
        textBoxModel = new TextBox();
        textBoxArticle = new TextBox();
        textBoxImage = new TextBox();
        textBoxDescription = new TextBox();
        comboBoxColor = new ComboBox();
        numericPrice = new NumericUpDown();
        buttonSave = new Button();
        ((System.ComponentModel.ISupportInitialize)numericPrice).BeginInit();
        SuspendLayout();
        label1.AutoSize = true;
        label1.Location = new Point(24, 20);
        label1.Text = "Марка";
        textBoxBrand.Location = new Point(24, 43);
        textBoxBrand.ReadOnly = true;
        textBoxBrand.Size = new Size(220, 27);
        label2.AutoSize = true;
        label2.Location = new Point(264, 20);
        label2.Text = "Модель";
        textBoxModel.Location = new Point(264, 43);
        textBoxModel.ReadOnly = true;
        textBoxModel.Size = new Size(220, 27);
        label3.AutoSize = true;
        label3.Location = new Point(24, 85);
        label3.Text = "Артикул";
        textBoxArticle.Location = new Point(24, 108);
        textBoxArticle.Size = new Size(220, 27);
        label4.AutoSize = true;
        label4.Location = new Point(264, 85);
        label4.Text = "Файл фото";
        textBoxImage.Location = new Point(264, 108);
        textBoxImage.Size = new Size(220, 27);
        label5.AutoSize = true;
        label5.Location = new Point(24, 150);
        label5.Text = "Цена";
        numericPrice.Location = new Point(24, 173);
        numericPrice.Maximum = 100000000;
        numericPrice.Size = new Size(220, 27);
        label6.AutoSize = true;
        label6.Location = new Point(264, 150);
        label6.Text = "Цвет";
        comboBoxColor.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxColor.Location = new Point(264, 172);
        comboBoxColor.Size = new Size(220, 28);
        label7.AutoSize = true;
        label7.Location = new Point(24, 216);
        label7.Text = "Описание";
        textBoxDescription.Location = new Point(24, 239);
        textBoxDescription.Multiline = true;
        textBoxDescription.ScrollBars = ScrollBars.Vertical;
        textBoxDescription.Size = new Size(460, 130);
        buttonSave.Location = new Point(24, 387);
        buttonSave.Size = new Size(460, 37);
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += buttonSave_Click;
        ClientSize = new Size(512, 450);
        Controls.Add(buttonSave);
        Controls.Add(textBoxDescription);
        Controls.Add(label7);
        Controls.Add(comboBoxColor);
        Controls.Add(label6);
        Controls.Add(numericPrice);
        Controls.Add(label5);
        Controls.Add(textBoxImage);
        Controls.Add(label4);
        Controls.Add(textBoxArticle);
        Controls.Add(label3);
        Controls.Add(textBoxModel);
        Controls.Add(label2);
        Controls.Add(textBoxBrand);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form3";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Редактирование товара";
        Load += Form3_Load;
        ((System.ComponentModel.ISupportInitialize)numericPrice).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
