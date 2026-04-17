namespace AutoSalonCatalog.Forms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Label label2;
    private Label label3;
    private TextBox textBoxLogin;
    private TextBox textBoxPassword;
    private Button buttonLogin;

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
        textBoxLogin = new TextBox();
        textBoxPassword = new TextBox();
        buttonLogin = new Button();
        SuspendLayout();
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        label1.Location = new Point(65, 33);
        label1.Name = "label1";
        label1.Size = new Size(266, 37);
        label1.TabIndex = 0;
        label1.Text = "Каталог автосалона";
        label2.AutoSize = true;
        label2.Location = new Point(65, 107);
        label2.Name = "label2";
        label2.Size = new Size(49, 20);
        label2.TabIndex = 1;
        label2.Text = "Логин";
        label3.AutoSize = true;
        label3.Location = new Point(65, 174);
        label3.Name = "label3";
        label3.Size = new Size(62, 20);
        label3.TabIndex = 2;
        label3.Text = "Пароль";
        textBoxLogin.Location = new Point(65, 130);
        textBoxLogin.Name = "textBoxLogin";
        textBoxLogin.Size = new Size(266, 27);
        textBoxLogin.TabIndex = 3;
        textBoxPassword.Location = new Point(65, 197);
        textBoxPassword.Name = "textBoxPassword";
        textBoxPassword.PasswordChar = '*';
        textBoxPassword.Size = new Size(266, 27);
        textBoxPassword.TabIndex = 4;
        buttonLogin.Location = new Point(65, 252);
        buttonLogin.Name = "buttonLogin";
        buttonLogin.Size = new Size(266, 41);
        buttonLogin.TabIndex = 5;
        buttonLogin.Text = "Войти";
        buttonLogin.UseVisualStyleBackColor = true;
        buttonLogin.Click += buttonLogin_Click;
        ClientSize = new Size(400, 350);
        Controls.Add(buttonLogin);
        Controls.Add(textBoxPassword);
        Controls.Add(textBoxLogin);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторизация";
        ResumeLayout(false);
        PerformLayout();
    }
}
