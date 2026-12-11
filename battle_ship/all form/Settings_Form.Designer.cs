namespace battle_ship
{
    partial class Settings_Form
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
            this.checkBoxEasy = new System.Windows.Forms.CheckBox();
            this.checkBoxMedium = new System.Windows.Forms.CheckBox();
            this.checkBoxHard = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // checkBoxEasy
            // 
            this.checkBoxEasy.AutoSize = true;
            this.checkBoxEasy.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxEasy.Location = new System.Drawing.Point(13, 70);
            this.checkBoxEasy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.checkBoxEasy.Name = "checkBoxEasy";
            this.checkBoxEasy.Size = new System.Drawing.Size(114, 33);
            this.checkBoxEasy.TabIndex = 0;
            this.checkBoxEasy.Text = "Легкий";
            this.checkBoxEasy.UseVisualStyleBackColor = true;
            this.checkBoxEasy.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBoxMedium
            // 
            this.checkBoxMedium.AutoSize = true;
            this.checkBoxMedium.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxMedium.Location = new System.Drawing.Point(298, 70);
            this.checkBoxMedium.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.checkBoxMedium.Name = "checkBoxMedium";
            this.checkBoxMedium.Size = new System.Drawing.Size(136, 33);
            this.checkBoxMedium.TabIndex = 1;
            this.checkBoxMedium.Text = "Средний";
            this.checkBoxMedium.UseVisualStyleBackColor = true;
            this.checkBoxMedium.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // checkBoxHard
            // 
            this.checkBoxHard.AutoSize = true;
            this.checkBoxHard.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxHard.Location = new System.Drawing.Point(622, 70);
            this.checkBoxHard.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.checkBoxHard.Name = "checkBoxHard";
            this.checkBoxHard.Size = new System.Drawing.Size(141, 33);
            this.checkBoxHard.TabIndex = 2;
            this.checkBoxHard.Text = "Тяжелый";
            this.checkBoxHard.UseVisualStyleBackColor = true;
            this.checkBoxHard.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(7, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(336, 33);
            this.label1.TabIndex = 3;
            this.label1.Text = "Выберите уровень бота";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(549, 302);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(215, 63);
            this.button1.TabIndex = 4;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Settings_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 377);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkBoxHard);
            this.Controls.Add(this.checkBoxMedium);
            this.Controls.Add(this.checkBoxEasy);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Settings_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings_Form";
            this.Load += new System.EventHandler(this.Settings_Form_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBoxEasy;
        private System.Windows.Forms.CheckBox checkBoxMedium;
        private System.Windows.Forms.CheckBox checkBoxHard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}