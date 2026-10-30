using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
