namespace JalosArmel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ViewPageBtn = new Button();
            OrderBtn = new Button();
            SuspendLayout();
            // 
            // ViewPageBtn
            // 
            ViewPageBtn.Location = new Point(144, 36);
            ViewPageBtn.Name = "ViewPageBtn";
            ViewPageBtn.Size = new Size(212, 83);
            ViewPageBtn.TabIndex = 0;
            ViewPageBtn.Text = "View Products";
            ViewPageBtn.UseVisualStyleBackColor = true;
            ViewPageBtn.Click += ViewPageBtn_Click;
            // 
            // OrderBtn
            // 
            OrderBtn.Location = new Point(144, 156);
            OrderBtn.Name = "OrderBtn";
            OrderBtn.Size = new Size(212, 83);
            OrderBtn.TabIndex = 1;
            OrderBtn.Text = "Order";
            OrderBtn.UseVisualStyleBackColor = true;
            OrderBtn.Click += OrderBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(519, 313);
            Controls.Add(OrderBtn);
            Controls.Add(ViewPageBtn);
            Name = "Form1";
            Text = "Food Order Service";
            ResumeLayout(false);
        }

        #endregion

        private Button ViewPageBtn;
        private Button OrderBtn;
    }
}
