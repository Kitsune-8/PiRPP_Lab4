namespace Lab_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnGreet;
        private System.Windows.Forms.Button btnCalculateAge;
        private System.Windows.Forms.Label lblGreet1;
        private System.Windows.Forms.Label lblGreet2;
        private System.Windows.Forms.Label lblGreet3;
        private System.Windows.Forms.Label lblAge1;
        private System.Windows.Forms.Label lblAge2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblNote;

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
            this.btnGreet = new System.Windows.Forms.Button();
            this.btnCalculateAge = new System.Windows.Forms.Button();
            this.lblGreet1 = new System.Windows.Forms.Label();
            this.lblGreet2 = new System.Windows.Forms.Label();
            this.lblGreet3 = new System.Windows.Forms.Label();
            this.lblAge1 = new System.Windows.Forms.Label();
            this.lblAge2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // btnGreet
            this.btnGreet.Location = new System.Drawing.Point(30, 30);
            this.btnGreet.Name = "btnGreet";
            this.btnGreet.Size = new System.Drawing.Size(200, 40);
            this.btnGreet.TabIndex = 0;
            this.btnGreet.Text = "Показать приветствия";
            this.btnGreet.UseVisualStyleBackColor = true;
            this.btnGreet.Click += new System.EventHandler(this.btnGreet_Click);

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(30, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Приветствия:";

            // lblGreet1
            this.lblGreet1.AutoSize = true;
            this.lblGreet1.Location = new System.Drawing.Point(50, 120);
            this.lblGreet1.Name = "lblGreet1";
            this.lblGreet1.Size = new System.Drawing.Size(0, 13);
            this.lblGreet1.TabIndex = 2;

            // lblGreet2
            this.lblGreet2.AutoSize = true;
            this.lblGreet2.Location = new System.Drawing.Point(50, 150);
            this.lblGreet2.Name = "lblGreet2";
            this.lblGreet2.Size = new System.Drawing.Size(0, 13);
            this.lblGreet2.TabIndex = 3;

            // lblGreet3
            this.lblGreet3.AutoSize = true;
            this.lblGreet3.Location = new System.Drawing.Point(50, 180);
            this.lblGreet3.Name = "lblGreet3";
            this.lblGreet3.Size = new System.Drawing.Size(0, 13);
            this.lblGreet3.TabIndex = 4;

            // btnCalculateAge
            this.btnCalculateAge.Location = new System.Drawing.Point(30, 230);
            this.btnCalculateAge.Name = "btnCalculateAge";
            this.btnCalculateAge.Size = new System.Drawing.Size(200, 40);
            this.btnCalculateAge.TabIndex = 5;
            this.btnCalculateAge.Text = "Рассчитать возраст";
            this.btnCalculateAge.UseVisualStyleBackColor = true;
            this.btnCalculateAge.Click += new System.EventHandler(this.btnCalculateAge_Click);

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(30, 290);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "Результаты возраста:";

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(50, 320);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "1990 год рождения:";

            // lblAge1
            this.lblAge1.AutoSize = true;
            this.lblAge1.Location = new System.Drawing.Point(170, 320);
            this.lblAge1.Name = "lblAge1";
            this.lblAge1.Size = new System.Drawing.Size(0, 13);
            this.lblAge1.TabIndex = 8;

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(50, 350);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "2005 год рождения:";

            // lblAge2
            this.lblAge2.AutoSize = true;
            this.lblAge2.Location = new System.Drawing.Point(170, 350);
            this.lblAge2.Name = "lblAge2";
            this.lblAge2.Size = new System.Drawing.Size(0, 13);
            this.lblAge2.TabIndex = 10;

            // lblNote (новая поясняющая метка)
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.Gray;
            this.lblNote.Location = new System.Drawing.Point(30, 390);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(210, 15);
            this.lblNote.TabIndex = 11;
            this.lblNote.Text = "* Все расчёты выполнены для 2024 года";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 430);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblAge2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblAge1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCalculateAge);
            this.Controls.Add(this.lblGreet3);
            this.Controls.Add(this.lblGreet2);
            this.Controls.Add(this.lblGreet1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGreet);
            this.Name = "Form1";
            this.Text = "Калькулятор возраста и приветствия";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}