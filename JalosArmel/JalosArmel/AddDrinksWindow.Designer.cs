namespace JalosArmel
{
    partial class AddDrinksWindow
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
            DrinkBox = new TextBox();
            DrinkPriceBox = new TextBox();
            Result = new Label();
            Add = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(132, 9);
            label1.Name = "label1";
            label1.Size = new Size(106, 30);
            label1.TabIndex = 0;
            label1.Text = "Add Drink";
            // 
            // DrinkBox
            // 
            DrinkBox.Location = new Point(45, 42);
            DrinkBox.Multiline = true;
            DrinkBox.Name = "DrinkBox";
            DrinkBox.Size = new Size(174, 34);
            DrinkBox.TabIndex = 1;
            // 
            // DrinkPriceBox
            // 
            DrinkPriceBox.Location = new Point(225, 42);
            DrinkPriceBox.Multiline = true;
            DrinkPriceBox.Name = "DrinkPriceBox";
            DrinkPriceBox.Size = new Size(79, 34);
            DrinkPriceBox.TabIndex = 2;
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Result.Location = new Point(159, 79);
            Result.Name = "Result";
            Result.Size = new Size(43, 17);
            Result.TabIndex = 3;
            Result.Text = "Result";
            // 
            // Add
            // 
            Add.Location = new Point(144, 99);
            Add.Name = "Add";
            Add.Size = new Size(75, 23);
            Add.TabIndex = 4;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // AddDrinksWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(393, 179);
            Controls.Add(Add);
            Controls.Add(Result);
            Controls.Add(DrinkPriceBox);
            Controls.Add(DrinkBox);
            Controls.Add(label1);
            Name = "AddDrinksWindow";
            Text = "AddDrinksWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox DrinkBox;
        private TextBox DrinkPriceBox;
        private Label Result;
        private Button Add;
    }
}