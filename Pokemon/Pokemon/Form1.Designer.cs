namespace Pokemon
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSpecies;
        private System.Windows.Forms.Button btnGenerate;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblBaseHappiness;
        private System.Windows.Forms.Label lblCaptureRate;
        private System.Windows.Forms.Label lblHabitat;
        private System.Windows.Forms.Label lblGrowthRate;
        private System.Windows.Forms.Label lblFlavorText;
        private System.Windows.Forms.Label lblEggGroup;

        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblBaseHappinessValue;
        private System.Windows.Forms.Label lblCaptureRateValue;
        private System.Windows.Forms.Label lblHabitatValue;
        private System.Windows.Forms.Label lblGrowthRateValue;
        private System.Windows.Forms.Label lblFlavorTextValue;
        private System.Windows.Forms.Label lblEggGroupValue;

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
            this.txtSpecies = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblBaseHappiness = new System.Windows.Forms.Label();
            this.lblCaptureRate = new System.Windows.Forms.Label();
            this.lblHabitat = new System.Windows.Forms.Label();
            this.lblGrowthRate = new System.Windows.Forms.Label();
            this.lblFlavorText = new System.Windows.Forms.Label();
            this.lblEggGroup = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblBaseHappinessValue = new System.Windows.Forms.Label();
            this.lblCaptureRateValue = new System.Windows.Forms.Label();
            this.lblHabitatValue = new System.Windows.Forms.Label();
            this.lblGrowthRateValue = new System.Windows.Forms.Label();
            this.lblFlavorTextValue = new System.Windows.Forms.Label();
            this.lblEggGroupValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtSpecies
            // 
            this.txtSpecies.Location = new System.Drawing.Point(12, 81);
            this.txtSpecies.Name = "txtSpecies";
            this.txtSpecies.Size = new System.Drawing.Size(200, 28);
            this.txtSpecies.TabIndex = 0;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.Location = new System.Drawing.Point(231, 78);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(88, 28);
            this.btnGenerate.TabIndex = 1;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Goldenrod;
            this.lblName.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(12, 130);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(49, 14);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Name:";
            // 
            // lblBaseHappiness
            // 
            this.lblBaseHappiness.AutoSize = true;
            this.lblBaseHappiness.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBaseHappiness.Location = new System.Drawing.Point(12, 160);
            this.lblBaseHappiness.Name = "lblBaseHappiness";
            this.lblBaseHappiness.Size = new System.Drawing.Size(109, 14);
            this.lblBaseHappiness.TabIndex = 3;
            this.lblBaseHappiness.Text = "Base happiness:";
            // 
            // lblCaptureRate
            // 
            this.lblCaptureRate.AutoSize = true;
            this.lblCaptureRate.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCaptureRate.Location = new System.Drawing.Point(12, 183);
            this.lblCaptureRate.Name = "lblCaptureRate";
            this.lblCaptureRate.Size = new System.Drawing.Size(95, 14);
            this.lblCaptureRate.TabIndex = 4;
            this.lblCaptureRate.Text = "Capture rate:";
            // 
            // lblHabitat
            // 
            this.lblHabitat.AutoSize = true;
            this.lblHabitat.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblHabitat.Location = new System.Drawing.Point(12, 208);
            this.lblHabitat.Name = "lblHabitat";
            this.lblHabitat.Size = new System.Drawing.Size(62, 14);
            this.lblHabitat.TabIndex = 5;
            this.lblHabitat.Text = "Habitat:";
            // 
            // lblGrowthRate
            // 
            this.lblGrowthRate.AutoSize = true;
            this.lblGrowthRate.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblGrowthRate.Location = new System.Drawing.Point(12, 234);
            this.lblGrowthRate.Name = "lblGrowthRate";
            this.lblGrowthRate.Size = new System.Drawing.Size(90, 14);
            this.lblGrowthRate.TabIndex = 6;
            this.lblGrowthRate.Text = "Growth rate:";
            // 
            // lblFlavorText
            // 
            this.lblFlavorText.AutoSize = true;
            this.lblFlavorText.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFlavorText.Location = new System.Drawing.Point(12, 260);
            this.lblFlavorText.Name = "lblFlavorText";
            this.lblFlavorText.Size = new System.Drawing.Size(83, 14);
            this.lblFlavorText.TabIndex = 7;
            this.lblFlavorText.Text = "Flavor text:";
            // 
            // lblEggGroup
            // 
            this.lblEggGroup.AutoSize = true;
            this.lblEggGroup.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEggGroup.Location = new System.Drawing.Point(12, 410);
            this.lblEggGroup.Name = "lblEggGroup";
            this.lblEggGroup.Size = new System.Drawing.Size(74, 14);
            this.lblEggGroup.TabIndex = 8;
            this.lblEggGroup.Text = "Egg group:";
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoSize = true;
            this.lblNameValue.Location = new System.Drawing.Point(160, 130);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(0, 21);
            this.lblNameValue.TabIndex = 9;
            // 
            // lblBaseHappinessValue
            // 
            this.lblBaseHappinessValue.AutoSize = true;
            this.lblBaseHappinessValue.Location = new System.Drawing.Point(160, 160);
            this.lblBaseHappinessValue.Name = "lblBaseHappinessValue";
            this.lblBaseHappinessValue.Size = new System.Drawing.Size(0, 21);
            this.lblBaseHappinessValue.TabIndex = 10;
            // 
            // lblCaptureRateValue
            // 
            this.lblCaptureRateValue.AutoSize = true;
            this.lblCaptureRateValue.Location = new System.Drawing.Point(160, 183);
            this.lblCaptureRateValue.Name = "lblCaptureRateValue";
            this.lblCaptureRateValue.Size = new System.Drawing.Size(0, 21);
            this.lblCaptureRateValue.TabIndex = 11;
            // 
            // lblHabitatValue
            // 
            this.lblHabitatValue.AutoSize = true;
            this.lblHabitatValue.Location = new System.Drawing.Point(160, 208);
            this.lblHabitatValue.Name = "lblHabitatValue";
            this.lblHabitatValue.Size = new System.Drawing.Size(0, 21);
            this.lblHabitatValue.TabIndex = 12;
            // 
            // lblGrowthRateValue
            // 
            this.lblGrowthRateValue.AutoSize = true;
            this.lblGrowthRateValue.Location = new System.Drawing.Point(160, 234);
            this.lblGrowthRateValue.Name = "lblGrowthRateValue";
            this.lblGrowthRateValue.Size = new System.Drawing.Size(0, 21);
            this.lblGrowthRateValue.TabIndex = 13;
            // 
            // lblFlavorTextValue
            // 
            this.lblFlavorTextValue.AutoSize = true;
            this.lblFlavorTextValue.Location = new System.Drawing.Point(160, 260);
            this.lblFlavorTextValue.MaximumSize = new System.Drawing.Size(600, 300);
            this.lblFlavorTextValue.Name = "lblFlavorTextValue";
            this.lblFlavorTextValue.Size = new System.Drawing.Size(0, 21);
            this.lblFlavorTextValue.TabIndex = 14;
            // 
            // lblEggGroupValue
            // 
            this.lblEggGroupValue.AutoSize = true;
            this.lblEggGroupValue.Location = new System.Drawing.Point(160, 410);
            this.lblEggGroupValue.Name = "lblEggGroupValue";
            this.lblEggGroupValue.Size = new System.Drawing.Size(0, 21);
            this.lblEggGroupValue.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Goldenrod;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Enter a Pokemon name or ID!";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.Goldenrod;
            this.ClientSize = new System.Drawing.Size(450, 520);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSpecies);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblBaseHappiness);
            this.Controls.Add(this.lblCaptureRate);
            this.Controls.Add(this.lblHabitat);
            this.Controls.Add(this.lblGrowthRate);
            this.Controls.Add(this.lblFlavorText);
            this.Controls.Add(this.lblEggGroup);
            this.Controls.Add(this.lblNameValue);
            this.Controls.Add(this.lblBaseHappinessValue);
            this.Controls.Add(this.lblCaptureRateValue);
            this.Controls.Add(this.lblHabitatValue);
            this.Controls.Add(this.lblGrowthRateValue);
            this.Controls.Add(this.lblFlavorTextValue);
            this.Controls.Add(this.lblEggGroupValue);
            this.Font = new System.Drawing.Font("Dubai", 8.999999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "Pokemon";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
    }
}
