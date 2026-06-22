
namespace ООО__Книжный_клуб_
{
    partial class Registraciya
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
            this.labelImya = new System.Windows.Forms.Label();
            this.labelFamiliya = new System.Windows.Forms.Label();
            this.labelOtchestvo = new System.Windows.Forms.Label();
            this.labelPochta = new System.Windows.Forms.Label();
            this.labelParol = new System.Windows.Forms.Label();
            this.textBoxFamiliya = new System.Windows.Forms.TextBox();
            this.textBoxImya = new System.Windows.Forms.TextBox();
            this.textBoxOtchestvo = new System.Windows.Forms.TextBox();
            this.textBoxPochta = new System.Windows.Forms.TextBox();
            this.textBoxParol = new System.Windows.Forms.TextBox();
            this.buttonRegistraciya = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelImya
            // 
            this.labelImya.AutoSize = true;
            this.labelImya.Location = new System.Drawing.Point(19, 63);
            this.labelImya.Name = "labelImya";
            this.labelImya.Size = new System.Drawing.Size(29, 13);
            this.labelImya.TabIndex = 1;
            this.labelImya.Text = "Имя";
            // 
            // labelFamiliya
            // 
            this.labelFamiliya.AutoSize = true;
            this.labelFamiliya.Location = new System.Drawing.Point(19, 25);
            this.labelFamiliya.Name = "labelFamiliya";
            this.labelFamiliya.Size = new System.Drawing.Size(56, 13);
            this.labelFamiliya.TabIndex = 0;
            this.labelFamiliya.Text = "Фамилия";
            // 
            // labelOtchestvo
            // 
            this.labelOtchestvo.AutoSize = true;
            this.labelOtchestvo.Location = new System.Drawing.Point(19, 98);
            this.labelOtchestvo.Name = "labelOtchestvo";
            this.labelOtchestvo.Size = new System.Drawing.Size(54, 13);
            this.labelOtchestvo.TabIndex = 2;
            this.labelOtchestvo.Text = "Отчество";
            // 
            // labelPochta
            // 
            this.labelPochta.AutoSize = true;
            this.labelPochta.Location = new System.Drawing.Point(19, 141);
            this.labelPochta.Name = "labelPochta";
            this.labelPochta.Size = new System.Drawing.Size(37, 13);
            this.labelPochta.TabIndex = 3;
            this.labelPochta.Text = "Почта";
            // 
            // labelParol
            // 
            this.labelParol.AutoSize = true;
            this.labelParol.Location = new System.Drawing.Point(19, 189);
            this.labelParol.Name = "labelParol";
            this.labelParol.Size = new System.Drawing.Size(45, 13);
            this.labelParol.TabIndex = 4;
            this.labelParol.Text = "Пароль";
            // 
            // textBoxFamiliya
            // 
            this.textBoxFamiliya.Location = new System.Drawing.Point(90, 21);
            this.textBoxFamiliya.Name = "textBoxFamiliya";
            this.textBoxFamiliya.Size = new System.Drawing.Size(172, 20);
            this.textBoxFamiliya.TabIndex = 6;
            // 
            // textBoxImya
            // 
            this.textBoxImya.Location = new System.Drawing.Point(90, 56);
            this.textBoxImya.Name = "textBoxImya";
            this.textBoxImya.Size = new System.Drawing.Size(172, 20);
            this.textBoxImya.TabIndex = 7;
            // 
            // textBoxOtchestvo
            // 
            this.textBoxOtchestvo.Location = new System.Drawing.Point(90, 94);
            this.textBoxOtchestvo.Name = "textBoxOtchestvo";
            this.textBoxOtchestvo.Size = new System.Drawing.Size(172, 20);
            this.textBoxOtchestvo.TabIndex = 8;
            // 
            // textBoxPochta
            // 
            this.textBoxPochta.Location = new System.Drawing.Point(90, 137);
            this.textBoxPochta.Name = "textBoxPochta";
            this.textBoxPochta.Size = new System.Drawing.Size(172, 20);
            this.textBoxPochta.TabIndex = 9;
            // 
            // textBoxParol
            // 
            this.textBoxParol.Location = new System.Drawing.Point(90, 182);
            this.textBoxParol.Name = "textBoxParol";
            this.textBoxParol.Size = new System.Drawing.Size(172, 20);
            this.textBoxParol.TabIndex = 10;
            // 
            // buttonRegistraciya
            // 
            this.buttonRegistraciya.Location = new System.Drawing.Point(22, 224);
            this.buttonRegistraciya.Name = "buttonRegistraciya";
            this.buttonRegistraciya.Size = new System.Drawing.Size(240, 23);
            this.buttonRegistraciya.TabIndex = 12;
            this.buttonRegistraciya.Text = "Зарегистрироваться";
            this.buttonRegistraciya.UseVisualStyleBackColor = true;
            this.buttonRegistraciya.Click += new System.EventHandler(this.buttonRegistraciya_Click);
            // 
            // Registraciya
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.buttonRegistraciya);
            this.Controls.Add(this.textBoxParol);
            this.Controls.Add(this.textBoxPochta);
            this.Controls.Add(this.textBoxOtchestvo);
            this.Controls.Add(this.textBoxImya);
            this.Controls.Add(this.textBoxFamiliya);
            this.Controls.Add(this.labelParol);
            this.Controls.Add(this.labelPochta);
            this.Controls.Add(this.labelOtchestvo);
            this.Controls.Add(this.labelImya);
            this.Controls.Add(this.labelFamiliya);
            this.MaximumSize = new System.Drawing.Size(300, 300);
            this.MinimumSize = new System.Drawing.Size(300, 300);
            this.Name = "Registraciya";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registraciya";
            this.Load += new System.EventHandler(this.Registraciya_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelImya;
        private System.Windows.Forms.Label labelFamiliya;
        private System.Windows.Forms.Label labelOtchestvo;
        private System.Windows.Forms.Label labelPochta;
        private System.Windows.Forms.Label labelParol;
        private System.Windows.Forms.TextBox textBoxFamiliya;
        private System.Windows.Forms.TextBox textBoxImya;
        private System.Windows.Forms.TextBox textBoxOtchestvo;
        private System.Windows.Forms.TextBox textBoxPochta;
        private System.Windows.Forms.TextBox textBoxParol;
        private System.Windows.Forms.Button buttonRegistraciya;
    }
}