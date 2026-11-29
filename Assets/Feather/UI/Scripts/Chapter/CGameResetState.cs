using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CGameResetState : MonoBehaviour
{
    private void Awake()
    {
        
        bool _checkHero = CHeroParty.ResetBattleState();
        bool _checkBaricade = CBaricadeEncounter.ResetDestroyBaricade();

        if (_checkHero && _checkBaricade)
        {
            CPrint.Warn("Reset Completed");
        }
    }
}
