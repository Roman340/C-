namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        private int dx = 5;
        private int dy = 5;
        private System.Windows.Forms.Timer moveTimer;

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;

            moveTimer = new System.Windows.Forms.Timer();
            moveTimer.Interval = 1;
            moveTimer.Tick += MoveTimer_Tick;
            moveTimer.Start();

            label1.AutoSize = false;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Size = new Size(400, 120);

            this.Shown += (s, e) => moveTimer.Start();
        }

        private void MoveTimer_Tick(object sender, EventArgs e)
        {
            int newX = label1.Location.X + dx;
            int newY = label1.Location.Y + dy;

            if (newX <= 0 || newX + label1.Width >= this.ClientSize.Width)
            {
                dx = -dx;
            }

            if (newY <= 0 || newY + label1.Height >= this.ClientSize.Height)
            {
                dy = -dy;
            }

            label1.Location = new Point(newX, newY);

            string currentTime = DateTime.Now.ToString("HH:mm:ss") + "\r\n" + DateTime.Now.ToString("dd.MM.yyyy");
            if (label1.Text != currentTime)
            {
                label1.Text = currentTime;
            }
        }
    }
}
