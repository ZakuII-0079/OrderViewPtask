namespace JalosArmel
{
    partial class AddFoodWindow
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
            FoodTxtBox = new TextBox();
            PriceTxtBox = new TextBox();
            Result = new Label();
            Add = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(129, 25);
            label1.Name = "label1";
            label1.Size = new Size(118, 32);
            label1.TabIndex = 0;
            label1.Text = "Add Food";
            // 
            // FoodTxtBox
            // 
            FoodTxtBox.Location = new Point(27, 60);
            FoodTxtBox.Multiline = true;
            FoodTxtBox.Name = "FoodTxtBox";
            FoodTxtBox.Size = new Size(207, 30);
            FoodTxtBox.TabIndex = 1;
            // 
            // PriceTxtBox
            // 
            PriceTxtBox.Location = new Point(240, 60);
            PriceTxtBox.Multiline = true;
            PriceTxtBox.Name = "PriceTxtBox";
            PriceTxtBox.Size = new Size(79, 30);
            PriceTxtBox.TabIndex = 2;
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(166, 102);
            Result.Name = "Result";
            Result.Size = new Size(39, 15);
            Result.TabIndex = 3;
            Result.Text = "Result";
            // 
            // Add
            // 
            Add.Location = new Point(147, 129);
            Add.Name = "Add";
            Add.Size = new Size(75, 23);
            Add.TabIndex = 4;
            Add.Text = "ADD";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // AddFoodWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(391, 193);
            Controls.Add(Add);
            Controls.Add(Result);
            Controls.Add(PriceTxtBox);
            Controls.Add(FoodTxtBox);
            Controls.Add(label1);
            Name = "AddFoodWindow";
            Text = "AddFoodWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox FoodTxtBox;
        private TextBox PriceTxtBox;
        private Label Result;
        private Button Add;
    }
}