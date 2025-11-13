using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace tc_staff_draw
{
    /// <summary>
    /// スタフ設定を管理するためのクラス
    /// </summary>
    public partial class StaffSetting
    {
        public string[] OnDiaCsv;
        public string ThemeFile;

        [XmlIgnore]
        public StaffTheme Theme;

        public StaffSetting() { }

        public StaffSetting(string filename)
        {
            XmlSerializer serializer;
            StreamReader reader;

            // StaffSetting.xml の読み取り
            serializer = new XmlSerializer(typeof(StaffSetting));
            reader = new StreamReader(filename);
            StaffSetting setting = (StaffSetting)serializer.Deserialize(reader);
            reader.Close();

            OnDiaCsv = setting.OnDiaCsv;
            ThemeFile = setting.ThemeFile;

            // StaffThemeに記載されたテーマファイルを読み取り
            serializer = new XmlSerializer(typeof(StaffTheme));
            reader = new StreamReader(ThemeFile);
            Theme = (StaffTheme) serializer.Deserialize(reader);
            reader.Close();
        }

    }

}
