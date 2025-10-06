using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace InvoiceTotal
{
    public partial class frmSalesTax : Form
    {
        public frmSalesTax()
        {
            InitializeComponent();
            
        }

        public bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += IsPresent(txtTaxPct.Text, "Tax Perecentage");
            errorMessage += IsDecimal(txtTaxPct.Text, "Tax Percentage");
            errorMessage += IsWithinRange(txtTaxPct.Text, "Tax Percentage", 0, 100);

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        public string IsPresent(string value, string name)
        {
            string msg = "";
            if (value == "")
            {
                msg = $"{name} is a required field.\n";
            }
            return msg;
        }

        public string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = $"{name} must be a valid decimal value.\n";
            }
            return msg;
        }

        public string IsWithinRange(string value, string name, decimal min,
        decimal max)
        {
            string msg = "";
            if (Decimal.TryParse(value, out decimal number))
            {
                if (number < min || number > max)
                {
                    msg = $"{name} must be between {min} and {max}.\n";
                }
            }
            return msg;
        }

        private void btnOK_Click(object sender, EventArgs e)
        { 
            if (!IsValidData())
            {
                return;
            }   
            string salesTaxString = txtTaxPct.Text;
            decimal salesTax = Convert.ToDecimal(salesTaxString);
            decimal msg = salesTax;
            Tag = msg;

            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
