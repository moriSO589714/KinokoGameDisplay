using System.Collections.Generic;
using System.Linq;

public class DeveropperInputManager : FreeInputManager
{
    protected override void ActivatePickUpCandidateProc()
    {
        GameDatasSingleton gameDatasSingleton = GameDatasSingleton.Instance;
        List<GameData> gameDatas = gameDatasSingleton.AllGameDatas.ToList();
        WordEmtCell wecLib = CreateLibFromGameDatas.CreateDeveropperLib(gameDatas);
        _pickUpCandidateElementProc = new PickUpCandidateElementForWE(wecLib);
    }
}
