namespace CarCost
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelBase = new System.Windows.Forms.Label();
            this.textBase = new System.Windows.Forms.TextBox();

            this.checkABS = new System.Windows.Forms.CheckBox();
            this.checkAirbag = new System.Windows.Forms.CheckBox();
            this.checkClimate = new System.Windows.Forms.CheckBox();
            this.checkMultimedia = new System.Windows.Forms.CheckBox();

            this.buttonCalc = new System.Windows.Forms.Button();
            this.textResult = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // Label
            this.labelBase.Text = "Базова ціна авто:";
            this.labelBase.Location = new System.Drawing.Point(30, 20);

            // Base Price TextBox
            this.textBase.Location = new System.Drawing.Point(160, 20);
            this.textBase.Size = new System.Drawing.Size(120, 22);
            this.textBase.Text = "300000";

            // CheckBoxes
            this.checkABS.Text = "ABS (+ 5000 грн)";
            this.checkABS.Location = new System.Drawing.Point(30, 60);

            this.checkAirbag.Text = "Подушки безпеки (+ 8000 грн)";
            this.checkAirbag.Location = new System.Drawing.Point(30, 90);

            this.checkClimate.Text = "Клімат-контроль (+ 15000 грн)";
            this.checkClimate.Location = new System.Drawing.Point(30, 120);

            this.checkMultimedia.Text = "Мультимедіа (+ 10000 грн)";
            this.checkMultimedia.Location = new System.Drawing.Point(30, 150);

            // Button
            this.buttonCalc.Text = "Розрахувати";
            this.buttonCalc.Location = new System.Drawing.Point(30, 190);
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);

            // Output TextBox
            this.textResult.Location = new System.Drawing.Point(30, 230);
            this.textResult.Size = new System.Drawing.Size(250, 120);
            this.textResult.Multiline = true;
            this.textResult.Font = new System.Drawing.Font("Arial", 10F);

            // Form
            this.ClientSize = new System.Drawing.Size(330, 380);
            this.Controls.Add(this.labelBase);
            this.Controls.Add(this.textBase);

            this.Controls.Add(this.checkABS);
            this.Controls.Add(this.checkAirbag);
            this.Controls.Add(this.checkClimate);
            this.Controls.Add(this.checkMultimedia);

            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.textResult);

            this.Text = "Комплектація автомобіля";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelBase;
        private System.Windows.Forms.TextBox textBase;

        private System.Windows.Forms.CheckBox checkABS;
        private System.Windows.Forms.CheckBox checkAirbag;
        private System.Windows.Forms.CheckBox checkClimate;
        private System.Windows.Forms.CheckBox checkMultimedia;

        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.TextBox textResult;
    }
}
