namespace QLTK.UI
{
    partial class FrmSaoKe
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
            components = new System.ComponentModel.Container();
            lblTaiKhoan = new Label();
            cboTaiKhoan = new ComboBox();
            btnXem = new Button();
            reportPanel = new Panel();
            reportPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblTaiKhoan
            // 
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Location = new Point(24, 22);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(37, 15);
            lblTaiKhoan.Text = "Số TK";
            // 
            // cboTaiKhoan
            // 
            cboTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaiKhoan.FormattingEnabled = true;
            cboTaiKhoan.Location = new Point(73, 18);
            cboTaiKhoan.Name = "cboTaiKhoan";
            cboTaiKhoan.Size = new Size(230, 23);
            cboTaiKhoan.TabIndex = 0;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(319, 16);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(90, 29);
            btnXem.TabIndex = 1;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // reportPanel
            // 
            reportPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            reportPanel.BackColor = Color.White;
            reportPanel.BorderStyle = BorderStyle.FixedSingle;
            reportPanel.Location = new Point(18, 62);
            reportPanel.Name = "reportPanel";
            reportPanel.Size = new Size(944, 520);
            // 
            // FrmSaoKe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(980, 600);
            Controls.Add(reportPanel);
            Controls.Add(btnXem);
            Controls.Add(cboTaiKhoan);
            Controls.Add(lblTaiKhoan);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(800, 500);
            Name = "FrmSaoKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sao kê tài khoản";
            reportPanel.ResumeLayout(false);
            reportPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTaiKhoan;
        private ComboBox cboTaiKhoan;
        private Button btnXem;
        private Panel reportPanel;

        #endregion
    }
}