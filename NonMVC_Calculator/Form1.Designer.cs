namespace NonMVC_Calculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNumber1;
        private System.Windows.Forms.TextBox txtNumber2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblNumber1;
        private System.Windows.Forms.Label lblNumber2;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            this.txtNumber1 = new System.Windows.Forms.TextBox();
            this.txtNumber2 = new System.Windows.Forms.TextBox();
            this.btnAdd    = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblNumber1 = new System.Windows.Forms.Label();
            this.lblNumber2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblNumber1
            //
            this.lblNumber1.AutoSize = true;
            this.lblNumber1.Location = new System.Drawing.Point(30, 30);
            this.lblNumber1.Name     = "lblNumber1";
            this.lblNumber1.Size     = new System.Drawing.Size(60, 15);
            this.lblNumber1.Text     = "Number 1:";
            //
            // txtNumber1
            //
            this.txtNumber1.Location = new System.Drawing.Point(120, 27);
            this.txtNumber1.Name     = "txtNumber1";
            this.txtNumber1.Size     = new System.Drawing.Size(180, 23);
            //
            // lblNumber2
            //
            this.lblNumber2.AutoSize = true;
            this.lblNumber2.Location = new System.Drawing.Point(30, 65);
            this.lblNumber2.Name     = "lblNumber2";
            this.lblNumber2.Size     = new System.Drawing.Size(60, 15);
            this.lblNumber2.Text     = "Number 2:";
            //
            // txtNumber2
            //
            this.txtNumber2.Location = new System.Drawing.Point(120, 62);
            this.txtNumber2.Name     = "txtNumber2";
            this.txtNumber2.Size     = new System.Drawing.Size(180, 23);
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(120, 100);
            this.btnAdd.Name     = "btnAdd";
            this.btnAdd.Size     = new System.Drawing.Size(180, 30);
            this.btnAdd.Text     = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click   += new System.EventHandler(this.btnAdd_Click);
            //
            // lblResult
            //
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(30, 150);
            this.lblResult.Name     = "lblResult";
            this.lblResult.Size     = new System.Drawing.Size(45, 15);
            this.lblResult.Text     = "Result:";
            this.lblResult.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(340, 200);
            this.Controls.Add(this.lblNumber1);
            this.Controls.Add(this.txtNumber1);
            this.Controls.Add(this.lblNumber2);
            this.Controls.Add(this.txtNumber2);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.Text = "NonMVC Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
