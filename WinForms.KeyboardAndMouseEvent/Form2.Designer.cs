namespace WinForms.KeyboardAndMouseEvent
{
    partial class Form2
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
            btnTest = new Button();
            lblTarget = new Label();
            txtSource = new TextBox();
            btnMove = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(10, 23);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // btnTest
            // 
            btnTest.Location = new Point(310, 96);
            btnTest.Margin = new Padding(3, 2, 3, 2);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(107, 40);
            btnTest.TabIndex = 1;
            btnTest.Text = "button1";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.MouseEnter += btnTest_MouseEnter;
            btnTest.MouseLeave += btnTest_MouseLeave;
            // 
            // lblTarget
            // 
            lblTarget.AllowDrop = true;
            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(188, 224);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(38, 15);
            lblTarget.TabIndex = 2;
            lblTarget.Text = "label2";
            lblTarget.DragDrop += lblTarget_DragDrop;
            lblTarget.DragEnter += lblTarget_DragEnter;
            // 
            // txtSource
            // 
            txtSource.Location = new Point(10, 219);
            txtSource.Margin = new Padding(3, 2, 3, 2);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(163, 23);
            txtSource.TabIndex = 3;
            txtSource.MouseDown += txtSource_MouseDown;
            // 
            // btnMove
            // 
            btnMove.Location = new Point(310, 154);
            btnMove.Margin = new Padding(3, 2, 3, 2);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(107, 40);
            btnMove.TabIndex = 4;
            btnMove.Text = "BtnMove";
            btnMove.UseVisualStyleBackColor = true;
            btnMove.MouseDown += btnMove_MouseDown;
            btnMove.MouseMove += btnMove_MouseMove;
            btnMove.MouseUp += btnMove_MouseUp;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(737, 385);
            Controls.Add(btnMove);
            Controls.Add(txtSource);
            Controls.Add(lblTarget);
            Controls.Add(btnTest);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            MouseClick += Form2_MouseClick;
            MouseDoubleClick += Form2_MouseDoubleClick;
            MouseMove += Form2_MouseMove;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnTest;
        private Label lblTarget;
        private TextBox txtSource;
        private Button btnMove;
    }
}