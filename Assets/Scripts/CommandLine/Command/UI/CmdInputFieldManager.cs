using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// コマンドラインのインプットマネージャーから入力が来た際に入力を送る
/// </summary>
public class CmdInputFieldManager : MonoBehaviour
{
    [SerializeField] private InputField _myInputField;
    private Action<string> _throwMessageMethod;
    private FreeInputEnterController _freeInputEnterController;
    private CmdSceneManager _cmdSceneManager = null;

    [SerializeField] private string _resetWord;
    //コマンド受信に切り替えるメソッド
    public Action _setCommandReceiver;
    //現在登録されているアクションが切り替えられる際に実行されるアクション
    public Action _whenEndCurrentAction;
    //コマンド受信モードに切り替える際に実行するアクション。モードの終了処理など
    public Action _endModeAction;

    [SerializeField] private UIActBase _cmdSendButton;

    //予測変換に利用する各インスタンス
    [SerializeField] private CandidateBoxManager _candidateBoxManager;
    [SerializeField] private MonitorPlayerInput _monitorPlayerInput;
    [SerializeField] private Vector2 _candidateStartPos;

    //予測変換に利用するフィールド
    private string _recordLastInput = null;
    private bool _isWordEstimateActive = false;
    private bool _isSelectedField = false;
    private WordEstimater _currentWordEstimater;
    private Action _nextSelectBox;
    private Action _previousSelectBox;
    private CancellationTokenSource _endEditsCts;

    private bool _isRegisterSelectCandidateAct = false;

    private void Awake()
    {
        _candidateBoxManager.RegisterSelected = ReflectCandidiateValue;
        _nextSelectBox = () => _candidateBoxManager.MovePerSelectBox(true);
        _previousSelectBox = () => _candidateBoxManager.MovePerSelectBox(false);

        _freeInputEnterController = new FreeInputEnterController(TryAction, ReflectCandidiateValue, _candidateBoxManager);
        _cmdSendButton.ClickAct = () => 
            { TryAction();
              //InputFieldのChangeInputfieldVal発火によって作成されたCandidateBox群を削除する
              ClearCandidateBox();
            };
        _monitorPlayerInput.EnterAct = ActivateField;
    }

    //2択の解答処理をアクションとして代入する用(引数がboolのメソッドをアクションとして登録するため)
    public void ChangeAction(Action<bool> tryAct)
    {
        CmdWrapBool cmdWrapBool = new CmdWrapBool();
        _cmdSceneManager.OutPutManager.SendLogMessage($"「{cmdWrapBool.trueWord}」または「{cmdWrapBool.falseWord}」を送信してください", OutPutTextLogColorSets.SystemDefault);
        ChangeAction((string message) => tryAct(cmdWrapBool.CmdMessageConvertBool(message)));
    }

    public void ChangeAction(Action<string> tryAct, WordEmtCell newLibrary = null)
    {
        ClearCandidateBox();
        _whenEndCurrentAction?.Invoke();
        _whenEndCurrentAction = null;
        _throwMessageMethod = tryAct;
        
        if(newLibrary == null)
        {
            _isWordEstimateActive = false;
            return;
        }

        _isWordEstimateActive = true;
        _currentWordEstimater = new WordEstimater(newLibrary, " ");
    }

    public void ChangeInputfieldVal(string val)
    {
        _myInputField.text = val;
    }

    public void OnClickField()
    {
        CancelEndEdit();
        if (_isWordEstimateActive == false) return;
        _isSelectedField = true;

        string inputTxt = _myInputField.text;
        List<string> estimateSentenced = CreateEstimated(inputTxt);
        ClearCandidateBox();
        if(estimateSentenced == null)
        {
            return;
        }
        CreateCandidateBox(estimateSentenced);
    }

    public void OnValueChange()
    {
        CancelEndEdit();
        if (_isWordEstimateActive == false) return;

        string inputTxt = _myInputField.text;
        List<string> estimateWords = CreateEstimated(inputTxt);
        ClearCandidateBox();
        if(estimateWords == null)
        {
            return;
        }
        CreateCandidateBox(estimateWords);
    }

    public void OnEndEdit()
    {
        CancelEndEdit();
        _endEditsCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
        WhenEndEdit().Forget();
    }
    private void CancelEndEdit()
    {
        _endEditsCts?.Cancel();
        _endEditsCts?.Dispose();
        _endEditsCts = null;
    }
    private async UniTask WhenEndEdit()
    {
        //クリック終了時に判定しているイベント系を消さないように、クリックが離されるまで待機させる
        bool canceled = await UniTask.WaitUntil(() => !Input.GetMouseButton(0), PlayerLoopTiming.LastUpdate, cancellationToken: _endEditsCts.Token).SuppressCancellationThrow();
        if (canceled) return;
        ClearCandidateBox();
        _isSelectedField = false;
    }

    public void OnValueSubmit()
    {
        _freeInputEnterController.WhenSubmitInputField();
    }

    /// <summary>
    /// 強制的にコマンド受信モードに変更する際に行う
    /// </summary>
    public void ReturnCommandReceive()
    {
        _endModeAction?.Invoke();
        _endModeAction = null;
        _setCommandReceiver?.Invoke();
    }

    private List<string> CreateEstimated(string inputTxt)
    {
        _recordLastInput = inputTxt;
        //ここのコマンド探索を行う深さの引数が定数になっちゃっているの改善
        List<string> estimateSentenced = _currentWordEstimater.ReturnEstimatedStrs(inputTxt, 10);

        //予測コマンドがヒットしない場合
        if (estimateSentenced == null || estimateSentenced.Count == 0)
        {
            return null;
        }
        return estimateSentenced;
    }

    private void TryAction()
    {
        if (_cmdSceneManager == null) _cmdSceneManager = CmdSceneManager.Instance;
        string inputFieldTxt = _myInputField.text;
        ClearInputField();
        //送られてきたテキストをそのままログに流す(送信確認用)
        _cmdSceneManager.OutPutManager.SendLogMessage(inputFieldTxt, OutPutTextLogColorSets.UserDefault, true);

        //強制終了時用(強制的にデフォルトに戻る)
        if(inputFieldTxt == _resetWord)
        {
            _cmdSceneManager.OutPutManager.SendLogMessage("現在のモードを強制終了し、コマンド受信モードに戻ります。", OutPutTextLogColorSets.SystemDefault);
            ReturnCommandReceive();
        }
        else//現在の受信メソッドへ入力内容を送る
        {
            _throwMessageMethod?.Invoke(inputFieldTxt);
        }
    }

    private void ClearInputField()
    {
        ClearCandidateBox();
        _myInputField.text = "";
        _recordLastInput = null;
    }

    private void CreateCandidateBox(List<string> estimateWords)
    {
        _candidateBoxManager.InstCandidateBoxs(estimateWords, _candidateStartPos);

        if (!_isRegisterSelectCandidateAct)
        {
            _monitorPlayerInput.TabButtonAct += _nextSelectBox;
            _monitorPlayerInput.UpArrowAct += _nextSelectBox;
            _monitorPlayerInput.DownArrowAct += _previousSelectBox;
            _isRegisterSelectCandidateAct = true;
        }
    }

    private void ClearCandidateBox()
    {
        _candidateBoxManager.ClearBoxs();

        if (_isRegisterSelectCandidateAct)
        {
            _monitorPlayerInput.TabButtonAct -= _nextSelectBox;
            _monitorPlayerInput.UpArrowAct -= _nextSelectBox;
            _monitorPlayerInput.DownArrowAct -= _previousSelectBox;
            _isRegisterSelectCandidateAct = false;
        }
    }

    private void ReflectCandidiateValue()
    {
        //値登録時にinputFieldへの選択が外れるため
        _isSelectedField = false;

        string selectedTxt = _candidateBoxManager.ReturnSelectedTxt();
        _myInputField.text = selectedTxt;
    }

    /// <summary>
    /// InputFieldが選択されてない時にGUIからじゃなくて、スクリプトからアクティブにする
    /// Enter押された時とか
    /// </summary>
    private void ActivateField()
    {
        if (_isSelectedField) return;

        var eventData = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left
        };
        ExecuteEvents.Execute(_myInputField.gameObject, eventData, ExecuteEvents.pointerClickHandler);
    }
}