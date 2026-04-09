namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private List<UserControl> pages = new List<UserControl>();
        private int currentIndex = 0;
        public Form1()
        {
            InitializeComponent();

            pages.Add(new Page1 { Dock = DockStyle.Fill });
            pages.Add(new Page2 { Dock = DockStyle.Fill });

            ShowCurrentPage();
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            btnBack = new Button();
            btnNext = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(12, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(740, 380);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnBack);
            panel2.Controls.Add(btnNext);
            panel2.Location = new Point(12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(740, 52);
            panel2.TabIndex = 1;
            // 
            // btnBack
            // 
            btnBack.AutoSize = true;
            btnBack.Location = new Point(3, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(110, 30);
            btnBack.TabIndex = 0;
            btnBack.Text = "Предедыщая";
            btnBack.Click += btnBack_Click;
            // 
            // btnNext
            // 
            btnNext.AutoSize = true;
            btnNext.Location = new Point(638, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(99, 30);
            btnNext.TabIndex = 0;
            btnNext.Text = "Следующая";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(764, 462);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        private void ShowCurrentPage()
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(pages[currentIndex]);

            btnBack.Visible = currentIndex > 0;
            btnNext.Visible = currentIndex < pages.Count - 1;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < pages.Count - 1)
            {
                currentIndex++;
                ShowCurrentPage();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowCurrentPage();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
