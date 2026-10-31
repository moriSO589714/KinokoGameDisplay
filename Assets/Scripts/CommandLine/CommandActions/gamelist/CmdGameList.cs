using System.Collections.Generic;
using System.Linq;

public class CmdGameList : CmdAct
{
    private CmdFiltering _filtering;

    public override void FirstCall()
    {
        base.FirstCall();
        _filtering = new CmdFiltering(ReceiveFiltering);
        _cmdSceneManager.OutPutManager.SendLogMessage("リストアップするゲームのフィルタリング情報を送信してください\n※オンライン情報のロードが行われていない場合、インターネット上のゲーム情報は含まれません", OutPutTextLogColorSets.SystemDefault);
        _filtering.WaitSendCategory(new CmdReturn(ReturnCmdReceiveMode));
    }

    private void ReceiveFiltering(FilterCondition condition)
    {
        GameDatasSingleton gameDatasSingleton = GameDatasSingleton.Instance;
        List<GameData> matchGameDatas = GameBoxFilter.FilteringGameDatas(condition, gameDatasSingleton.AllGameDatas.ToList());

        if(matchGameDatas == null || matchGameDatas.Count == 0)
        {
            _cmdSceneManager.OutPutManager.SendLogMessage("一致するゲームは存在しません", OutPutTextLogColorSets.SystemDefault);
            FirstCall();
            return;
        }

        string resultReport = $"一致するゲームが{matchGameDatas.Count}件存在します";
        foreach (GameData data in matchGameDatas)
        {
            resultReport += $"\n・【タイトル】{data.GameTitle}, 【ID】{data.GameID}";
        }
        _cmdSceneManager.OutPutManager.SendLogMessage(resultReport, OutPutTextLogColorSets.SystemDefault);

        ReturnCmdReceiveMode();
    }
}