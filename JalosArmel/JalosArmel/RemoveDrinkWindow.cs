using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JalosArmel
{

    public partial class RemoveDrinkWindow : Form
    {
        ProductWindow productWindow;
        string drinkName;

        public RemoveDrinkWindow(ProductWindow prodWindow)
        {
            InitializeComponent();
            productWindow = prodWindow;
        }

        private void Remove_Click(object sender, EventArgs e)
        {
            drinkName = DrinkBox.Text;


            if (productWindow.drinkList.ContainsKey(drinkName))
            {
                productWindow.drinkList.Remove(drinkName);
                Result.Text = "Item Removed From List";
                productWindow.SetDrinkList();
            }
            else
            {
                Result.Text = "Item Does Not Exist";
            }
        }
    }
}
