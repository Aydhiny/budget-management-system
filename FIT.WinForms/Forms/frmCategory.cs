using BUDGET.Data;
using FIT.Data;
using FIT.Infrastructure;
using FIT.WinForms.Helpers;
using System;
using System.Windows.Forms;

namespace BUDGET.WinForms.Forms
{
    public partial class frmCategory : Form
    {
        private readonly BUDGETDbContext _db = new BUDGETDbContext();

        public frmCategory()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void btnExpense_Click(object sender, EventArgs e)
        {
            if (IsValid())
            {
                if (int.TryParse(txtBudget.Text, out int budgetAmount))
                {
                    var newCategory = new BudgetCategory()
                    {
                        CategoryName = txtName.Text,
                        BudgetAmount = budgetAmount
                    };

                    _db.BudgetCategories.Add(newCategory);
                    _db.SaveChanges();
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Invalid budget amount. Please enter a valid integer value.", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool IsValid()
        {
            return Validator.CheckInput(txtName, err, Keys.RequiredValue)
                && Validator.CheckInput(txtBudget, err, Keys.RequiredValue);
        }

        private void txtBudget_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
