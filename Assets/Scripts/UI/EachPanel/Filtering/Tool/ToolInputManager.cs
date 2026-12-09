using System.Collections.Generic;
using System.Linq;

public class ToolInputManager : FreeInputManager
{
    protected override void ActivatePickUpCandidateProc()
    {
        GameDatasSingleton gameDatasSingleton = GameDatasSingleton.Instance;
        List<GameData> gameDatas = gameDatasSingleton.AllGameDatas.ToList();
        WordEmtCell wecLib = CreateLibFromGameDatas.CreateToolsLib(gameDatas);
        _pickUpCandidateElementProc = new PickUpCandidateElementForWE(wecLib);
    }
}