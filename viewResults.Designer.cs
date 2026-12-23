namespace RESULT_SLIP_MANAGEMENT_SYSTEM
{
    partial class frmView_Results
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
            dgvView_Results = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvView_Results).BeginInit();
            SuspendLayout();
            // 
            // dgvView_Results
            // 
            dgvView_Results.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvView_Results.Location = new Point(24, 36);
            dgvView_Results.Name = "dgvView_Results";
            dgvView_Results.RowHeadersWidth = 51;
            dgvView_Results.Size = new Size(1679, 695);
            dgvView_Results.TabIndex = 0;
            // 
            // frmView_Results
            // 
            AutoScaleDimensions = new SizeF(9F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1370, 749);
            Controls.Add(dgvView_Results);
            Font = new Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmView_Results";
            Text = "RESULT SLIP MANAGEMENT SYSTEM";
            ((System.ComponentModel.ISupportInitialize)dgvView_Results).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvView_Results;
    }
}