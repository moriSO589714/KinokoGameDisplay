using Cysharp.Threading.Tasks;

/// <summary>
/// コマンド画面から、Macから移植されたティラノビルダー製プロジェクトのNfd→Nfc変換(濁点が二文字として扱われてしまう問題)を行う
/// 対象パスはプロジェクトフォルダのdataフォルダにすること
/// また、ここでは濁点の変換しか行えないため、macで圧縮したプロジェクトフォルダは7zipなどで安全に解凍すること
/// </summary>
public class CmdMacTiranoFix : CmdAct
{
    public override void FirstCall()
    {
        base.FirstCall();
        _cmdSceneManager.OutPutManager.SendLogMessage("対象となるティラノビルダープロジェクトのdataフォルダパスを送信してください", OutPutTextLogColorSets.SystemDefault);
        _cmdSceneManager.InputFieldManager.ChangeAction((string path) => ReceivePath(path).Forget());
        string selectedPath = new OpenFilePanel().OpenFolderPanelAndReturnPath();
        if (selectedPath != null) _cmdSceneManager.InputFieldManager.ChangeInputfieldVal(selectedPath);
    }

    private async UniTask ReceivePath(string path)
    {
        if (path == CmdReturn.ReturnWord)
        {
            ReturnCmdReceiveMode();
            return;
        }

        //以下処理を実行中に新規のコマンドを受付無いようにしておく
        _cmdSceneManager.InputFieldManager.ChangeAction(new CmdNothing().MessageGird);

        _cmdSceneManager.OutPutManager.SendLogMessage("文字の変換を実行しています。ソフトウェアを閉じないでください", OutPutTextLogColorSets.SystemDefault);
        try
        {
            await UniTask.RunOnThreadPool(() => NfdToNfc.Convert(path));
        }
        catch(System.Exception e)
        {
            _cmdSceneManager.OutPutManager.SendLogMessage($"変換に失敗しました。詳細>>>{e.Message}", OutPutTextLogColorSets.AccentDefault);
            UnityEngine.Debug.LogException(e);
            ReturnCmdReceiveMode();
            return;
        }

        _cmdSceneManager.OutPutManager.SendLogMessage("変換に成功しました", OutPutTextLogColorSets.SystemDefault);
        ReturnCmdReceiveMode();
    }
}
