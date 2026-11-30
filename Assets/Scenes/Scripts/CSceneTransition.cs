using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CSceneTransition : MonoBehaviour
{
    private enum ECurrentState
    {
        None,
        EncounterCombat,
        CombatEnd,
        EnterInn,
    }

    #region Inspector
    [Header("Fade Option")]
    [SerializeField] private List<Material> _fadeMaterials;
    #endregion

    #region Field
    private ECurrentState _state = ECurrentState.None;
    #endregion

    public IEnumerator CoFadeOut(ESceneId prevId, ESceneId nextId, GameObject loadPanel)
    {
        if ((prevId == ESceneId.Valley || prevId == ESceneId.Sprawl) && nextId == ESceneId.Battle)
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[1];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 1);
            _state = ECurrentState.EncounterCombat;
        }
        else if ((prevId == ESceneId.Battle && (nextId == ESceneId.Valley || nextId == ESceneId.Sprawl)))
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[0];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 1);
            _state = ECurrentState.CombatEnd;
        }
        else if ((prevId == ESceneId.Valley || prevId == ESceneId.Sprawl) && nextId == ESceneId.Inn)
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[1];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 1);
            _state = ECurrentState.EnterInn;
        }
        else
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[0];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 0);
            _state = ECurrentState.None;
        }


        Material mat = loadPanel.GetComponent<Image>().material;
        int percent = Shader.PropertyToID("_percent");

        float delay = 1f;
        float nextTime = Time.time + delay;

        while (nextTime > Time.time)
        {
            float t;

            switch (_state)
            {
                case ECurrentState.EncounterCombat:
                case ECurrentState.CombatEnd:
                case ECurrentState.EnterInn:
                    t = Mathf.Clamp01((nextTime - Time.time) / delay);
                    break;
                default:
                    t = Mathf.Clamp01(1f - (nextTime - Time.time) / delay);
                    break;
            }

            mat.SetFloat(percent, t);
            yield return null;
        }

    }

    public IEnumerator CoFadeIn(ESceneId prevId, ESceneId nextId, GameObject loadPanel)
    {
        if ((prevId == ESceneId.Valley || prevId == ESceneId.Sprawl) && nextId == ESceneId.Battle)
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[2];
            _state = ECurrentState.EncounterCombat;
        }
        else if ((prevId == ESceneId.Battle && (nextId == ESceneId.Valley || nextId == ESceneId.Sprawl)))
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[0];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 0);
            _state = ECurrentState.CombatEnd;
        }
        else if ((prevId == ESceneId.Valley || prevId == ESceneId.Sprawl) && nextId == ESceneId.Inn)
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[1];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 0);
            _state = ECurrentState.EnterInn;
        }
        else
        {
            loadPanel.GetComponent<Image>().material = _fadeMaterials[0];
            loadPanel.GetComponent<Image>().material.SetFloat("_direction", 0);
            _state = ECurrentState.None;
        }


        Material mat = loadPanel.GetComponent<Image>().material;
        int percent = Shader.PropertyToID("_percent");

        float delay = 2f;
        float nextTime = Time.time + delay;

        while (nextTime > Time.time)
        {
            float t;

            switch (_state)
            {
                case ECurrentState.EncounterCombat:
                    t = Mathf.Clamp01((nextTime - Time.time) / delay);
                    break;
                default:
                    t = Mathf.Clamp01(1f - (nextTime - Time.time) / delay);
                    break;
            }
            mat.SetFloat(percent, 1f - t);
            yield return null;
        }
    }
}
