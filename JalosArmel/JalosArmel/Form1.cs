namespace JalosArmel
{
    public partial class Form1 : Form
    {
        ProductWindow productWindow = new ProductWindow();
        OrderWindow orderWindow;

        public Form1()
        {
            InitializeComponent();
            orderWindow = new OrderWindow(productWindow);
        }

        private void ViewPageBtn_Click(object sender, EventArgs e)
        {
            productWindow.SetFoodList();
            productWindow.ShowDialog();
        }

        private void OrderBtn_Click(object sender, EventArgs e)
        {

            productWindow.SetFoodList();
            orderWindow.SetOrder();
            orderWindow.ShowDialog();
        }
    }
}