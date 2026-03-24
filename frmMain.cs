using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingProba
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        static frmMain _obj;

        public static frmMain Instance
        {
            get { if (_obj == null) { _obj = new frmMain(); } return _obj; }

        }
        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        public void AddControls(Form f)
        {
            centarpanel.Controls.Clear();
            f.Dock = DockStyle.Fill;
            f.TopLevel = false;
            centarpanel.Controls.Add(f);
            f.Show();
        }

        private void guna2TileButton2_Click(object sender, EventArgs e)
        {
            AddControls(new VidiParkingMesta());
        }

        private void guna2TileButton3_Click(object sender, EventArgs e)
        {
            AddControls(new Form2());
        }

        private void guna2TileButton4_Click(object sender, EventArgs e)
        {
            AddControls(new VidiCenu());
        }

        private void guna2TileButton5_Click(object sender, EventArgs e)
        {
            AddControls(new VidiRacune());
        }

        private void guna2TileButton1_Click(object sender, EventArgs e)
        {
            AddControls(new FormAdmin());
        }
    }
}
