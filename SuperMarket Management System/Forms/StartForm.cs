using SuperMarket_Management_System.Forms;

namespace SuperMarket_Management_System
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }
        int startpoint = 0;
        private void start_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //counter for the progress bar
            startpoint++;
            progressBar1.Value = startpoint;
            if (progressBar1.Value == 100)
            {
                 progressBar1.Value = 0;
                timer1.Stop();
                Login login = new Login();
                this.Hide();
                login.Show();
            }
        }
    }
}
