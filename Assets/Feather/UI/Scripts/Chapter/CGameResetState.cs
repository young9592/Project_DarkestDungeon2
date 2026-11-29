using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CGameResetState : MonoBehaviour
{
    #region Field
    private CHeroExpeditionState _expeditionState;
    private bool _reset = false;
    #endregion

    private void Start()
    {
        if (_expeditionState == null)
        {
            _expeditionState = gameObject.AddComponent<CHeroExpeditionState>();
        }

        List<CPlayer> heros = new List<CPlayer>();
        
        for (int i = 0; i < _expeditionState.DefaultParty.Members.Count; i++)
        {
            heros.Add(_expeditionState.DefaultParty.Members[i].Prefab);
        }
        _expeditionState.TryPrepareNextBattle(heros);
        string _runID = _expeditionState.RunId;
        string _battleID = _expeditionState.BattleId;

        bool _checkHero = _expeditionState.TryStartExpedition(heros, 5);
        bool _checkBaricade = CBaricadeEncounter.ResetDestroyBaricade();

        if (_checkHero && _checkBaricade)
        {
            CPrint.Warn("Reset Completed");
            _reset = true;
        }
        else
        {
            CPrint.Warn("Reset Fail.");
        }
    }

    private void Update()
    {
        if (_reset)
        {
            return;
        }

        if (_expeditionState == null)
        {
            _expeditionState = gameObject.AddComponent<CHeroExpeditionState>();
        }

        List<CPlayer> heros = new List<CPlayer>();

        for (int i = 0; i < _expeditionState.DefaultParty.Members.Count; i++)
        {
            heros.Add(_expeditionState.DefaultParty.Members[i].Prefab);
        }
        _expeditionState.TryPrepareNextBattle(heros);
        bool _checkHero = _expeditionState.TryStartExpedition(heros, 5);
        bool _checkBaricade = CBaricadeEncounter.ResetDestroyBaricade();

        if (_checkHero && _checkBaricade)
        {
            CPrint.Warn("Reset Completed");
            _reset = true;
        }
        else
        {
            CPrint.Warn($"Reset Fail. {_expeditionState.Notice}");
        }
    }
}
