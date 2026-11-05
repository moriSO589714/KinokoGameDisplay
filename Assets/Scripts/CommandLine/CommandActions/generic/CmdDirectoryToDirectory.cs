using Cysharp.Threading.Tasks;
using System.IO;

/// <summary>
/// コマンド画面から任意のフォルダに対して何らかの操作を行い、任意のパスに出力する処理を行うクラス
/// </summary>
public class CmdDirectoryToDirectory : CmdAct
{
    protected virtual string _processName => "";
    protected string _targetDirPath;

    public override void FirstCall()
    {
        base.FirstCall();
        _cmdSceneManager.OutPutManager.SendLogMessage($"{_processName}を行うゲームのフォルダパスを送信してください", OutPutTextLogColorSets.SystemDefault);
        _cmdSceneManager.InputFieldManager.ChangeAction(RegisterTargetDir);
        string selectedPath = new OpenFilePanel().OpenFolderPanelAndReturnPath();
        if (selectedPath != null) _cmdSceneManager.InputFieldManager.ChangeInputfieldVal(selectedPath);
    }

    protected virtual void RegisterTargetDir(string path)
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

        _targetDirPath = path;

        _cmdSceneManager.OutPutManager.SendLogMessage("保存先のパスを送信してください", OutPutTextLogColorSets.SystemDefault);
        _cmdSceneManager.InputFieldManager.ChangeAction((string path)
            => Processing(path, new CmdReturn(() => RegisterTargetDir(path))).Forget());
        string selectedPath = new OpenFilePanel().OpenFolderPanelAndReturnPath();
        if (selectedPath != null) _cmdSceneManager.InputFieldManager.ChangeInputfieldVal(selectedPath);
    }

    protected virtual async UniTask Processing(string savePath, CmdReturn returnWaitThisMethod)
    {
        if (returnWaitThisMethod.ReturnCheck(savePath)) return;

        if (!CheckDir(savePath))
        {
            returnWaitThisMethod.ForceDoingAction();
        }

        //分割中にコマンドを受付ないようにしておく
        _cmdSceneManager.InputFieldManager.ChangeAction(new CmdNothing().MessageGird);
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
        _targetDirPath = null;
        base.ReturnCmdReceiveMode();
    }
}
