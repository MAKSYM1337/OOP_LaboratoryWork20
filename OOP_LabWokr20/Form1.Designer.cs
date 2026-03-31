namespace LabWork20
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblResult;

        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblC = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();

            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();

            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblA
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(20, 20);
            this.lblA.Text = "Сторона a:";

            // txtA
            this.txtA.Location = new System.Drawing.Point(120, 18);
            this.txtA.Size = new System.Drawing.Size(150, 23);
            this.txtA.Name = "txtA";

            // lblB
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(20, 60);
            this.lblB.Text = "Сторона b:";

            // txtB
            this.txtB.Location = new System.Drawing.Point(120, 58);
            this.txtB.Size = new System.Drawing.Size(150, 23);
            this.txtB.Name = "txtB";

            // lblC
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(20, 100);
            this.lblC.Text = "Сторона c:";

            // txtC
            this.txtC.Location = new System.Drawing.Point(120, 98);
            this.txtC.Size = new System.Drawing.Size(150, 23);
            this.txtC.Name = "txtC";

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(40, 140);
            this.btnCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnCalculate.Text = "Обчислити";
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(160, 140);
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.Text = "Очистити";
            this.btnClear.Name = "btnClear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(20, 190);
            this.lblResult.Text = "Периметр:";
            this.lblResult.Name = "lblResult";

            // Form1
            this.ClientSize = new System.Drawing.Size(300, 240);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblC);
            this.Controls.Add(this.txtC);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblResult);

            this.Name = "Form1";
            this.Text = "Варіант 3 - Периметр трикутника";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}