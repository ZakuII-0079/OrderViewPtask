namespace JalosArmel
{
    partial class ProcessOrderWindow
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
            OrderInput = new TextBox();
            AddOrder = new Button();
            RemoveOrder = new Button();
            OrderListView = new ListView();
            Price = new Label();
            FinalizeOrder = new Button();
            Total = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(260, 45);
            label1.TabIndex = 0;
            label1.Text = "PROCESS ORDER";
            // 
            // OrderInput
            // 
            OrderInput.Location = new Point(22, 57);
            OrderInput.Name = "OrderInput";
            OrderInput.Size = new Size(133, 23);
            OrderInput.TabIndex = 1;
            // 
            // AddOrder
            // 
            AddOrder.Location = new Point(161, 57);
            AddOrder.Name = "AddOrder";
            AddOrder.Size = new Size(75, 23);
            AddOrder.TabIndex = 2;
            AddOrder.Text = "Add";
            AddOrder.UseVisualStyleBackColor = true;
            AddOrder.Click += AddOrder_Click;
            // 
            // RemoveOrder
            // 
            RemoveOrder.Location = new Point(242, 57);
            RemoveOrder.Name = "RemoveOrder";
            RemoveOrder.Size = new Size(75, 23);
            RemoveOrder.TabIndex = 3;
            RemoveOrder.Text = "Remove";
            RemoveOrder.UseVisualStyleBackColor = true;
            // 
            // OrderListView
            // 
            OrderListView.Location = new Point(22, 86);
            OrderListView.Name = "OrderListView";
            OrderListView.Size = new Size(121, 297);
            OrderListView.TabIndex = 4;
            OrderListView.UseCompatibleStateImageBehavior = false;
            OrderListView.View = View.List;
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.ImageAlign = ContentAlignment.MiddleLeft;
            Price.Location = new Point(197, 86);
            Price.Name = "Price";
            Price.Size = new Size(13, 15);
            Price.TabIndex = 6;
            Price.Text = "0";
            // 
            // FinalizeOrder
            // 
            FinalizeOrder.Location = new Point(161, 104);
            FinalizeOrder.Name = "FinalizeOrder";
            FinalizeOrder.Size = new Size(75, 23);
            FinalizeOrder.TabIndex = 7;
            FinalizeOrder.Text = "Finalize";
            FinalizeOrder.UseVisualStyleBackColor = true;
            FinalizeOrder.Click += FinalizeOrder_Click;
            // 
            // Total
            // 
            Total.AutoSize = true;
            Total.ImageAlign = ContentAlignment.MiddleLeft;
            Total.Location = new Point(161, 86);
            Total.Name = "Total";
            Total.Size = new Size(36, 15);
            Total.TabIndex = 8;
            Total.Text = "Total:";
            // 
            // ProcessOrderWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 450);
            Controls.Add(Total);
            Controls.Add(FinalizeOrder);
            Controls.Add(Price);
            Controls.Add(OrderListView);
            Controls.Add(RemoveOrder);
            Controls.Add(AddOrder);
            Controls.Add(OrderInput);
            Controls.Add(label1);
            Name = "ProcessOrderWindow";
            Text = "ProcessOrderWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox OrderInput;
        private Button AddOrder;
        private Button RemoveOrder;
        private ListView OrderListView;
        private Label Price;
        private Button FinalizeOrder;
        private Label Total;
    }
}