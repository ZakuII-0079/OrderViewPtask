namespace JalosArmel
{
    partial class OrderWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            FoodListClone = new ListView();
            DrinkListClone = new ListView();
            Order = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(330, 18);
            label1.Name = "label1";
            label1.Size = new Size(92, 30);
            label1.TabIndex = 0;
            label1.Text = "ORDERS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(259, 53);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 1;
            label2.Text = "Foods";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(421, 53);
            label3.Name = "label3";
            label3.Size = new Size(65, 25);
            label3.TabIndex = 2;
            label3.Text = "Drinks";
            // 
            // FoodListClone
            // 
            FoodListClone.Location = new Point(225, 81);
            FoodListClone.Name = "FoodListClone";
            FoodListClone.Size = new Size(121, 221);
            FoodListClone.TabIndex = 3;
            FoodListClone.UseCompatibleStateImageBehavior = false;
            FoodListClone.View = View.List;
            // 
            // DrinkListClone
            // 
            DrinkListClone.Location = new Point(391, 81);
            DrinkListClone.Name = "DrinkListClone";
            DrinkListClone.Size = new Size(121, 221);
            DrinkListClone.TabIndex = 4;
            DrinkListClone.UseCompatibleStateImageBehavior = false;
            DrinkListClone.View = View.List;
            // 
            // Order
            // 
            Order.Location = new Point(330, 324);
            Order.Name = "Order";
            Order.Size = new Size(75, 23);
            Order.TabIndex = 5;
            Order.Text = "Order";
            Order.UseVisualStyleBackColor = true;
            Order.Click += Order_Click;
            // 
            // OrderWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Order);
            Controls.Add(DrinkListClone);
            Controls.Add(FoodListClone);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "OrderWindow";
            Text = "OrderWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ListView FoodListClone;
        private ListView DrinkListClone;
        private Button Order;
    }
}