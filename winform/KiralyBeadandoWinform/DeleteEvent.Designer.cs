namespace KiralyBeadandoWinform
{
    partial class DeleteEvent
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
            id_input = new TextBox();
            label8 = new Label();
            msgbox = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // id_input
            // 
            id_input.CausesValidation = false;
            id_input.Location = new Point(118, 16);
            id_input.Name = "id_input";
            id_input.Size = new Size(64, 23);
            id_input.TabIndex = 35;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 19);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 34;
            label8.Text = "Esemény id";
            // 
            // msgbox
            // 
            msgbox.Location = new Point(12, 90);
            msgbox.Name = "msgbox";
            msgbox.Size = new Size(306, 48);
            msgbox.TabIndex = 38;
            // 
            // button1
            // 
            button1.Location = new Point(12, 55);
            button1.Name = "button1";
            button1.Size = new Size(123, 23);
            button1.TabIndex = 37;
            button1.Text = "esemény törlése";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // DeleteEvent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(326, 153);
            Controls.Add(msgbox);
            Controls.Add(button1);
            Controls.Add(id_input);
            Controls.Add(label8);
            Name = "DeleteEvent";
            Text = "DeleteEvent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox id_input;
        private Label label8;
        private Label msgbox;
        private Button button1;
    }
}