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
    public partial class RemoveFoodWindow : Form
    {
        ProductWindow productWindow;

        string foodName;

        public RemoveFoodWindow(ProductWindow prodWindow)
        {
            productWindow = prodWindow;
            InitializeComponent();
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            foodName = FoodNameTxtBox.Text;


            if (productWindow.foodList.ContainsKey(foodName))
            {
                productWindow.foodList.Remove(foodName);
                Result.Text = "Item Removed From List";
                productWindow.SetFoodList();
            }
            else
            {
                Result.Text = "Item Does Not Exist";
            }
        }
    }
}
