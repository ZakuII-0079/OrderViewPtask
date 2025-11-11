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
    public partial class AddFoodWindow : Form
    {
        ProductWindow productWindow;

        string foodName;
        double foodPrice;

        public AddFoodWindow(ProductWindow prodWindow)
        {
            InitializeComponent();
            productWindow = prodWindow;

        }

        private void Add_Click(object sender, EventArgs e)
        {
            foodName = FoodTxtBox.Text;
            foodPrice = double.Parse(PriceTxtBox.Text);


            if (!productWindow.foodList.ContainsKey(foodName)) {
                productWindow.foodList.Add(foodName, foodPrice);
                productWindow.SetFoodList();

                Result.Text = "Item Added To List";
            }
            else {
                Result.Text = "Failed To Add Item To List";
            }
        }
    }
}
