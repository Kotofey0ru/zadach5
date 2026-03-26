
namespace zadach5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxOutput;
        private System.Windows.Forms.Button buttonRunTasks;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupBoxTasks;
        private System.Windows.Forms.Label labelStatus;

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
            this.textBoxOutput = new System.Windows.Forms.TextBox();
            this.buttonRunTasks = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.groupBoxTasks = new System.Windows.Forms.GroupBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.groupBoxTasks.SuspendLayout();
            this.SuspendLayout();

            // textBoxOutput
            this.textBoxOutput.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxOutput.Location = new System.Drawing.Point(12, 95);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Name = "textBoxOutput";
            this.textBoxOutput.ReadOnly = true;
            this.textBoxOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOutput.Size = new System.Drawing.Size(760, 450);
            this.textBoxOutput.TabIndex = 0;

            // buttonRunTasks
            this.buttonRunTasks.BackColor = System.Drawing.Color.LightBlue;
            this.buttonRunTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRunTasks.Location = new System.Drawing.Point(12, 45);
            this.buttonRunTasks.Name = "buttonRunTasks";
            this.buttonRunTasks.Size = new System.Drawing.Size(760, 40);
            this.buttonRunTasks.TabIndex = 1;
            this.buttonRunTasks.Text = "▶ ВЫПОЛНИТЬ ВСЕ ЗАДАЧИ";
            this.buttonRunTasks.UseVisualStyleBackColor = false;
            this.buttonRunTasks.Click += new System.EventHandler(this.ButtonRunTasks_Click);

            // labelTitle
            this.labelTitle.AutoSize = false;
            this.labelTitle.BackColor = System.Drawing.Color.LightGray;
            this.labelTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(12, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(760, 30);
            this.labelTitle.TabIndex = 2;
            this.labelTitle.Text = "📚 РЕШЕНИЕ ЗАДАЧ C# - КЛАССЫ И ОБЪЕКТЫ";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // groupBoxTasks
            this.groupBoxTasks.Controls.Add(this.labelStatus);
            this.groupBoxTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxTasks.Location = new System.Drawing.Point(12, 550);
            this.groupBoxTasks.Name = "groupBoxTasks";
            this.groupBoxTasks.Size = new System.Drawing.Size(760, 50);
            this.groupBoxTasks.TabIndex = 3;
            this.groupBoxTasks.TabStop = false;
            this.groupBoxTasks.Text = "Информация";

            // labelStatus
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelStatus.Location = new System.Drawing.Point(6, 22);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(483, 15);
            this.labelStatus.TabIndex = 0;
            this.labelStatus.Text = "✅ Задачи: 1. Книга | 2. Студент | 3. Автомобиль | 4. Треугольник | 5. Точка";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 611);
            this.Controls.Add(this.groupBoxTasks);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonRunTasks);
            this.Controls.Add(this.textBoxOutput);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Решение задач C# - Классы и объекты";
            this.groupBoxTasks.ResumeLayout(false);
            this.groupBoxTasks.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
