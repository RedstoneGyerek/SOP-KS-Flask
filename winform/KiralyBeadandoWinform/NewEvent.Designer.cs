namespace KiralyBeadandoWinform
{
    partial class NewEvent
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
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            org_input = new TextBox();
            title_input = new TextBox();
            desc_input = new TextBox();
            type_input = new TextBox();
            date_input = new TextBox();
            stime_input = new TextBox();
            label6 = new Label();
            etime_input = new TextBox();
            label7 = new Label();
            msgbox = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 362);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "ok";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 1;
            label1.Text = "Szervező kód";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 69);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 2;
            label2.Text = "Cím";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 114);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 3;
            label3.Text = "Leírás";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 163);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 4;
            label4.Text = "Típus";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 213);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 5;
            label5.Text = "Dátum";
            // 
            // org_input
            // 
            org_input.CausesValidation = false;
            org_input.Location = new Point(118, 23);
            org_input.Name = "org_input";
            org_input.Size = new Size(195, 23);
            org_input.TabIndex = 6;
            // 
            // title_input
            // 
            title_input.CausesValidation = false;
            title_input.Location = new Point(118, 66);
            title_input.Name = "title_input";
            title_input.Size = new Size(195, 23);
            title_input.TabIndex = 7;
            // 
            // desc_input
            // 
            desc_input.CausesValidation = false;
            desc_input.Location = new Point(118, 111);
            desc_input.Name = "desc_input";
            desc_input.Size = new Size(195, 23);
            desc_input.TabIndex = 8;
            // 
            // type_input
            // 
            type_input.CausesValidation = false;
            type_input.Location = new Point(118, 160);
            type_input.Name = "type_input";
            type_input.Size = new Size(195, 23);
            type_input.TabIndex = 9;
            // 
            // date_input
            // 
            date_input.CausesValidation = false;
            date_input.Location = new Point(118, 210);
            date_input.Name = "date_input";
            date_input.PlaceholderText = "YYYY-MM-DD";
            date_input.Size = new Size(128, 23);
            date_input.TabIndex = 10;
            // 
            // stime_input
            // 
            stime_input.CausesValidation = false;
            stime_input.Location = new Point(118, 264);
            stime_input.Name = "stime_input";
            stime_input.PlaceholderText = "00:00";
            stime_input.Size = new Size(64, 23);
            stime_input.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 267);
            label6.Name = "label6";
            label6.Size = new Size(88, 15);
            label6.TabIndex = 11;
            label6.Text = "Kezdés időpont";
            // 
            // etime_input
            // 
            etime_input.CausesValidation = false;
            etime_input.Location = new Point(118, 317);
            etime_input.Name = "etime_input";
            etime_input.PlaceholderText = "00:00";
            etime_input.Size = new Size(64, 23);
            etime_input.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 320);
            label7.Name = "label7";
            label7.Size = new Size(100, 15);
            label7.TabIndex = 13;
            label7.Text = "Befejezés időpont";
            // 
            // msgbox
            // 
            msgbox.Location = new Point(12, 401);
            msgbox.Name = "msgbox";
            msgbox.Size = new Size(306, 48);
            msgbox.TabIndex = 15;
            // 
            // NewEvent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 463);
            Controls.Add(msgbox);
            Controls.Add(etime_input);
            Controls.Add(label7);
            Controls.Add(stime_input);
            Controls.Add(label6);
            Controls.Add(date_input);
            Controls.Add(type_input);
            Controls.Add(desc_input);
            Controls.Add(title_input);
            Controls.Add(org_input);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "NewEvent";
            Text = "NewEvent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox org_input;
        private TextBox title_input;
        private TextBox desc_input;
        private TextBox type_input;
        private TextBox date_input;
        private TextBox stime_input;
        private Label label6;
        private TextBox etime_input;
        private Label label7;
        private Label msgbox;
    }
}