namespace WinFormsApp1
{
    partial class MainForm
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
            myLv = new ListView();
            btnChoose = new Button();
            SuspendLayout();
            // 
            // myLv
            // 
            myLv.Location = new Point(12, 69);
            myLv.Name = "myLv";
            myLv.Size = new Size(671, 357);
            myLv.TabIndex = 0;
            myLv.UseCompatibleStateImageBehavior = false;
            // 
            // btnChoose
            // 
            btnChoose.Location = new Point(12, 12);
            btnChoose.Name = "btnChoose";
            btnChoose.Size = new Size(176, 50);
            btnChoose.TabIndex = 1;
            btnChoose.Text = "Обрати";
            btnChoose.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnChoose);
            Controls.Add(myLv);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListView myLv;
        private Button btnChoose;
    }
}
