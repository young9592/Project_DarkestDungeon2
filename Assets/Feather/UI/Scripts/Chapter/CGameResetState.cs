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

        bool _checkHero = _expeditionState.TryStartExpeditionFromParty(_expeditionState.DefaultParty, 5);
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
