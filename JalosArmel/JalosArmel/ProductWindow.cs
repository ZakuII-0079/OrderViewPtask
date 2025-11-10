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

        ICollection drinkCollection;
        Hashtable drinkList;

        AddFoodWindow addFoodWindow;
        RemoveFoodWindow removeFoodWindow;


        public ProductWindow()
        {
            InitializeComponent();
            foodList = new Hashtable();
            drinkList = new Hashtable();

            addFoodWindow = new AddFoodWindow(this);
            removeFoodWindow = new RemoveFoodWindow(this);


        }

        private void AddFood_Click(object sender, EventArgs e)
        {
            addFoodWindow.ShowDialog();
            
        }

        public void SetList()
        {
            FoodList.Clear();
            foodCollection = foodList.Keys;
            foreach (string key in foodCollection)
            {
                FoodList.Items.Add(key + ": " + "$" + foodList[key].ToString());
            }
        }

        private void RemoveFood_Click(object sender, EventArgs e)
        {
            removeFoodWindow.ShowDialog();
        }

        public ListView getListView() {
            return this.FoodList;
        }
    }
}
