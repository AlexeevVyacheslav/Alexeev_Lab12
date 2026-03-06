using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Alexeev_Lab12.ADO.NET;

namespace Alexeev_Lab12
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormDirector_Load(object sender, EventArgs e)
        {
         

        }
    }
}
