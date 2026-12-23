namespace RESULT_SLIP_MANAGEMENT_SYSTEM
{
    partial class frmDashboard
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
            btnInput_Details = new Button();
            btnView_Details = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(58, 27);
            label1.Name = "label1";
            label1.Size = new Size(666, 34);
            label1.TabIndex = 0;
            label1.Text = "KCA RESULT SLIP MANAGEMENT SYSTEM";
            // 
            // btnInput_Details
            // 
            btnInput_Details.Font = new Font("Californian FB", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInput_Details.Location = new Point(181, 105);
            btnInput_Details.Name = "btnInput_Details";
            btnInput_Details.Size = new Size(396, 124);
            btnInput_Details.TabIndex = 1;
            btnInput_Details.Text = "INPUT RESULT DETAILS";
            btnInput_Details.UseVisualStyleBackColor = true;
            btnInput_Details.Click += btnInput_Details_Click;
            // 
            // btnView_Details
            // 
            btnView_Details.Font = new Font("Californian FB", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView_Details.Location = new Point(181, 268);
            btnView_Details.Name = "btnView_Details";
            btnView_Details.Size = new Size(396, 124);
            btnView_Details.TabIndex = 2;
            btnView_Details.Text = "VIEW RESULT DETAILS";
            btnView_Details.UseVisualStyleBackColor = true;
            btnView_Details.Click += btnView_Details_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Californian FB", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(181, 431);
            btnClose.Name = "btnClose";
            btnClose.RightToLeft = RightToLeft.No;
            btnClose.Size = new Size(396, 124);
            btnClose.TabIndex = 3;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(16F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(765, 598);
            Controls.Add(btnClose);
            Controls.Add(btnView_Details);
            Controls.Add(btnInput_Details);
            Controls.Add(label1);
            Font = new Font("Palatino Linotype", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(6, 5, 6, 5);
            Name = "frmDashboard";
            Text = "Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnInput_Details;
        private Button btnView_Details;
        private Button btnClose;
    }
}