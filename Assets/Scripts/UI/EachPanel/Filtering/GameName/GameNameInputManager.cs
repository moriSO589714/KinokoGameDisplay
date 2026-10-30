using System.Collections.Generic;
using System.Linq;

public class GameNameInputManager : FreeInputManager
{
    protected override void ActivatePickUpCandidateProc()
    {
        GameDatasSingleton gameDatasSingleton = GameDatasSingleton.Instance;
        List<GameData> gameDatas = gameDatasSingleton.AllGameDatas.ToList();
        List<string> titlesLib = CreateLibFromGameDatas.CreateTitlesLib(gameDatas);
        _pickUpCandidateElementProc = new PickUpCandidateElementForContains(titlesLib);
    }
}