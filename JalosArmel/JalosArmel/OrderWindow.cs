using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;

namespace JalosArmel
{
    public partial class OrderWindow : Form
    {
        Hashtable foodList;
        Hashtable drinkList;
        ICollection foodCollection;
        ICollection drinkCollection;

        private ProductWindow productWindow;


        public OrderWindow(ProductWindow prodWindow)
        {
            InitializeComponent();
            productWindow = prodWindow;
            SetOrder();
        }


        private void Order_Click(object sender, EventArgs e)
        {

        }

        public void SetOrder()
        {
            foodList = productWindow.foodList;
            drinkList = productWindow.drinkList;

            FoodListClone.Clear();
            DrinkListClone.Clear();

            foodCollection = foodList.Keys;
            drinkCollection = drinkList.Keys;

            foreach (string key in foodCollection)
            {
                FoodListClone.Items.Add(key + ": " + "$" + foodList[key].ToString());
            }

            foreach (string key in drinkCollection) {
                DrinkListClone.Items.Add(key + ": " + "$" + drinkList[key].ToString());
            }
        }
    }
}