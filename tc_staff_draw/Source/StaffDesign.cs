using System.Drawing;

namespace tc_staff_draw
{
    /// <summary>
    /// スタフのデザイン（色、フォント、サイズ）に関する設定の構造体
    /// </summary>
    public partial struct StaffDesign
    {
        /// <summary>
        /// スタフ全体に適用される設定の構造体
        /// </summary>
        public struct Global
        {
            /// <summary>
            /// 背景色
            /// </summary>
            public Color BackColor { get; set; }

            /// <summary>
            /// 線の色
            /// </summary>
            public Color LineColor { get; set; }

            /// <summary>
            /// 文字色
            /// </summary>
            public Color FontColor { get; set; }

            /// <summary>
            /// フォント
            /// </summary>
            public Font Font { get; set; }

            /// <summary>
            /// 外枠のサイズ
            /// </summary>
            public Size Size { get; set; }

            /// <summary>
            /// 外枠の余白
            /// </summary>
            public Size Margin { get; set; }

        }

        /// <summary>
        /// （左上）タイトル欄に関する設定の構造体
        /// </summary>
        public struct Title
        {
            /// <summary>
            /// 枠のサイズ
            /// </summary>
            public Size Size { get; set; }
        }

        /// <summary>
        /// （右上）種別欄に関する設定の構造体
        /// </summary>
        public struct TrainType
        {
            /// <summary>
            /// 背景色
            /// </summary>
            public Color BackColor { get; set; }

            /// <summary>
            /// 文字色
            /// </summary>
            public Color FontColor { get; set; }

            /// <summary>
            /// フォント
            /// </summary>
            public Font Font { get; set; }

            /// <summary>
            /// 枠のサイズ
            /// </summary>
            public Size Size { get; set; }
        }

        /// <summary>
        /// タイムテーブル欄に関する設定の構造体
        /// </summary>
        public struct Timetable
        {
            /// <summary>
            /// 停車駅の背景色
            /// </summary>
            public Color BackColorStopStation { get; set; }

            /// <summary>
            /// 停車駅の文字色
            /// </summary>
            public Color FontColorStopStation { get; set; }

            /// <summary>
            /// 停車駅のフォント
            /// </summary>
            public Font FontStopStation { get; set; }

            /// <summary>
            /// 通過駅の背景色
            /// </summary>
            public Color BackColorTransitStation { get; set; }

            /// <summary>
            /// 通過駅の文字色
            /// </summary>
            public Color FontColorTransitStation { get; set; }

            /// <summary>
            /// 通過駅のフォント
            /// </summary>
            public Font FontTransitStation { get; set; }

            /// <summary>
            /// 1行あたりの高さ
            /// </summary>
            public int Height { get; set; }

            /// <summary>
            /// （左から1番目）駅名欄の横幅
            /// </summary>
            public int WidthStation { get; set; }

            /// <summary>
            /// （左から2,3,4番目）時分秒欄のそれぞれの横幅
            /// </summary>
            public int WidthTime { get; set; }

            /// <summary>
            /// （左から5番目）番線等を書く欄の横幅
            /// </summary>
            public int WidthSup1 { get; set; }

            /// <summary>
            /// （一番右）入替時間等を書く欄の横幅
            /// </summary>
            public int WidthSup2 { get; set; }
        }

        /// <summary>
        /// スタフ全体に適用される設定
        /// </summary>
        public Global Globals { get; set; }

        /// <summary>
        /// （左上）タイトル欄に関する設定
        /// </summary>
        public Title Titles { get; set; }

        /// <summary>
        /// （右上）種別欄に関する設定の構造体
        /// </summary>
        public TrainType TrainTypes { get; set; }

        /// <summary>
        /// タイムテーブル欄に関する設定の構造体
        /// </summary>
        public Timetable TimeTables { get; set; }
    }
}

