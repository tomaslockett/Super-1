using System;
using System.Windows.Forms;

namespace View
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        public string Texto
        {
            get => textBox1.Text;
            set => textBox1.Text = value;
        }

        public bool Validar()
        {
            return int.TryParse(textBox1.Text, out int n) && n > 0;
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
