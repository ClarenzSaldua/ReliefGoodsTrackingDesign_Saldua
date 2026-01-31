using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReliefGoodsTrackingDesign_Saldua
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

     

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvReliefGoods.Rows.Add("Sack of Rice");
            dgvReliefGoods.Rows.Add("Box of Noodles");
            dgvReliefGoods.Rows.Add("Box of Sardines");
            dgvReliefGoods.Rows.Add("Box of ");

        }

        private void dgvReliefGoods_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}

