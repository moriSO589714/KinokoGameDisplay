using System.Reflection;
using System;
using System.IO;

/// <summary>
/// 自由に変更することができるディレクトリ(ゲームが入っているフォルダなど)の場所を取得する
/// </summary>
public class LoadFlexibleDir
{

    //jsonファイルからDirectoryPathsに各フォルダのパスをセットする
    public void SetFlexibleDirByJson()
    {
        bool needNewDefinedDataPath = false;
        AllDirs dirPaths = AllDirs.GetInstance();
        FlexibleDirs flexibleDirs = null;
        //パスが記載されたjsonファイルのパスを取得する
        string jsonFilePath = dirPaths.DefinedDataPath;
        try
        {
            //jsonデータを読み取って代入
            flexibleDirs = JSONTools.ReadJSON<FlexibleDirs>(jsonFilePath);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
        }

        if(flexibleDirs == null)
        {
            flexibleDirs = new FlexibleDirs();
            if (!File.Exists(jsonFilePath))
            {
                needNewDefinedDataPath = true;
            }
            else
            {
                UnityEngine.Debug.LogError("DefinedDataファイルが破損しているため、既定値での起動を行います");
            }
        }

        //typeof演算子を使い、System.Type(型情報)としてクラスを取得、GetFields()でフィールドを取得する。
        FieldInfo[] fields = typeof(FlexibleDirs).GetFields();        

        //FlexibleDirsから取得できたフィールドを利用し、AllDirsクラスに値を代入していく
        foreach (FieldInfo field in fields)
        {
            var targetValue = field.GetValue(flexibleDirs);
            //値が設定されていれば代入、もしされていなければ既定値のままにしておく
            if(targetValue != null)
            {
                if(targetValue is string targetStr && targetStr == "")
                {
                }
                else
                {
                    field.SetValue(dirPaths, targetValue);
                }
            }

            //もしfieldがPathを表す変数なのであれば、相対パスから絶対パスへの変換を行う
            var registeredValue = field.GetValue(dirPaths);
            var label = (FlexiblePathAttribute)Attribute.GetCustomAttribute(field, typeof(FlexiblePathAttribute));
            if(registeredValue is string str && label != null && label.Category == FlexiblePathCategory.Path)
            {
                registeredValue = GameDisplayPath.FixCurrentPath(str);
                field.SetValue(dirPaths, registeredValue);
            }
        }

        CheckDirsExist(dirPaths);
        if (needNewDefinedDataPath)
        {
            //読み取れなかった場合はデフォルト値でjsonファイルを作成する
            try
            {
                JSONTools.SerializeJson<FlexibleDirs>(flexibleDirs, dirPaths.DefinedDataPath);    
            }
            catch (Exception ex) 
            {
                UnityEngine.Debug.LogException(ex);
            }
        }
    }

    /// <summary>
    /// ディレクトリの存在確認、なければ作る
    /// </summary>
    private void CheckDirsExist(AllDirs allDirs)
    {
        DirectoryActs.CreateAndCheckDir(allDirs.GameFilePath);
        DirectoryActs.CreateAndCheckDir(allDirs.JsonsDirPath);
        DirectoryActs.CreateAndCheckDir(allDirs.ImageFolderPath);
        DirectoryActs.CreateAndCheckDir(allDirs.TmpDLPath);
        DirectoryActs.CreateAndCheckDir(allDirs.TmpUpPath);
    }
}
