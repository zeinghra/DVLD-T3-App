using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void peopleToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frmManagePeople peopleform = new frmManagePeople();
            peopleform.ShowDialog();
        }
    }
}
