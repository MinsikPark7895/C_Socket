using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 가상로봇팔제어
{
    public partial class Form1 : Form
    {
        // 로봇 팔의 길이
        private const int link1length = 100;
        private const int link2length = 80;

        // 로봇 팔의 시작점
        private PointF basePoint = new PointF(150, 250);

        public Form1()
        {
            InitializeComponent();
            tbJoint1.Value = -90;
            tbJoint2.Value = 90;
            this.pbCanvas.Invalidate();
        }

        private void pbCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // radian transformation
            double angle1Rad = tbJoint1.Value * Math.PI / 180.0;
            double angle2Rad = tbJoint2.Value * Math.PI / 180.0;

            // first joint coordinate
            PointF joint1Point = new PointF(
                basePoint.X + link1length * (float)Math.Cos(angle1Rad),
                basePoint.Y + link1length * (float)Math.Sin(angle1Rad)
                );

            // second joint
            PointF endPoint = new PointF(
                joint1Point.X + link2length * (float)Math.Cos(angle2Rad),


                joint1Point.Y + link2length * (float)Math.Sin(angle2Rad)
                );

            Pen linKPen = new Pen(Color.White, 10);
            g.DrawLine(linKPen, basePoint, joint1Point);
            g.DrawLine(linKPen, joint1Point, endPoint);

            g.FillEllipse(Brushes.Red, basePoint.X - 5, basePoint.Y - 5, 10, 10);
            g.FillEllipse(Brushes.Red, joint1Point.X - 5, joint1Point.Y - 5, 10, 10);
            g.FillEllipse(Brushes.Yellow, endPoint.X - 5, endPoint.Y - 5, 30, 30);
                
        }

        private void tbJoint1_Scroll(object sender, EventArgs e)
        {
            this.pbCanvas.Invalidate();

        }

     

        private void tbJoint2_Scroll(object sender, EventArgs e)
        {
            this.pbCanvas.Invalidate();
        }
    }
}
