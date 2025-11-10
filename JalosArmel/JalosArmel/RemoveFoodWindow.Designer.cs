namespace JalosArmel
{
    partial class RemoveFoodWindow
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
            FoodNameTxtBox = new TextBox();
            Result = new Label();
            RemoveButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(78, 9);
            label1.Name = "label1";
            label1.Size = new Size(200, 37);
            label1.TabIndex = 0;
            label1.Text = "REMOVE FOOD";
            // 
            // FoodNameTxtBox
            // 
            FoodNameTxtBox.Location = new Point(26, 49);
            FoodNameTxtBox.Multiline = true;
            FoodNameTxtBox.Name = "FoodNameTxtBox";
            FoodNameTxtBox.Size = new Size(280, 32);
            FoodNameTxtBox.TabIndex = 1;
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(159, 84);
            Result.Name = "Result";
            Result.Size = new Size(39, 15);
            Result.TabIndex = 3;
            Result.Text = "Result";
            // 
            // RemoveButton
            // 
            RemoveButton.Location = new Point(139, 113);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(75, 23);
            RemoveButton.TabIndex = 4;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // RemoveFoodWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 192);
            Controls.Add(RemoveButton);
            Controls.Add(Result);
            Controls.Add(FoodNameTxtBox);
            Controls.Add(label1);
            Name = "RemoveFoodWindow";
            Text = "RemoveFoodWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox FoodNameTxtBox;
        private Label Result;
        private Button RemoveButton;
    }
}