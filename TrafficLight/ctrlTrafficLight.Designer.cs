namespace CarAndTrafficLightGame.TrafficLight
{
    partial class ctrlTrafficLight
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picTrafficLight = new System.Windows.Forms.PictureBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.lblTimer = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picTrafficLight)).BeginInit();
            this.SuspendLayout();
            // 
            // picTrafficLight
            // 
            this.picTrafficLight.BackColor = System.Drawing.Color.Transparent;
            this.picTrafficLight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picTrafficLight.Image = global::CarAndTrafficLightGame.Properties.Resources.Green;
            this.picTrafficLight.Location = new System.Drawing.Point(0, 0);
            this.picTrafficLight.Name = "picTrafficLight";
            this.picTrafficLight.Size = new System.Drawing.Size(252, 325);
            this.picTrafficLight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picTrafficLight.TabIndex = 0;
            this.picTrafficLight.TabStop = false;
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.Red;
            this.lblTimer.Location = new System.Drawing.Point(201, 0);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(51, 55);
            this.lblTimer.TabIndex = 2;
            this.lblTimer.Text = "1";
            // 
            // ctrlTrafficLight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.picTrafficLight);
            this.Name = "ctrlTrafficLight";
            this.Size = new System.Drawing.Size(252, 325);
            ((System.ComponentModel.ISupportInitialize)(this.picTrafficLight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picTrafficLight;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Label lblTimer;
    }
}
