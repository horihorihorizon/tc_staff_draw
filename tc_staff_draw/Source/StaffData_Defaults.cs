using System.Drawing;

namespace tc_staff_draw
{
    /// <summary>
    /// スタフの内容に関する構造体
    /// </summary>
    public partial struct StaffData
    {
        /// <summary>
        /// 1585Cのスタフ情報
        /// </summary>
        public static StaffData _1585C => new StaffData() 
        {
            Titles = new string[5]
            {
                "大道寺列車区",
                "　　列車番号　　1585C",
                "　　　　種別　　準急",
                "　　　　行先　　館浜",
                "　　　　備考",
            },

            TrainType = "準急",

            TimeTables = new TimeTable[10]
            {
                new TimeTable(){ Station = "大道寺",       ArrivalTime = new string[] { "  ","入","換"}, DepatureTime = new string[] { "15","22","00"}, Supplement1 = "④▶"   , Supplement2 = "入替開始：15：16：30" , Stop = true  },
                new TimeTable(){ Station = "（江原　信）", ArrivalTime = new string[] { ""  ,""  ,""  }, DepatureTime = new string[] { ""  ,"22","40"}, Supplement1 = ""      , Supplement2 = ""                     , Stop = false },
                new TimeTable(){ Station = "江ノ原",       ArrivalTime = new string[] { ""  ,""  ,""  }, DepatureTime = new string[] { ""  ,"24","00"}, Supplement1 = ""      , Supplement2 = ""                     , Stop = true  },
                new TimeTable(){ Station = "新野崎",       ArrivalTime = new string[] { ""  ,"25","45"}, DepatureTime = new string[] { ""  ,"26","15"}, Supplement1 = "◀③"   , Supplement2 = ""                     , Stop = true  },
                new TimeTable(){ Station = "",             ArrivalTime = new string[] { ""  ,""  ,""  }, DepatureTime = new string[] { ""  ,""  ,""  }, Supplement1 = ""      , Supplement2 = ""                     , Stop = false },
                new TimeTable(){ Station = "浜園",         ArrivalTime = new string[] { ""  ,"29","00"}, DepatureTime = new string[] { ""  ,"29","30"}, Supplement1 = ""      , Supplement2 = ""                     , Stop = true  },
                new TimeTable(){ Station = "（津崎）",     ArrivalTime = new string[] { ""  ,""  ,""  }, DepatureTime = new string[] { ""  ,"30","45"}, Supplement1 = "③"    , Supplement2 = ""                     , Stop = false },
                new TimeTable(){ Station = "",             ArrivalTime = new string[] { ""  ,""  ,""  }, DepatureTime = new string[] { ""  ,""  ,""  }, Supplement1 = ""      , Supplement2 = ""                     , Stop = false },
                new TimeTable(){ Station = "駒野",         ArrivalTime = new string[] { ""  ,"34","50"}, DepatureTime = new string[] { ""  ,"35","20"}, Supplement1 = "◀③"   , Supplement2 = ""                     , Stop = true  },
                new TimeTable(){ Station = "館浜",         ArrivalTime = new string[] { ""  ,""  ,""  }, DepatureTime = new string[] { "15","38","10"}, Supplement1 = "③(4)▶", Supplement2 = ""                     , Stop = true  },
            },
        };
    }
}