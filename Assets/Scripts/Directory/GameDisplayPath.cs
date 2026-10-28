using System.IO;
using UnityEngine;

/// <summary>
/// 相対パスで書かれたパスをこのソフトウェアが存在する場所のパスに正しく直すクラス
/// </summary>
public static class GameDisplayPath
{
    //exeのフォルダパス(エディタの場合プロジェクトファイル直下)
    public static string GameDisplayRoot { get; } = Path.GetDirectoryName(Application.dataPath);

    public static string FixCurrentPath(string path)
    {
        if(path == null || path == "")
        {
            return path;
        }

        //Path.Combineはpathが絶対パスの場合結合を行わないため、引数のパスが絶対パスの場合はそのまま返す
        return Path.GetFullPath(Path.Combine(GameDisplayRoot, path));
    }
}
