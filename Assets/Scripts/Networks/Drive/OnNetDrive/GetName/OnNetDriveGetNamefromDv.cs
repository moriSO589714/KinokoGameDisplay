using Google.Apis.Drive.v3;
using UnityEngine;

public class OnNetDriveGetNamefromDv : OnNetDriveGetName
{
    private DriveService _driveService;

    public OnNetDriveGetNamefromDv(DriveService driveService)
    {
        _driveService = driveService;
    }

    public string GetFolderName(string driveId)
    {
        var request = _driveService.Files.Get(driveId);

        string folderName = "";
        try
        {
            var result = request.Execute();
            folderName = result.Name;
        }
        catch
        {
            Debug.LogError("スプレッドシートの値の取得に失敗しました");
            throw;
        }
        return folderName;
    }
}
