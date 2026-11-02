using System.IO;

public static class NfdToNfc
{
    public static void Convert(string targetDirPath)
    {
        string[] files = Directory.GetFiles(targetDirPath);
        foreach(string file in files)
        {
            ConvertKsFile(file);
            ConvertFileName(file);
        }

        string[] subDirs = Directory.GetDirectories(targetDirPath);
        foreach(string dirs in subDirs)
        {
            Convert(dirs);
        }
        
        ConvertDirName(targetDirPath);
    }

    private static void ConvertKsFile(string filePath)
    {
        //ksファイルか確認
        string extention = Path.GetExtension(filePath);
        if (extention != ".ks") return;

        string inFileContents = ReadKsFile(filePath);
        //正規化
        string convertFileContents = inFileContents.Normalize(System.Text.NormalizationForm.FormC);
        if (inFileContents == convertFileContents) return; //変更が無い場合は何も行わない

        //ファイルを上書き
        WriteKsFile(filePath ,convertFileContents);
    }

    /// <summary>
    /// 拡張子が.ksのファイルをutf-8のstringとして読み取る
    /// </summary>
    /// <param name="ksFilePath">拡張子の確認をしてから渡すこと</param>
    private static string ReadKsFile(string ksFilePath)
    {
        //渡されたパスが存在するかを確認
        if (!File.Exists(ksFilePath))
        {
            UnityEngine.Debug.LogError("渡されたksファイルパスを確認できません");
            return null;
        }

        string inFileContents = "";
        using (StreamReader stream = new StreamReader(ksFilePath))
        {
            inFileContents = stream.ReadToEnd();
        }

        return inFileContents;
    }

    private static void WriteKsFile(string filePath, string newContents)
    {
        using (StreamWriter stream = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
        {
            stream.Write(newContents);
        }
    }

    private static void ConvertDirName(string dirPath)
    {
        //末尾のパスマーク(/等)があればトリムする
        dirPath = dirPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        //渡されたパスがディレクトリのパスかを確認
        if (!Directory.Exists(dirPath))
        {
            UnityEngine.Debug.LogError("渡されたフォルダパスを確認できません");
            return;
        }

        string motherDirName = Path.GetDirectoryName(dirPath);
        string dirName = Path.GetFileName(dirPath);
        //正規化
        dirName = dirName.Normalize(System.Text.NormalizationForm.FormC);
        string newDirPath = Path.Combine(motherDirName, dirName);
        if (dirPath == newDirPath) return; //変更が無い場合は何も行わない
        try
        {
            //ディレクトリ名を変更
            Directory.Move(dirPath, newDirPath);
        }
        catch
        {
            throw;
        }
    }
    
    private static void ConvertFileName(string filePath)
    {
        //渡されたパスがファイルパスかを確認
        if (!File.Exists(filePath))
        {
            UnityEngine.Debug.LogError("渡されたファイルパスを確認できません");
            return;
        }

        string directoryName = Path.GetDirectoryName(filePath);
        string fileName = Path.GetFileName(filePath);
        //正規化
        fileName = fileName.Normalize(System.Text.NormalizationForm.FormC);
        string newFilePath = Path.Combine(directoryName, fileName);
        if (filePath == newFilePath) return; //変更が無い場合は何も行わない
        try
        {
            //ファイル名を変更
            File.Move(filePath, newFilePath);
        }
        catch
        {
            throw;
        }
    }
}
