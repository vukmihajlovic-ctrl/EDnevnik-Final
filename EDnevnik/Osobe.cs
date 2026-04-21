using System.Windows.Forms;

namespace EDnevnik
{
    public partial class Osobe : Form
    {
        public Osobe()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Osobe";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 600;
            this.Height = 400;
        }
    }
}