namespace JalosArmel
{
    partial class ProductWindow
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
            FoodList = new ListView();
            DrinkList = new ListView();
            AddFood = new Button();
            RemoveFood = new Button();
            DrinkAdd = new Button();
            DrinkRemove = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(287, 9);
            label1.Name = "label1";
            label1.Size = new Size(162, 45);
            label1.TabIndex = 0;
            label1.Text = "PRODUCT";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(222, 77);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 1;
            label2.Text = "Foods";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(441, 77);
            label3.Name = "label3";
            label3.Size = new Size(65, 25);
            label3.TabIndex = 2;
            label3.Text = "Drinks";
            // 
            // FoodList
            // 
            FoodList.Location = new Point(181, 105);
            FoodList.Name = "FoodList";
            FoodList.Size = new Size(141, 226);
            FoodList.TabIndex = 3;
            FoodList.UseCompatibleStateImageBehavior = false;
            FoodList.View = View.List;
            // 
            // DrinkList
            // 
            DrinkList.Location = new Point(401, 105);
            DrinkList.Name = "DrinkList";
            DrinkList.Size = new Size(141, 226);
            DrinkList.TabIndex = 4;
            DrinkList.UseCompatibleStateImageBehavior = false;
            DrinkList.View = View.List;
            // 
            // AddFood
            // 
            AddFood.Location = new Point(209, 337);
            AddFood.Name = "AddFood";
            AddFood.Size = new Size(75, 23);
            AddFood.TabIndex = 5;
            AddFood.Text = "Add";
            AddFood.UseVisualStyleBackColor = true;
            AddFood.Click += AddFood_Click;
            // 
            // RemoveFood
            // 
            RemoveFood.Location = new Point(209, 366);
            RemoveFood.Name = "RemoveFood";
            RemoveFood.Size = new Size(75, 23);
            RemoveFood.TabIndex = 6;
            RemoveFood.Text = "Remove";
            RemoveFood.UseVisualStyleBackColor = true;
            RemoveFood.Click += RemoveFood_Click;
            // 
            // DrinkAdd
            // 
            DrinkAdd.Location = new Point(441, 337);
            DrinkAdd.Name = "DrinkAdd";
            DrinkAdd.Size = new Size(75, 23);
            DrinkAdd.TabIndex = 7;
            DrinkAdd.Text = "Add";
            DrinkAdd.UseVisualStyleBackColor = true;
            DrinkAdd.Click += DrinkAdd_Click;
            // 
            // DrinkRemove
            // 
            DrinkRemove.Location = new Point(441, 366);
            DrinkRemove.Name = "DrinkRemove";
            DrinkRemove.Size = new Size(75, 23);
            DrinkRemove.TabIndex = 8;
            DrinkRemove.Text = "Remove";
            DrinkRemove.UseVisualStyleBackColor = true;
            DrinkRemove.Click += DrinkRemove_Click;
            // 
            // ProductWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DrinkRemove);
            Controls.Add(DrinkAdd);
            Controls.Add(RemoveFood);
            Controls.Add(AddFood);
            Controls.Add(DrinkList);
            Controls.Add(FoodList);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ProductWindow";
            Text = "ProductWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ListView FoodList;
        private ListView DrinkList;
        private Button AddFood;
        private Button RemoveFood;
        private Button DrinkAdd;
        private Button DrinkRemove;
    }
}