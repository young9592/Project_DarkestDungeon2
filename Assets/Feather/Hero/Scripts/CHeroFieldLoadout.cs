using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(CHeroExpeditionState))]
public class CHeroFieldLoadout : MonoBehaviour
{
    private CHeroExpeditionState _expeditionState;
    private CHeroRunMemberState[] _members;
    private string _notice;
    private static CHeroFieldLoadout _instance;

    public static CHeroFieldLoadout Instance { get { return _instance; } }
    public bool IsEditing { get { return _members != null; } }
    public int HeroCount { get { return _members != null ? _members.Length : 0; } }
    public string Notice { get { return _notice; } }
    public event Action OnChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRuntime()
    {
        _instance = null;
        SceneManager.sceneLoaded -= SceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
        SceneManager.sceneLoaded += SceneLoaded;
        SceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static bool IsField(Scene scene)
    {
        return scene.name == "Valley" || scene.name == "Sprawl";
    }

    private static void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsField(scene) || _instance != null) return;
        GameObject root = new GameObject("Hero Field Loadout");
        SceneManager.MoveGameObjectToScene(root, scene);
        root.AddComponent<CHeroFieldLoadout>();
    }

    private void Awake()
    {
        _expeditionState = GetComponent<CHeroExpeditionState>();
        if (_instance == null) _instance = this;
    }

    public bool TryOpen()
    {
        if (!isActiveAndEnabled)
        {
            _notice = "장착 편집 컴포넌트가 비활성 상태입니다.";
            return Notify(false);
        }
        if (!IsField(gameObject.scene))
        {
            _notice = "장착 편집은 계곡·교외에서만 가능합니다. 컴포넌트 씬: "
                + gameObject.scene.name + ", 활성 씬: " + SceneManager.GetActiveScene().name;
            return Notify(false);
        }
        if (IsEditing)
        {
            _notice = "이미 장착 스킬을 편집 중입니다. 기존 선택을 유지합니다. 창을 닫을 때 Cancel()을 호출해 주세요.";
            return Notify(false);
        }
        if (_expeditionState == null)
        {
            _notice = "원정 상태 컴포넌트 연결이 없습니다.";
            return Notify(false);
        }
        if (!_expeditionState.InitializeDefaultCatalog())
        {
            _notice = _expeditionState.Notice;
            if (string.IsNullOrEmpty(_notice))
                _notice = "원정 설정을 초기화할 수 없습니다. 강화 카탈로그와 저장 상태를 확인해 주세요.";
            return Notify(false);
        }
        CHeroBattleStateService service = _expeditionState.Service;
        if (!service.TryLoad(out _notice)) return Notify(false);
        return Notify(service.TryBeginFieldLoadout(_expeditionState.DefaultParty,
            _expeditionState.StartingHealthPercent, _expeditionState.StartingStress, out _members, out _notice));
    }

    public bool IsHeroAlive(int heroIndex)
    {
        return IsEditing && heroIndex >= 0 && heroIndex < _members.Length && !_members[heroIndex].IsDead;
    }

    public CHeroDataSO GetHeroData(int heroIndex)
    {
        if (!IsEditing || heroIndex < 0 || heroIndex >= _members.Length) return null;
        string[] ids = _members[heroIndex].SkillIds;
        if (ids == null || ids.Length == 0) return null;
        CHeroMasterySkill entry = _expeditionState.MasteryCatalog.Find(ids[0]);
        return entry != null ? entry.Hero : null;
    }

    public IReadOnlyList<CSkillDataSO> GetAvailableSkills(int heroIndex)
    {
        CHeroDataSO hero = GetHeroData(heroIndex);
        List<CSkillDataSO> skills = new List<CSkillDataSO>();
        if (hero == null || hero.AvailableSkills == null) return skills;
        for (int i = 0; i < hero.AvailableSkills.Count; i++)
            skills.Add(_expeditionState.Mastery.ResolveSkill(hero.Id, hero.AvailableSkills[i]));
        return skills;
    }

    public IReadOnlyList<CSkillDataSO> GetEquippedSkills(int heroIndex)
    {
        List<CSkillDataSO> skills = new List<CSkillDataSO>();
        if (!IsEditing || heroIndex < 0 || heroIndex >= _members.Length) return skills;
        CHeroRunMemberState member = _members[heroIndex];
        if (member.SkillIds == null) return skills;
        for (int i = 0; i < member.SkillIds.Length; i++)
        {
            CHeroMasterySkill entry = _expeditionState.MasteryCatalog.Find(member.SkillIds[i]);
            if (entry != null) skills.Add(_expeditionState.Mastery.ResolveSkill(member.HeroId, entry.BaseSkill));
        }
        return skills;
    }

    public bool TrySetSkills(int heroIndex, IReadOnlyList<CSkillDataSO> skills)
    {
        _notice = "Equip one to five different skills belonging to a living Hero.";
        if (!isActiveAndEnabled || !IsField(gameObject.scene) || !IsHeroAlive(heroIndex)) return Notify(false);
        CHeroRunMemberState member = _members[heroIndex];
        if (!_expeditionState.Mastery.TryCaptureFieldSkillIds(member.HeroId, skills, out string[] ids)) return Notify(false);
        member.SkillIds = ids;
        _notice = string.Empty;
        return Notify(true);
    }

    public bool TryConfirm()
    {
        if (!isActiveAndEnabled || !IsField(gameObject.scene) || !IsEditing) return Notify(false);
        if (!_expeditionState.Service.TryConfirmFieldLoadout(_members, out _notice)) return Notify(false);
        _members = null;
        return Notify(true);
    }

    public void Cancel()
    {
        if (_expeditionState != null && _expeditionState.Service != null)
            _expeditionState.Service.CancelFieldLoadout();
        _members = null;
        _notice = string.Empty;
        Notify(true);
    }

    private bool Notify(bool result)
    {
        OnChanged?.Invoke();
        return result;
    }

    private void OnDisable()
    {
        Cancel();
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }
}
