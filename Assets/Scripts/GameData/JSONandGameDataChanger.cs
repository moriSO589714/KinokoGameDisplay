using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// JSONデータとGameDataクラスを変換するクラス
/// </summary>
public class JSONandGameDataChanger
{
    /// <summary>
    /// 指定のディレクトリにあるjsonファイル群を全てGameDataにする
    /// </summary>
    /// <param name="jsonDirPath">jsonファイル群が置かれているフォルダのパス</param>
    /// <returns>GameDataクラスのリスト</returns>
    public List<GameData> JSONDirPathToGameData(string jsonDirPath)
    {
        //指定のフォルダ内にある全てのファイルを取得する
        string[] files = Directory.GetFiles(jsonDirPath, "*.json");

        //jsonファイル群をGameDataクラスへ変換する
        List<GameData> gameDatas = new List<GameData>();
        foreach(string jsf in files)
        {
            GameData gameData = null;
            try
            {
                gameData = JSONTools.ReadJSON<GameData>(jsf);
            }
            catch(Exception e)
            {
                Debug.LogError("jsonファイルからGameDataへの変換に失敗しました。FILEPATH:" + jsf + "ERROR>>" + e);
            }

            if (gameData != null)gameDatas.Add(gameData);
        }

        return gameDatas;
    }
}