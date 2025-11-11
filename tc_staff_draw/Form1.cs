using System.Drawing;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace tc_staff_draw
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            BufferedGraphics buffer = BufferedGraphicsManager.Current.Allocate(CreateGraphics(), DisplayRectangle);
            StaffDraw draw = new StaffDraw();

            draw.Design = StaffDesign.TypeC;
            draw.Data = StaffData._1585C;

            draw.DrawAll(buffer);
            buffer.Render();
        }
    }
}
