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
    public partial class AddDrinksWindow : Form
    {
        ProductWindow productWindow;

        string drinkName;
        double drinkPrice;

        public AddDrinksWindow(ProductWindow prodWindow)
        {
            InitializeComponent();
            productWindow = prodWindow;
        }

        private void Add_Click(object sender, EventArgs e)
        {
            drinkName = DrinkBox.Text;
            drinkPrice = double.Parse(DrinkPriceBox.Text);


            if (!productWindow.drinkList.ContainsKey(drinkName)){
                productWindow.drinkList.Add(drinkName, drinkPrice);
                productWindow.SetDrinkList();

                Result.Text = "Item Added To List";
            }
            else{
                Result.Text = "Failed To Add Item To List";
            }
        }
    }
}
