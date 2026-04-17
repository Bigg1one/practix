using AutoSalonCatalog.Controls;

namespace AutoSalonCatalog.Forms;

partial class Form2
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Label labelUser;
    private TextBox textBoxSearch;
    private Label label2;
    private ComboBox comboBoxColor;
    private ComboBox comboBoxSort;
    private DataGridView dataGridView1;
    private Button buttonReset;
    private Button buttonBack;
    private Button buttonEdit;
    private Button buttonDelete;
    private CarDetailsControl carDetailsControl1;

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
        textBoxSearch = new TextBox();
        label2 = new Label();
        comboBoxColor = new ComboBox();
        comboBoxSort = new ComboBox();
        dataGridView1 = new DataGridView();
        buttonReset = new Button();
        buttonBack = new Button();
        buttonEdit = new Button();
        buttonDelete = new Button();
        carDetailsControl1 = new CarDetailsControl();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        SuspendLayout();
        label1.AutoSize = true;
        label1.Location = new Point(20, 18);
        label1.Name = "label1";
        label1.Size = new Size(106, 20);
        label1.Text = "Пользователь:";
        labelUser.AutoSize = true;
        labelUser.Location = new Point(132, 18);
        labelUser.Name = "labelUser";
        labelUser.Size = new Size(57, 20);
        labelUser.Text = "ФИО";
        label2.AutoSize = true;
        label2.Location = new Point(20, 55);
        label2.Name = "label2";
        label2.Size = new Size(45, 20);
        label2.Text = "Поиск";
        textBoxSearch.Location = new Point(20, 78);
        textBoxSearch.Name = "textBoxSearch";
        textBoxSearch.Size = new Size(250, 27);
        textBoxSearch.TextChanged += textBoxSearch_TextChanged;
        comboBoxColor.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxColor.Location = new Point(285, 77);
        comboBoxColor.Name = "comboBoxColor";
        comboBoxColor.Size = new Size(160, 28);
        comboBoxColor.SelectedIndexChanged += comboBoxColor_SelectedIndexChanged;
        comboBoxSort.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSort.Location = new Point(460, 77);
        comboBoxSort.Name = "comboBoxSort";
        comboBoxSort.Size = new Size(200, 28);
        comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
        buttonReset.Location = new Point(675, 76);
        buttonReset.Name = "buttonReset";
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
        dataGridView1.Name = "dataGridView1";
        dataGridView1.ReadOnly = true;
        dataGridView1.RowHeadersVisible = false;
        dataGridView1.RowTemplate.Height = 29;
        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new Size(775, 420);
        dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        buttonEdit.Location = new Point(820, 125);
        buttonEdit.Name = "buttonEdit";
        buttonEdit.Size = new Size(300, 34);
        buttonEdit.Text = "Редактировать";
        buttonEdit.UseVisualStyleBackColor = true;
        buttonEdit.Click += buttonEdit_Click;
        buttonDelete.Location = new Point(820, 170);
        buttonDelete.Name = "buttonDelete";
        buttonDelete.Size = new Size(300, 34);
        buttonDelete.Text = "Удалить";
        buttonDelete.UseVisualStyleBackColor = true;
        buttonDelete.Click += buttonDelete_Click;
        buttonBack.Location = new Point(820, 511);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(300, 34);
        buttonBack.Text = "Вернуться к авторизации";
        buttonBack.UseVisualStyleBackColor = true;
        buttonBack.Click += buttonBack_Click;
        carDetailsControl1.Location = new Point(820, 222);
        carDetailsControl1.Name = "carDetailsControl1";
        carDetailsControl1.Size = new Size(357, 513);
        ClientSize = new Size(1200, 760);
        Controls.Add(carDetailsControl1);
        Controls.Add(buttonBack);
        Controls.Add(buttonDelete);
        Controls.Add(buttonEdit);
        Controls.Add(dataGridView1);
        Controls.Add(buttonReset);
        Controls.Add(comboBoxSort);
        Controls.Add(comboBoxColor);
        Controls.Add(label2);
        Controls.Add(textBoxSearch);
        Controls.Add(labelUser);
        Controls.Add(label1);
        Name = "Form2";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Каталог";
        Load += Form2_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
