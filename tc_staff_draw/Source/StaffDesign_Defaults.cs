using System.Drawing;
using System.Drawing.Printing;

namespace tc_staff_draw
{
    public partial struct StaffDesign
    {
        /// <summary>
        /// 準急(C)の設定
        /// </summary>
        public static StaffDesign TypeC => new StaffDesign() { 

            Globals = new Global()
            {
                BackColor = Color.Black,
                LineColor = Color.Yellow,
                FontColor = Color.Yellow,
                Font = new Font("MS Gothic", 12),
                Size = new Size(400, 600),
                Margin = new Size(10, 10),
            },

            Titles = new Title()
            {
                Size = new Size(200, 100)
            },

            TrainTypes = new TrainType()
            {
                BackColor = Color.Blue,
                FontColor = Color.White,
                Font = new Font("MS Gothic", 64),
                Size = new Size(200, 100)
            },

            TimeTables = new Timetable()
            {
                BackColorStopStation = Color.Blue,
                FontColorStopStation = Color.White,
                FontStopStation = new Font("MS Gothic", 12),

                BackColorTransitStation = Color.Black,
                FontColorTransitStation = Color.Yellow,   
                FontTransitStation = new Font("MS Gothic", 12),
                
                Height = 20,
                WidthStation = 80,
                WidthTime = 25,
                WidthSup1 = 80,
                WidthSup2 = 200,
            },
        };
    }
}