# tc_staff_draw (Digital Staff)

OuDia2で出力したCSV形式のダイヤ情報を読み込んで、スタフを表示するソフトです。  

## 使い方

親アプリケーションには、次のソースコードを追加する必要があります。  
* DigitalStaff.cs
* DigitalStaff.Designer.cs
* DigitalStaff.resx
* StaffData.cs
* StaffDataConv.cs
* StaffDesign.cs
* StaffDraw.cs
* StaffSetting.cs

以下の設定ファイルも、exeと一緒に出力するように設定してください。  
* StaffSetting.xml
* StaffTheme_Dark.xml
* StaffTheme_White.xml

※CSVファイルはこのリポジトリには包含されていません。  

例えば、1049列車のスタフを表示させたい場合、次のように記述します。  
```cs
// スタフを開き、1049列車の情報を表示する
DigitalStaff form = new DigitalStaff();
form.LoadStaff("1049");
form.Show();
```

ウィンドウ表示中にスタフを変更する場合、次のコードで差し替わるはずです。  
(動作確認してない)  
```cs
// 1019A列車のスタフに変更する
form.LoadStaff("1019A");
```

表示中のスタフの内容を手動で書き換える場合、次のようにすれば変更できるはずです。  
(動作確認してない)
```cs
// 上から1番目の駅の着発番線を②に書き換える
StaffData data = form.StaffData;
data.TimeTables[1].Supplement1 = "②";
form.StaffData = data;
form.DrawAll();
```

## 設定ファイルについて  
`StaffSetting.xml` には、次の2つの要素があります。  
* \<OuDiaCsv\>  
* \<ThemeFile\> 

`OuDiaCsv` には、OnDia2で出力したCSVファイルの相対パスを指定します。  
次のように記述することで、複数のCSVを読み込む事ができます。
```xml
  <OuDiaCsv>  
    <string>dia1.csv</string>  
	<string>dia2.csv</string>  
  </OuDiaCsv>
```
`ThemeFile` には、配色テーマが記述されているxmlファイルの相対パスを指定します。  
このファイルを変更することで、白背景に黒字、黒背景に白地など、スタフの配色を変更する事ができます。

`<GlobalColors>` はスタフ全体、  
`<TypeNColors>` ～ `<TypeZColors>` 各列車種別固有の配色です。

## 作業中の内容  
* スタフの拡大・縮小が出来るようにする
