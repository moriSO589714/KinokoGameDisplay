using Cysharp.Threading.Tasks;
using System;
using System.Linq;
using UnityEngine;

/// <summary>
/// MainUIでのデリゲート設定などの管理を行うクラス
/// </summary>
public class MainUIManager : MonoBehaviour
{
    [SerializeField] private MonitorPlayerInput _monitorPlayerInput;
    [SerializeField] private WatchingGameDlCueForUI _watchingGameDlCueForUI;

    [SerializeField] private GameBoxsManager _gameBoxManager;
    [SerializeField] private UIActBase _networkDownTab;
    [SerializeField] private GameObject _onFilteringMrk;
    [SerializeField] private UIActBase _filterDownTab;
    [SerializeField] private UIActBase _optionDownTab;
    [SerializeField] private UIActBase _sortDownTab;
    [SerializeField] private UIActBase _reloadButton;
    [SerializeField] private UIActBase _softwareCloseButton;
    [SerializeField] private GameObject _canvas;

    [SerializeField] private UIPanel _onNetPanel;
    [SerializeField] private UIPanel _filterPanel;
    [SerializeField] private UIPanel _optionPanel;
    [SerializeField] private UIPanel _sortPanel;
    [SerializeField] private UIPanel _libraryPanel;
    private void Awake()
    {
        InitMainUI();
    }

    public async UniTask InitMainUI()
    {
        //バージョン通知
        Debug.Log($"このソフトウェアのバージョンは{VersionManager.CurrentVersion}です");

        //Vsyncを切る
        QualitySettings.vSyncCount = 0;
        //FPSを固定する
        Application.targetFrameRate = 30;

        CommonStateManager commonStateManager = CommonStateManager.Instance;

        //ソフトウェア起動時に必要なロードを行う==========================================
        new LoadFlexibleDir().SetFlexibleDirByJson();
        //================================================================================

        Debug.Log("Flexibleデータのロードに成功しました(main)");

        //Wifiボタンのデリゲート設定======================================================
        _networkDownTab.ClickAct = () => CreatePanel(_onNetPanel.gameObject);
        //================================================================================

        //フィルターボタンのデリゲート設定================================================
        _filterDownTab.ClickAct = () => CreatePanel(_filterPanel.gameObject);
        //================================================================================

        //オプションボタンのデリゲート設定================================================
        _optionDownTab.ClickAct = () => CreatePanel(_optionPanel.gameObject);
        //================================================================================

        //ソートボタンのデリゲート設定====================================================
        _sortDownTab.ClickAct = () => CreatePanel(_sortPanel.gameObject);
        //================================================================================

        //ソフトウェアを終了するボタンのデリゲート設定====================================
        _softwareCloseButton.ClickAct = EndThisSoftware.DoEnd;
        //================================================================================

        //マウススクロールの割り当て======================================================
        if (_monitorPlayerInput != null)
        {
            Action<float> act = _gameBoxManager.OnScroll;
            _monitorPlayerInput.OnMouseScroll += act;
            //画面変更及び、ローディング時に外す
            commonStateManager.AddInPanelFunc(() => { _monitorPlayerInput.OnMouseScroll -= act; });            
            //メイン画面に戻った際は再び割り当てる
            commonStateManager.AddOutPanelFunc(() => { _monitorPlayerInput.OnMouseScroll += act; });
        }
        //================================================================================

        //etcキーの割り当て===============================================================
        if(_monitorPlayerInput != null)
        {
            Action act = () => CreatePanel(_optionPanel.gameObject);
            _monitorPlayerInput.EscapeAct += act;
            //画面変更及びローディング時に外す
            commonStateManager.AddInPanelFunc(() => { _monitorPlayerInput.EscapeAct -= act; });
            //メイン画面に戻った際は再び割り当てる
            commonStateManager.AddOutPanelFunc(() => { _monitorPlayerInput.EscapeAct += act; });
        }
        //================================================================================

        Debug.Log("各デリゲートの割り当てに成功しました(main)");

        //ローカルで保存されているゲームをロードしてgameBoxを作成する=====================
        await new SetGameBoxs(_gameBoxManager).SetAllGameBoxfromLocal();
        //================================================================================        

        Debug.Log("ゲームデータのロードに成功しました(main)");

        //フィルタリングマークのアクティブ化確認をメイン画面に戻る度に行う
        commonStateManager.AddOutPanelFunc(CheckFiltering);

        //リロードボタンのAction代入
        GameDatasSingleton gameDataSingleton = GameDatasSingleton.Instance;
        _reloadButton.ClickAct = () => { _gameBoxManager.GenerateBoxs(gameDataSingleton.AllGameDatas.ToList()); };

        Debug.Log("メインシーンのロードに成功しました(main)");
    }

    private void Update()
    {

    }

    private void CreatePanel(GameObject panel)
    {
        panel.SetActive(true);
    }

    private void CheckFiltering()
    {
        try
        {
            GameDatasSingleton gameDatasSingleton = GameDatasSingleton.Instance;
            if(gameDatasSingleton.CurrentFilterCondition == null)
            {
                _onFilteringMrk.SetActive(false);
            }
            else
            {
                _onFilteringMrk.SetActive(true);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}
