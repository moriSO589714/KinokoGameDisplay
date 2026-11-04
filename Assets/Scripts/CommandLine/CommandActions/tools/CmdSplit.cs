using Cysharp.Threading.Tasks;
using System.IO;

public class CmdSplit : CmdAct
{
    string _targetDir = null;

    public override void FirstCall()
    {
        base.FirstCall();
        _cmdSceneManager.OutPutManager.SendLogMessage("分割を行うゲームのフォルダパスを送信してください", OutPutTextLogColorSets.SystemDefault);
        _cmdSceneManager.InputFieldManager.ChangeAction(RegisterTargetDir);
        string selectedPath = new OpenFilePanel().OpenFolderPanelAndReturnPath();
        if (selectedPath != null) _cmdSceneManager.InputFieldManager.ChangeInputfieldVal(selectedPath);
    }

    private void RegisterTargetDir(string path)
    {
        if (path == CmdReturn.ReturnWord)
        {
            ReturnCmdReceiveMode();
            return;
        }

        //送信されたパスが正しいかの確認
        if (!CheckDir(path))
        {            
            FirstCall();
            return;
        }

        _targetDir = path;

        _cmdSceneManager.OutPutManager.SendLogMessage("保存先のパスを送信してください", OutPutTextLogColorSets.SystemDefault);
        _cmdSceneManager.InputFieldManager.ChangeAction((string path) 
            => StartSlice(path, new CmdReturn(() => RegisterTargetDir(path))).Forget());
        string selectedPath = new OpenFilePanel().OpenFolderPanelAndReturnPath();
        if (selectedPath != null) _cmdSceneManager.InputFieldManager.ChangeInputfieldVal(selectedPath);
    }

    private async UniTask StartSlice(string savePath, CmdReturn returnLastMethod)
    {
        if (returnLastMethod.ReturnCheck(savePath)) return;

        if (!CheckDir(savePath))
        {
            returnLastMethod.ForceDoingAction();
        }

        //分割中にコマンドを受付ないようにしておく
        _cmdSceneManager.InputFieldManager.ChangeAction(new CmdNothing().MessageGird);

        _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの分割を行っています。ソフトウェアを終了しないでください。(これには時間がかかることがあります)", OutPutTextLogColorSets.SystemDefault);
        //zipファイルが置かれるパス        
        FileSpliting fileSpliting = new FileSpliting();
        try
        {
            string zipFilePath = await UniTask.RunOnThreadPool(() => fileSpliting.PackagingFile(_targetDir, savePath));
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

    private bool CheckDir(string path)
    {
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) 
        {
            _cmdSceneManager.OutPutManager.SendLogMessage("送信されたパスは無効です", OutPutTextLogColorSets.AccentDefault);
            return false;
        }
        return true;
    }

    protected override void ReturnCmdReceiveMode()
    {
        _targetDir = null;
        base.ReturnCmdReceiveMode();
    }
}
