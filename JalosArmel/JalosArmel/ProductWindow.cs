using System;
using System.Collections;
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
    public partial class ProductWindow : Form
    {
        public ICollection foodCollection;
        public Hashtable foodList;

        public ICollection drinkCollection;
        public Hashtable drinkList;

        AddFoodWindow addFoodWindow;
        AddDrinksWindow addDrinksWindow;

        RemoveFoodWindow removeFoodWindow;
        RemoveDrinkWindow removeDrinksWindow;


        public ProductWindow()
        {
            InitializeComponent();
            foodList = new Hashtable();
            drinkList = new Hashtable();

            addFoodWindow = new AddFoodWindow(this);
            addDrinksWindow = new AddDrinksWindow(this);

            removeFoodWindow = new RemoveFoodWindow(this);
            removeDrinksWindow = new RemoveDrinkWindow(this);

        }

        private void AddFood_Click(object sender, EventArgs e)
        {
            addFoodWindow.ShowDialog();

        }
        private void DrinkAdd_Click(object sender, EventArgs e)
        {
            addDrinksWindow.ShowDialog();
        }

        public void SetFoodList()
        {
            FoodList.Clear();
            foodCollection = foodList.Keys;
            foreach (string key in foodCollection)
            {
                FoodList.Items.Add(key + ": " + "$" + foodList[key].ToString());
            }
        }

        public void SetDrinkList()
        {
            DrinkList.Clear();
            drinkCollection = drinkList.Keys;
            foreach (string key in drinkCollection)
            {
                DrinkList.Items.Add(key + ": " + "$" + drinkList[key].ToString());
            }
        }

        private void RemoveFood_Click(object sender, EventArgs e)
        {
            removeFoodWindow.ShowDialog();
        }

        private void DrinkRemove_Click(object sender, EventArgs e)
        {
            removeDrinksWindow.ShowDialog();
        }

        public ListView getFoodListView()
        {
            return this.FoodList;
        }
    }
}
