using Cysharp.Threading.Tasks;
using DG.Tweening.Plugins;
using Google.Apis.Drive.v3;
using Google.Apis.Sheets.v4;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class test : MonoBehaviour
{
    [SerializeField] WaitAndErrorBoxsManager waitAndErrorBoxsManager;

    void Start()
    {
        GameDatasSingleton gds = GameDatasSingleton.Instance;
        List<GameData> gameDatas = gds.AllGameDatas.ToList();
        WordEmtCell testWec = CreateLibFromGameDatas.CreateDeveropperLib(gameDatas);
        WordEstimater wordEstimater = new WordEstimater(testWec, ",");
        List<string> result = wordEstimater.ReturnEstimatedStrs("", 10);
    }

    public void TestMethod()
    {

    }

    void Update()
    {

    }
}