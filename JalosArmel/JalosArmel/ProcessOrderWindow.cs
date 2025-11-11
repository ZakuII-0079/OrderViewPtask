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
using System.IO;

namespace JalosArmel
{
    public partial class ProcessOrderWindow : Form
    {
        //ICollection orderCollection;
        //Hashtable orderTable;

        string itemName;
        double price;

        OrderWindow orderWindow;

        public ProcessOrderWindow(OrderWindow ordWindow)
        {
            orderWindow = ordWindow;
            InitializeComponent();
        }

        private void AddOrder_Click(object sender, EventArgs e)
        {
            itemName = OrderInput.Text;
            object itemPrice = null;

            if (orderWindow.foodList.Contains(itemName))
            {
                itemPrice = orderWindow.foodList[itemName];
            }
            else if (orderWindow.drinkList.Contains(itemName))
            {
                itemPrice = orderWindow.drinkList[itemName];
            }

            if (itemPrice != null)
            {
                if (double.TryParse(itemPrice.ToString(), out double itemfee))
                {
                    string displayString = $"{itemName} {itemPrice:C}";
                    OrderListView.Items.Add(displayString);

                    this.price += itemfee;

                    Price.Text = this.price.ToString("C");
                }
            }
        }

        private void FinalizeOrder_Click(object sender, EventArgs e)
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string path = Path.Combine(desktop, "OrderSummary.txt");

            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine("--- ORDER SUMMARY ---");
                writer.WriteLine("ITEMS:");

                foreach (ListViewItem item in OrderListView.Items)
                {
                    writer.WriteLine($"- {item.Text}");
                }

                writer.WriteLine(new string('-', 20));
                writer.WriteLine($"TOTAL: {this.price.ToString("C")}");
                writer.WriteLine("--- END ---");
            }

            MessageBox.Show($"Summary saved to:\n{path}", "Order Saved");
        }
    }
}
