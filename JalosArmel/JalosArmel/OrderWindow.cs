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
        private ProductWindow _productWindow;

        public OrderWindow(ProductWindow productWindow)
        {
            InitializeComponent();
            _productWindow = productWindow;
            SetOrder();
        }


        private void Order_Click(object sender, EventArgs e)
        {

        }

        public void SetOrder()
        {
            Hashtable foodList = _productWindow.foodList;

            FoodListClone.Clear();

            ICollection foodCollection = foodList.Keys;
            foreach (string key in foodCollection)
            {
                FoodListClone.Items.Add(key + ": " + "$" + foodList[key].ToString());
            }
        }
    }
}