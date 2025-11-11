using System.Drawing;

namespace tc_staff_draw
{
    public class StaffDraw
    {

        /// <summary>
        /// スタフのデザインに関する設定
        /// </summary>
        public StaffDesign Design { get; set; }

        /// <summary>
        /// スタフの情報
        /// </summary>
        public StaffData Data { get; set; }

        /// <summary>
        /// グラフィックスバッファーにスタフを描画する
        /// </summary>
        /// <param name="buffer">描画先のグラフィックスバッファー</param>
        public void DrawAll(BufferedGraphics buffer)
        {
            DrawBackGround(buffer);
            DrawTitle(buffer);
            DrawTrainType(buffer);
            DrawTimeTable(buffer);
        }






        /// <summary>
        /// 背景色と枠の描画
        /// </summary>
        private void DrawBackGround(BufferedGraphics buffer)
        {
            buffer.Graphics.Clear(Design.Globals.BackColor);
            buffer.Graphics.DrawRectangle(
                new Pen(Design.Globals.LineColor),
                new Rectangle(
                    Design.Globals.Margin.Width,
                    Design.Globals.Margin.Height,
                    Design.Globals.Size.Width,
                    Design.Globals.Size.Height
                    )
                );
        }

        /// <summary>
        /// 左上の列車情報の描画
        /// </summary>
        private void DrawTitle(BufferedGraphics buffer)
        {
            Rectangle rect = new Rectangle(
                    Design.Globals.Margin.Width,
                    Design.Globals.Margin.Height,
                    Design.Titles.Size.Width,
                    Design.Titles.Size.Height);

            buffer.Graphics.DrawRectangle(new Pen(Design.Globals.LineColor), rect);

            for (int i = 0; i < Data.Titles.Length; i++)
            {
                buffer.Graphics.DrawString(Data.Titles[i], Design.Globals.Font, new SolidBrush(Design.Globals.FontColor), rect.X, rect.Y + Design.Globals.Font.Height * i);
            }
        }

        /// <summary>
        /// 右上の列車種別の描画
        /// </summary>
        private void DrawTrainType(BufferedGraphics buffer)
        {
            Rectangle rect = new Rectangle(
                    Design.Globals.Margin.Width + Design.Titles.Size.Width,
                    Design.Globals.Margin.Height,
                    Design.TrainTypes.Size.Width,
                    Design.TrainTypes.Size.Height);

            buffer.Graphics.DrawRectangle(new Pen(Design.Globals.LineColor), rect);

            buffer.Graphics.FillRectangle(new SolidBrush(Design.TrainTypes.BackColor), InnerRectangle(rect));

            buffer.Graphics.DrawString(Data.TrainType, Design.TrainTypes.Font, new SolidBrush(Design.TrainTypes.FontColor), rect.X, rect.Y);
        }

        /// <summary>
        /// タイムテーブルの描画
        /// </summary>
        private void DrawTimeTable(BufferedGraphics buffer)
        {
            Rectangle rect;
            SolidBrush brush_fill, brush_text;
            Font font;
            Pen pen_line = new Pen(Design.Globals.LineColor);

            int pos_x = Design.Globals.Margin.Width;
            int pos_y = Design.Globals.Margin.Height + Design.Titles.Size.Height;
            int height;

            for (int i = 0; i < Data.TimeTables.Length; i++)
            {
                pos_x = Design.Globals.Margin.Width;
                height = CalcTimeTableHeight(Data.TimeTables[i], Design.TimeTables);

                // 駅名（左から1番目）
                rect = new Rectangle(pos_x, pos_y, Design.TimeTables.WidthStation, height);
                buffer.Graphics.DrawRectangle(pen_line, rect);
                if (Data.TimeTables[i].Stop)
                {
                    brush_fill = new SolidBrush(Design.TimeTables.BackColorStopStation);
                    brush_text = new SolidBrush(Design.TimeTables.FontColorStopStation);
                    font = Design.TimeTables.FontStopStation;
                }
                else
                {
                    brush_fill = new SolidBrush(Design.TimeTables.BackColorTransitStation);
                    brush_text = new SolidBrush(Design.TimeTables.FontColorTransitStation);
                    font = Design.TimeTables.FontTransitStation;
                }
                buffer.Graphics.FillRectangle(brush_fill, InnerRectangle(rect));
                buffer.Graphics.DrawString(Data.TimeTables[i].Station, font, brush_text, InnerRectangle(rect));
                pos_x += rect.Width;


                brush_text = new SolidBrush(Design.Globals.LineColor);

                // 時間（左から2,3,4番目）
                for (int j = 0; j < 3; j++)
                {
                    rect = new Rectangle(pos_x, pos_y, Design.TimeTables.WidthTime, height);
                    buffer.Graphics.DrawRectangle(pen_line, rect);

                    int ofs_y = 0;
                    for (int k = 0; k < 2; k++)
                    {
                        string[] hms;

                        if (k == 0)
                        {
                            hms = Data.TimeTables[i].ArrivalTime;
                        }
                        else
                        {
                            hms = Data.TimeTables[i].DepatureTime;
                        }

                        if (hms[0] != "" || hms[1] != "" || hms[2] != "")
                        {
                            rect = new Rectangle(pos_x, pos_y + ofs_y, Design.TimeTables.WidthTime, height);
                            buffer.Graphics.DrawString(hms[j], font, brush_text, InnerRectangle(rect));
                            ofs_y += Design.TimeTables.Height;
                        }
                    }
                    pos_x += rect.Width;
                }

                // 着発番線等（左から5番目）
                rect = new Rectangle(pos_x, pos_y, Design.TimeTables.WidthSup1, height);
                buffer.Graphics.DrawRectangle(pen_line, rect);
                buffer.Graphics.DrawString(Data.TimeTables[i].Supplement1, font, brush_text, InnerRectangle(rect));
                pos_x += rect.Width;

                // 入替時刻等（左から6番目）
                rect = new Rectangle(pos_x, pos_y, Design.TimeTables.WidthSup2, height);
                buffer.Graphics.DrawString(Data.TimeTables[i].Supplement2, font, brush_text, InnerRectangle(rect));
                pos_x += rect.Width;

                pos_y += rect.Height;
            }

        }

        /// <summary>
        /// 枠の内側の領域を返す
        /// </summary>
        private Rectangle InnerRectangle(Rectangle rect)
        {
            return new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 1, rect.Height - 1);
        }

        /// <summary>
        /// タイムテーブルの各要素の高さを決定する
        /// </summary>
        private int CalcTimeTableHeight(StaffData.TimeTable table, StaffDesign.Timetable rule)
        {
            int height = rule.Height;

            if (table.Station == "")
            {
                height /= 2;
            }
            else if ((table.ArrivalTime[0] != "" || table.ArrivalTime[1] != "" || table.ArrivalTime[2] != "")
                     && (table.DepatureTime[0] != "" || table.DepatureTime[1] != "" || table.DepatureTime[2] != ""))
            {
                height *= 2;
            }

            return height;
        }
    }
}