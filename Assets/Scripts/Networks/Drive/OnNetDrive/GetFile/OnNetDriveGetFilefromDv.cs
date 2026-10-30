using Google.Apis.Download;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using System.IO;
using System.Runtime.ExceptionServices;
using UnityEngine;

/// <summary>
/// APIを利用してドライブにデータ保存リクエストを送る
/// </summary>
public class OnNetDriveGetFilefromDv : OnNetDriveGetFile
{
    private DriveService _driveService;

    public OnNetDriveGetFilefromDv(DriveService driveService)
    {
        _driveService = driveService;
    }

    /// <summary>
    /// APIを介してファイルを保存してくる処理
    /// </summary>
    public void GetFile(string driveId, string fileName, string dledPath)
    {
        //リクエストの作成
        var request = _driveService.Files.Get(driveId);
        string filePath = Path.Combine(dledPath, fileName);
        IDownloadProgress progress;
        using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
             progress = request.DownloadWithStatus(stream);
        }
        //成功した場合はここで処理を終了
        if (progress.Status == DownloadStatus.Completed) return;

        Debug.LogError("ダウンロードに失敗しました");

        //filstreamで途中まで書いたファイルを削除する
        try
        {
            System.IO.File.Delete(filePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"ダウンロード失敗時のファイル削除に失敗しました 詳細>>{e}");
        }

        //ライブラリ内のスタックトレースを保ったままエラーを再送する
        ExceptionDispatchInfo.Capture(progress.Exception).Throw();
    }
}
