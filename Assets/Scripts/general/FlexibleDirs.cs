using UnityEngine;

/// <summary>
/// 自由に変更可能なディレクトリーのパスを代入するためのクラス
/// </summary>
public class FlexibleDirs
{
    //ゲームが保存されるディレクトリ    
    [FlexiblePath(FlexiblePathCategory.Path)]
    public string GameFilePath = "dd\\GFP";
    //jsonFileが保存されるディレクトリ
    [FlexiblePath(FlexiblePathCategory.Path)]
    public string JsonsDirPath = "dd\\JP";
    //イメージ写真が保存されるディレクトリ
    [FlexiblePath(FlexiblePathCategory.Path)]
    public string ImageFolderPath = "dd\\IFP";
    //ゲームデータが保存されているドライブのID(最も上層)
    public string GameSavedDriveID = "1PiH-SHf8aNG2nCf3G1Yd3D2neEJCWotn";
    //スプレッドシートのID
    public string SpreadSheetID = "1vyH_8FISHhbujm6_MSOpu6evFicl9uX0oEDt8iugZP8";
    //スプレッドシートでデータテーブルの範囲が始まるセルの場所(列,行)
    public Vector2 SpreadSheetStartCellPos;
    //スプレッドシートで項目名が書かれた行が始まるセルの場所(列,行)
    public Vector2 SpStElementStartCellPos;
}