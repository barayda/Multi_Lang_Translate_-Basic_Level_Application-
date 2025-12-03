namespace Coklu_Dil_Ceviri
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
            txtInput = new TextBox();
            txtOutput = new TextBox();
            cmbFrom = new ComboBox();
            cmbTo = new ComboBox();
            btnTranslate = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(92, 97);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Vertical;
            txtInput.Size = new Size(245, 98);
            txtInput.TabIndex = 0;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(447, 97);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(245, 98);
            txtOutput.TabIndex = 1;
            // 
            // cmbFrom
            // 
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(92, 52);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(121, 23);
            cmbFrom.TabIndex = 2;
            // 
            // cmbTo
            // 
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(447, 52);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(121, 23);
            cmbTo.TabIndex = 3;
            // 
            // btnTranslate
            // 
            btnTranslate.Location = new Point(92, 232);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new Size(102, 31);
            btnTranslate.TabIndex = 4;
            btnTranslate.Text = "ÇEVİR";
            btnTranslate.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(106, 287);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnTranslate);
            Controls.Add(cmbTo);
            Controls.Add(cmbFrom);
            Controls.Add(txtOutput);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private TextBox txtOutput;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Button btnTranslate;
        private Label lblStatus;
    }
}
