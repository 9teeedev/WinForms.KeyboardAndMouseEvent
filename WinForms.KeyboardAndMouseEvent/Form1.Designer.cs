namespace WinForms.KeyboardAndMouseEvent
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
            lblResult = new Label();
            txtInput = new TextBox();
            txtCode = new TextBox();
            txtName = new TextBox();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(192, 255, 192);
            lblResult.Font = new Font("Segoe UI", 18F);
            lblResult.Location = new Point(543, 34);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(290, 127);
            lblResult.TabIndex = 0;
            lblResult.Text = "label1";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Segoe UI", 9F);
            txtInput.Location = new Point(66, 66);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(237, 27);
            txtInput.TabIndex = 1;
            txtInput.KeyPress += txtInput_KeyPress;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(66, 119);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(237, 27);
            txtCode.TabIndex = 2;
            txtCode.KeyPress += txtCode_KeyPress;
            // 
            // txtName
            // 
            txtName.Location = new Point(66, 172);
            txtName.Name = "txtName";
            txtName.Size = new Size(237, 27);
            txtName.TabIndex = 3;
            txtName.KeyPress += txtName_KeyPress;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 528);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(txtInput);
            Controls.Add(lblResult);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResult;
        private TextBox txtInput;
        private TextBox txtCode;
        private TextBox txtName;
    }
}
