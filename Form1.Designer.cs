namespace Game
{
    partial class formscore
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
            this.components = new System.ComponentModel.Container();
            this.gamemenu = new System.Windows.Forms.FlowLayoutPanel();
            this.buttontime = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // gamemenu
            // 
            this.gamemenu.Location = new System.Drawing.Point(13, 13);
            this.gamemenu.Name = "gamemenu";
            this.gamemenu.Size = new System.Drawing.Size(707, 409);
            this.gamemenu.TabIndex = 0;
            // 
            // buttontime
            // 
            this.buttontime.Interval = 1000;
            this.buttontime.Tick += new System.EventHandler(this.buttontime_Tick);
            // 
            // formscore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 434);
            this.Controls.Add(this.gamemenu);
            this.Name = "formscore";
            this.Text = "0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel gamemenu;
        private System.Windows.Forms.Timer buttontime;
    }
}

