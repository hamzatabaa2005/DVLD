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
    public partial class frmUpdateTestTypes : Form
    {
        public int ID = -1;

        clsTestType _TestTypes = null;
        public frmUpdateTestTypes(int ID )
        {
            InitializeComponent();
            this.ID = ID;
        }


        private void _LoadData()
        {
            _TestTypes = clsTestType.Find(ID);

            lblID.Text = ID.ToString();
            txtTitle.Text = _TestTypes.Title;
            txtDescription.Text = _TestTypes.Description;
            txtFees.Text = _TestTypes.Fees.ToString();

        }
        private void frmUpdateTestTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _TestTypes.Title = txtTitle.Text;
            _TestTypes.Description = txtDescription.Text;
            _TestTypes.Fees = Convert.ToSingle(txtFees.Text);
            if (_TestTypes.Update())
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
