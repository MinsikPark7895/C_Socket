namespace 가상로봇팔제어
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.pbCanvas = new System.Windows.Forms.PictureBox();
            this.tbJoint1 = new System.Windows.Forms.TrackBar();
            this.tbJoint2 = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbJoint1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbJoint2)).BeginInit();
            this.SuspendLayout();
            // 
            // pbCanvas
            // 
            this.pbCanvas.BackColor = System.Drawing.SystemColors.Desktop;
            this.pbCanvas.Location = new System.Drawing.Point(43, 39);
            this.pbCanvas.Name = "pbCanvas";
            this.pbCanvas.Size = new System.Drawing.Size(714, 289);
            this.pbCanvas.TabIndex = 0;
            this.pbCanvas.TabStop = false;
            this.pbCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pbCanvas_Paint);
            // 
            // tbJoint1
            // 
            this.tbJoint1.Location = new System.Drawing.Point(426, 360);
            this.tbJoint1.Maximum = 180;
            this.tbJoint1.Minimum = -180;
            this.tbJoint1.Name = "tbJoint1";
            this.tbJoint1.Size = new System.Drawing.Size(331, 56);
            this.tbJoint1.TabIndex = 1;
            this.tbJoint1.Scroll += new System.EventHandler(this.tbJoint1_Scroll);
            // 
            // tbJoint2
            // 
            this.tbJoint2.Location = new System.Drawing.Point(426, 448);
            this.tbJoint2.Maximum = 180;
            this.tbJoint2.Minimum = -180;
            this.tbJoint2.Name = "tbJoint2";
            this.tbJoint2.Size = new System.Drawing.Size(331, 56);
            this.tbJoint2.TabIndex = 2;
            this.tbJoint2.Scroll += new System.EventHandler(this.tbJoint2_Scroll);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 541);
            this.Controls.Add(this.tbJoint2);
            this.Controls.Add(this.tbJoint1);
            this.Controls.Add(this.pbCanvas);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbJoint1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbJoint2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbCanvas;
        private System.Windows.Forms.TrackBar tbJoint1;
        private System.Windows.Forms.TrackBar tbJoint2;
    }
}

