using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

public class CmdOfflineDelete : CmdDelete
{
    protected override string _thisMode => "オフラインゲーム削除";
    protected override void Init()
    {
        
    }

    public override void FirstCall()
    {
        base.FirstCall();        

        GameDatasSingleton gameDatasSingleton = GameDatasSingleton.Instance;
        //ローカルに存在するゲームデータのみのリストをAllGameDatasから作る
        List<GameData> gameDatas = gameDatasSingleton.AllGameDatas.Where(x => x.Status != GameStatus.NotDownloaded).ToList();
        _gameIdLib = CreateLibFromGameDatas.CreateGameIdLib(gameDatas);

        CmdDeleteEntrance();
    }

    protected override bool CheckGameStatus(GameStatus status)
    {
        switch (status)
        {
            case GameStatus.NotDownloaded:
                return false;
            default:
                return true;
        }
    }

    protected override async UniTask DoDelete(GameData targetGameData)
    {
        _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの削除を開始します", OutPutTextLogColorSets.SystemDefault);
        try
        {
            await UniTask.RunOnThreadPool(() => new GameDeleteManager().UninstallGame(targetGameData));
        }
        catch(System.Exception e)
        {
            _cmdSceneManager.OutPutManager.SendLogMessage($"エラーが発生しました。エラー内容>>{e}", OutPutTextLogColorSets.AccentDefault);
            CmdDeleteEntrance();
            return;
        }

        _cmdSceneManager.OutPutManager.SendLogMessage("ゲームの削除が完了しました", OutPutTextLogColorSets.SystemDefault);

        ReturnCmdReceiveMode();
    }
}
