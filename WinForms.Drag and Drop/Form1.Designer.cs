namespace WinForms.Drag_and_Drop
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
            txtSource = new TextBox();
            lblTarget = new Label();
            btnMove = new Button();
            SuspendLayout();
            // 
            // txtSource
            // 
            txtSource.Location = new Point(212, 94);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(131, 27);
            txtSource.TabIndex = 0;
            txtSource.MouseDown += txtSource_MouseDown;
            // 
            // lblTarget
            // 
            lblTarget.AllowDrop = true;
            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(112, 97);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(67, 20);
            lblTarget.TabIndex = 1;
            lblTarget.Text = "lblTarget";
            lblTarget.DragDrop += lblTarget_DragDrop;
            lblTarget.DragEnter += lblTarget_DragEnter;
            // 
            // btnMove
            // 
            btnMove.Location = new Point(158, 178);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(94, 29);
            btnMove.TabIndex = 2;
            btnMove.Text = "btnMove";
            btnMove.UseVisualStyleBackColor = true;
            btnMove.MouseDown += btnMove_MouseDown;
            btnMove.MouseMove += btnMove_MouseMove;
            btnMove.MouseUp += btnMove_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMove);
            Controls.Add(lblTarget);
            Controls.Add(txtSource);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSource;
        private Label lblTarget;
        private Button btnMove;
    }
}
