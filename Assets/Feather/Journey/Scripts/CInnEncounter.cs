using System.Collections.Generic;
using UnityEngine;

public class CInnEncounter : MonoBehaviour
{
    #region Inspector
    [Header("Target")]
    [SerializeField] private string _targetName = "StageCoach";

    [Header("Option")]
    [SerializeField] private ESceneId _desireSceneId = ESceneId.Inn;
    #endregion

    private bool _once = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.name == _targetName)
        {
            CStageCoachFollowCamera coachFollowCamera = other.gameObject.transform.root.gameObject.GetComponent<CStageCoachFollowCamera>();
            coachFollowCamera.ChangeCinematicType(CStageCoachFollowCamera.ECinematicType.Inn, _desireSceneId);

            CInputDispatcher.Instance.enabled = false;

            CStageCoachHandler.Instance.CrashBaricade();


            if (_once)
            {
                return;
            }

            _once = true;

            Dictionary<string, IReadOnlyList<CSkillDataSO>> equipSkill = new Dictionary<string, IReadOnlyList<CSkillDataSO>>();

            CHeroFieldLoadout.Instance.Cancel();
            CHeroFieldLoadout.Instance.TryOpen();

            for (int i = 0; i < CHeroFieldLoadout.Instance.HeroCount; i++)
            {
                string id = CHeroFieldLoadout.Instance.GetHeroData(i).Id;
                IReadOnlyList<CSkillDataSO> skills = CHeroFieldLoadout.Instance.GetEquippedSkills(i);

                CPrint.Log(id);
                CPrint.Log(skills.Count.ToString());
                equipSkill.Add(id, skills);
            }

            CPrint.Log($"Save {equipSkill.Count} Data");
            CSceneFlowManager.Instance.SaveSkillData(equipSkill);
        }
    }
}
