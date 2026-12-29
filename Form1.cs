using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarAndTrafficLightGame
{
    public partial class Form1 : Form
    {
        private Bitmap roadBitmap;
        float dashOffset;
        public Form1()
        {
            InitializeComponent();

            // مثال لمقاس العربية
            ctrlTrafficLight1.Size = new Size(200, 200);
            ctrlTrafficLight1.Left = (this.ClientSize.Width - ctrlTrafficLight1.Width) / 2;
            ctrlTrafficLight1.Top = this.ClientSize.Height - ctrlTrafficLight1.Height - 40;
            this.FormClosed += (s, e) => roadBitmap?.Dispose();
            // خلي العربية دايماً فوق الطريق
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            BuildStaticRoadBitmap();
            timer.Enabled = true;
            //picCar.BringToFront();
            ctrlTrafficLight1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            dashOffset += 0.03f;
            if (dashOffset >= 1f)
            {
                dashOffset -= 1f;
                
            }

            // إعادة رسم منطقة الخطوط فقط بدلاً من الفورم بالكامل
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            Rectangle laneDirtyRect = new Rectangle((w / 2) - 40, 0, 80, h);
            this.Invalidate(laneDirtyRect);
        }
        private void BuildStaticRoadBitmap()
        {
            roadBitmap?.Dispose();

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            roadBitmap = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(roadBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color grassColor = Color.FromArgb(46, 125, 50);
                Color asphaltColor = Color.FromArgb(52, 56, 60);
                Color curbColor = Color.FromArgb(245, 190, 50);
                Color shoulderColor = Color.FromArgb(90, 94, 98);

                g.Clear(grassColor);

                int topWidth = 220;
                int bottomWidth = 760;
                int topY = 0;
                int bottomY = h;
                int centerX = w / 2;

                Point[] shoulderPoints =
                {
                    new Point(centerX - (topWidth / 2) - 10, topY),
                    new Point(centerX + (topWidth / 2) + 10, topY),
                    new Point(centerX + (bottomWidth / 2) + 30, bottomY),
                    new Point(centerX - (bottomWidth / 2) - 30, bottomY)
                };
                using (Brush shoulderBrush = new SolidBrush(shoulderColor))
                    g.FillPolygon(shoulderBrush, shoulderPoints);

                Point[] roadPoints =
                {
                    new Point(centerX - (topWidth / 2), topY),
                    new Point(centerX + (topWidth / 2), topY),
                    new Point(centerX + (bottomWidth / 2), bottomY),
                    new Point(centerX - (bottomWidth / 2), bottomY)
                };
                using (Brush roadBrush = new SolidBrush(asphaltColor))
                    g.FillPolygon(roadBrush, roadPoints);

                using (Pen sideLinePen = new Pen(curbColor, 8))
                {
                    g.DrawLine(sideLinePen,
                        centerX - (topWidth / 2) + 8, topY,
                        centerX - (bottomWidth / 2) + 25, bottomY);

                    g.DrawLine(sideLinePen,
                        centerX + (topWidth / 2) - 8, topY,
                        centerX + (bottomWidth / 2) - 25, bottomY);
                }
            }
        }
        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (roadBitmap != null)
            {
                g.DrawImageUnscaled(roadBitmap, 0, 0);
            }
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            int topY = 0;
            int bottomY = h;
            int centerX = w / 2;

            // 4. (اختياري) خط متقطع تجريبي في النص عشان تتأكد من الشكل قبل ما تحركه
            // لو هتحرك الخطوط بـ PictureBox أو Panel امسح الجزء ده
            using (Brush whiteBrush = new SolidBrush(Color.WhiteSmoke))
            {
                int dashCount = 6;
                for (int i = 0; i < dashCount; i++)
                {
                    float t = ((float)i / dashCount + dashOffset) % 1f; // نسبة القرب من 0 (فوق) إلى 1 (تحت)
                    int dashY = (int)(topY + t * (bottomY - topY));
                    int dashW = (int)(6 + t * 14);  // العرض بيكبر كل ما ينزل
                    int dashH = (int)(25 + t * 60); // الطول بيكبر كل ما ينزل
                    g.FillRectangle(whiteBrush, centerX - (dashW / 2), dashY, dashW, dashH);
                }
            }
        }

        private void ctrlTrafficLight1_Load(object sender, EventArgs e)
        {

        }
    }
}

