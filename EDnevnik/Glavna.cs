using System.Drawing;
using System.Windows.Forms;

namespace EDnevnik
{
    public class Glavna : Form
    {
        public Glavna()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Glavna";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(800, 600);
        }
    }
}
