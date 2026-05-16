namespace Matala4Csharp2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void addAnimalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddForm f = new AddForm();
            f.ShowDialog();
        }

        private void viewSystemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewForm f = new ViewForm();
            f.MdiParent = this;
            f.Show();
        }
    }
}
