using FlowerBoutique.Controls;

namespace FlowerBoutique;

partial class Form2
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Label labelUser;
    private Label label2;
    private TextBox textBoxSearch;
    private ComboBox comboBoxSort;
    private DataGridView dataGridView1;
    private Button buttonReset;
    private Button buttonBack;
    private Button buttonEdit;
    private Button buttonDelete;
    private ProductDetailsControl productDetailsControl1;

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
        labelUser = new Label();
        label2 = new Label();
        textBoxSearch = new TextBox();
        comboBoxSort = new ComboBox();
        dataGridView1 = new DataGridView();
        buttonReset = new Button();
        buttonBack = new Button();
        buttonEdit = new Button();
        buttonDelete = new Button();
        productDetailsControl1 = new ProductDetailsControl();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        SuspendLayout();
        label1.AutoSize = true;
        label1.Location = new Point(20, 20);
        label1.Text = "Пользователь:";
        labelUser.AutoSize = true;
        labelUser.Location = new Point(132, 20);
        labelUser.Text = "ФИО";
        label2.AutoSize = true;
        label2.Location = new Point(20, 56);
        label2.Text = "Поиск";
        textBoxSearch.Location = new Point(20, 79);
        textBoxSearch.Size = new Size(280, 27);
        textBoxSearch.TextChanged += textBoxSearch_TextChanged;
        comboBoxSort.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSort.Location = new Point(316, 78);
        comboBoxSort.Size = new Size(240, 28);
        comboBoxSort.Items.AddRange(["По умолчанию", "Цена по возрастанию", "Цена по убыванию"]);
        comboBoxSort.SelectedIndex = 0;
        comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
        buttonReset.Location = new Point(572, 77);
        buttonReset.Size = new Size(120, 30);
        buttonReset.Text = "Сброс";
        buttonReset.UseVisualStyleBackColor = true;
        buttonReset.Click += buttonReset_Click;
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Location = new Point(20, 125);
        dataGridView1.MultiSelect = false;
        dataGridView1.ReadOnly = true;
        dataGridView1.RowHeadersVisible = false;
        dataGridView1.RowTemplate.Height = 29;
        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new Size(672, 430);
        dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        buttonEdit.Location = new Point(715, 125);
        buttonEdit.Size = new Size(330, 34);
        buttonEdit.Text = "Редактировать";
        buttonEdit.UseVisualStyleBackColor = true;
        buttonEdit.Click += buttonEdit_Click;
        buttonDelete.Location = new Point(715, 168);
        buttonDelete.Size = new Size(330, 34);
        buttonDelete.Text = "Удалить";
        buttonDelete.UseVisualStyleBackColor = true;
        buttonDelete.Click += buttonDelete_Click;
        buttonBack.Location = new Point(715, 521);
        buttonBack.Size = new Size(330, 34);
        buttonBack.Text = "Вернуться к авторизации";
        buttonBack.UseVisualStyleBackColor = true;
        buttonBack.Click += buttonBack_Click;
        productDetailsControl1.Location = new Point(715, 220);
        productDetailsControl1.Size = new Size(357, 495);
        ClientSize = new Size(1100, 740);
        Controls.Add(productDetailsControl1);
        Controls.Add(buttonBack);
        Controls.Add(buttonDelete);
        Controls.Add(buttonEdit);
        Controls.Add(dataGridView1);
        Controls.Add(buttonReset);
        Controls.Add(comboBoxSort);
        Controls.Add(textBoxSearch);
        Controls.Add(label2);
        Controls.Add(labelUser);
        Controls.Add(label1);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Каталог товаров";
        Load += Form2_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
