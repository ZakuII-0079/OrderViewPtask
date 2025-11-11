namespace JalosArmel
{
    partial class RemoveDrinkWindow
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
            Remove = new Button();
            Result = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(130, 9);
            label1.Name = "label1";
            label1.Size = new Size(178, 32);
            label1.TabIndex = 0;
            label1.Text = "REMOVE FOOD";
            // 
            // DrinkBox
            // 
            DrinkBox.Location = new Point(116, 44);
            DrinkBox.Multiline = true;
            DrinkBox.Name = "DrinkBox";
            DrinkBox.Size = new Size(192, 32);
            DrinkBox.TabIndex = 1;
            // 
            // Remove
            // 
            Remove.Location = new Point(175, 98);
            Remove.Name = "Remove";
            Remove.Size = new Size(75, 36);
            Remove.TabIndex = 2;
            Remove.Text = "Remove";
            Remove.UseVisualStyleBackColor = true;
            Remove.Click += Remove_Click;
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(194, 79);
            Result.Name = "Result";
            Result.Size = new Size(39, 15);
            Result.TabIndex = 3;
            Result.Text = "Result";
            // 
            // RemoveDrinkWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(473, 190);
            Controls.Add(Result);
            Controls.Add(Remove);
            Controls.Add(DrinkBox);
            Controls.Add(label1);
            Name = "RemoveDrinkWindow";
            Text = "RemoveDrinkWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox DrinkBox;
        private Button Remove;
        private Label Result;
    }
}