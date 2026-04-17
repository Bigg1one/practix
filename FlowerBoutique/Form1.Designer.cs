namespace FlowerBoutique;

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
        label1.Location = new Point(53, 31);
        label1.Size = new Size(289, 37);
        label1.Text = "AMARYLLIS BOUTIQUE";
        label2.AutoSize = true;
        label2.Location = new Point(53, 101);
        label2.Size = new Size(49, 20);
        label2.Text = "Логин";
        label3.AutoSize = true;
        label3.Location = new Point(53, 167);
        label3.Size = new Size(62, 20);
        label3.Text = "Пароль";
        textBoxLogin.Location = new Point(53, 124);
        textBoxLogin.Size = new Size(300, 27);
        textBoxPassword.Location = new Point(53, 190);
        textBoxPassword.PasswordChar = '*';
        textBoxPassword.Size = new Size(300, 27);
        buttonLogin.Location = new Point(53, 244);
        buttonLogin.Size = new Size(300, 42);
        buttonLogin.Text = "Войти";
        buttonLogin.UseVisualStyleBackColor = true;
        buttonLogin.Click += buttonLogin_Click;
        ClientSize = new Size(410, 340);
        Controls.Add(buttonLogin);
        Controls.Add(textBoxPassword);
        Controls.Add(textBoxLogin);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторизация";
        ResumeLayout(false);
        PerformLayout();
    }
}
