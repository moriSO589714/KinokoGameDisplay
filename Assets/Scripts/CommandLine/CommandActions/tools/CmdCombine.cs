using Cysharp.Threading.Tasks;

public class CmdCombine : CmdDirectoryToDirectory
{
    protected override string _processName => "結合";

    protected override async UniTask Processing(string savePath, CmdReturn returnWaitThisMethod)
    {
        await base.Processing(savePath, returnWaitThisMethod);

        _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの結合を行っています。ソフトウェアを終了しないで下さい。(これには時間がかかることがあります)", OutPutTextLogColorSets.SystemDefault);
        FileCombine fileCombine = new FileCombine();
        try
        {
            await UniTask.RunOnThreadPool(() => fileCombine.MergeSplitedFile(_targetDirPath, _targetDirPath, savePath));
            _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの結合に成功しました", OutPutTextLogColorSets.SystemDefault);
        }
        catch(System.Exception e)
        {
            _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの結合に失敗しました", OutPutTextLogColorSets.AccentDefault);
            UnityEngine.Debug.LogException(e);
        }

        ReturnCmdReceiveMode();
    }
}
