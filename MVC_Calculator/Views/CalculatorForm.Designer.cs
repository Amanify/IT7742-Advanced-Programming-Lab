namespace MVC_Calculator.Views
{
    partial class CalculatorForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNumber1;
        private System.Windows.Forms.TextBox txtNumber2;
        private System.Windows.Forms.Button  btnAdd;
        private System.Windows.Forms.Button  btnSubtract;
        private System.Windows.Forms.Button  btnMultiply;
        private System.Windows.Forms.Button  btnDivide;
        private System.Windows.Forms.Label   lblResult;
        private System.Windows.Forms.Label   lblNumber1;
        private System.Windows.Forms.Label   lblNumber2;
        private System.Windows.Forms.Label   lblTitle;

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

        private void InitializeComponent()
        {
            this.lblTitle    = new System.Windows.Forms.Label();
            this.lblNumber1  = new System.Windows.Forms.Label();
            this.lblNumber2  = new System.Windows.Forms.Label();
            this.txtNumber1  = new System.Windows.Forms.TextBox();
            this.txtNumber2  = new System.Windows.Forms.TextBox();
            this.btnAdd      = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDivide   = new System.Windows.Forms.Button();
            this.lblResult   = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font     = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name     = "lblTitle";
            this.lblTitle.Text     = "MVC Calculator";
            //
            // lblNumber1
            //
            this.lblNumber1.AutoSize = true;
            this.lblNumber1.Location = new System.Drawing.Point(30, 60);
            this.lblNumber1.Name     = "lblNumber1";
            this.lblNumber1.Text     = "Number 1:";
            //
            // txtNumber1
            //
            this.txtNumber1.Location = new System.Drawing.Point(120, 57);
            this.txtNumber1.Name     = "txtNumber1";
            this.txtNumber1.Size     = new System.Drawing.Size(220, 23);
            //
            // lblNumber2
            //
            this.lblNumber2.AutoSize = true;
            this.lblNumber2.Location = new System.Drawing.Point(30, 95);
            this.lblNumber2.Name     = "lblNumber2";
            this.lblNumber2.Text     = "Number 2:";
            //
            // txtNumber2
            //
            this.txtNumber2.Location = new System.Drawing.Point(120, 92);
            this.txtNumber2.Name     = "txtNumber2";
            this.txtNumber2.Size     = new System.Drawing.Size(220, 23);
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(30, 140);
            this.btnAdd.Name     = "btnAdd";
            this.btnAdd.Size     = new System.Drawing.Size(70, 35);
            this.btnAdd.Text     = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            //
            // btnSubtract
            //
            this.btnSubtract.Location = new System.Drawing.Point(110, 140);
            this.btnSubtract.Name     = "btnSubtract";
            this.btnSubtract.Size     = new System.Drawing.Size(70, 35);
            this.btnSubtract.Text     = "Subtract";
            this.btnSubtract.UseVisualStyleBackColor = true;
            //
            // btnMultiply
            //
            this.btnMultiply.Location = new System.Drawing.Point(190, 140);
            this.btnMultiply.Name     = "btnMultiply";
            this.btnMultiply.Size     = new System.Drawing.Size(70, 35);
            this.btnMultiply.Text     = "Multiply";
            this.btnMultiply.UseVisualStyleBackColor = true;
            //
            // btnDivide
            //
            this.btnDivide.Location = new System.Drawing.Point(270, 140);
            this.btnDivide.Name     = "btnDivide";
            this.btnDivide.Size     = new System.Drawing.Size(70, 35);
            this.btnDivide.Text     = "Divide";
            this.btnDivide.UseVisualStyleBackColor = true;
            //
            // lblResult
            //
            this.lblResult.AutoSize = true;
            this.lblResult.Font     = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(30, 200);
            this.lblResult.Name     = "lblResult";
            this.lblResult.Text     = "Result:";
            //
            // CalculatorForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(380, 250);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblNumber1);
            this.Controls.Add(this.txtNumber1);
            this.Controls.Add(this.lblNumber2);
            this.Controls.Add(this.txtNumber2);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.lblResult);
            this.Name = "CalculatorForm";
            this.Text = "MVC Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
