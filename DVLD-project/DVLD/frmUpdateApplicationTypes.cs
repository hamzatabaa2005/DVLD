using Business_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmUpdateApplicationTypes : Form
    {
        public int ID=-1;
        clsApplicationTypes _ApplicationType=new clsApplicationTypes();
        public frmUpdateApplicationTypes(int ID )
        {
            InitializeComponent();
            this.ID = ID;

        }

        private void _LoadData()
        {
            _ApplicationType=clsApplicationTypes.Find(ID);

            lblID.Text = ID.ToString();
            txtTitle.Text = _ApplicationType.Title;
            txtFees.Text = _ApplicationType.Fees.ToString();

        }
        private void frmUpdateApplicationTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _ApplicationType.Title=txtTitle.Text;
            _ApplicationType.Fees =Convert.ToSingle( txtFees.Text);
            if(_ApplicationType.Update())
            {
                MessageBox.Show("Saved Successfuly");
            }
            else
            {
                MessageBox.Show("Save Faild");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
