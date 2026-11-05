using Cysharp.Threading.Tasks;

public class CmdSplit : CmdDirectoryToDirectory
{
    protected override string _processName => "分割";

    protected override async UniTask Processing(string savePath, CmdReturn returnWaitThisMethod)
    {
        await base.Processing(savePath, returnWaitThisMethod);

        _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの分割を行っています。ソフトウェアを終了しないでください。(これには時間がかかることがあります)", OutPutTextLogColorSets.SystemDefault);
        //zipファイルが置かれるパス        
        FileSpliting fileSpliting = new FileSpliting();
        try
        {
            string zipFilePath = await UniTask.RunOnThreadPool(() => fileSpliting.PackagingFile(_targetDirPath, savePath));
            await UniTask.RunOnThreadPool(() => fileSpliting.DivideZipFile(GameUploadProc.OnePartDivideSize, zipFilePath, savePath));
            _cmdSceneManager.OutPutManager.SendLogMessage("ファイルの分割に成功しました。", OutPutTextLogColorSets.SystemDefault);
        }
        catch (System.Exception e)
        {
            _cmdSceneManager.OutPutManager.SendLogMessage("ファイルの分割に失敗しました。log>>" + e.Message, OutPutTextLogColorSets.AccentDefault);
            UnityEngine.Debug.LogException(e);
        }

        ReturnCmdReceiveMode();
    }
}
