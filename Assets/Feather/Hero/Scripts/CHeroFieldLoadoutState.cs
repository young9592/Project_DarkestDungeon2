using System;
using System.Collections.Generic;

public partial class CHeroBattleStateService
{
    private CHeroBattleSaveData _fieldLoadout;
    private string _fieldSaveId;

    internal bool TryBeginFieldLoadout(CHeroPartySO defaultParty, int healthPercent, int stress,
        out CHeroRunMemberState[] members, out string message)
    {
        members = null;
        message = "Field skill editing is unavailable.";
        if (_fieldLoadout != null || _isRestoring || _isReadyForBattle || _mastery == null || _mastery.IsTraining) return false;
        if (_data != null && !IsBattleFinished && CompletedBattles > 0) return false;

        CHeroBattleSaveData next;
        if (_data != null) next = Copy();
        else
        {
            if (defaultParty == null || !defaultParty.TryValidate(out message)
                || healthPercent < 1 || healthPercent > 100 || stress < 0 || stress > 9) return false;
            string runId = Guid.NewGuid().ToString("N");
            next = new CHeroBattleSaveData
            {
                SaveId = Guid.NewGuid().ToString("N"), BattleId = Guid.NewGuid().ToString("N"),
                Heroes = new CHeroRunSaveData { RunId = runId, Members = new CHeroRunMemberState[defaultParty.Members.Count] },
                Mastery = new CHeroMasterySaveData { RunId = runId }
            };
            for (int i = 0; i < defaultParty.Members.Count; i++)
            {
                CHeroPartyMember member = defaultParty.Members[i];
                if (!_mastery.TryCaptureFieldSkillIds(member.Prefab.HeroData.Id, member.Loadout.Skills, out string[] ids)) return false;
                next.Heroes.Members[i] = new CHeroRunMemberState
                {
                    MemberId = Guid.NewGuid().ToString("N"), HeroId = member.Prefab.HeroData.Id,
                    Rank = member.Rank, SkillIds = ids, Stress = stress,
                    Health = Math.Max(1, UnityEngine.Mathf.RoundToInt(member.Prefab.HeroData.MaxHealth * healthPercent / 100.0f))
                };
            }
        }
        for (int i = 0; i < next.Heroes.Members.Length; i++)
        {
            CHeroRunMemberState member = next.Heroes.Members[i];
            if (!member.IsDead && !_mastery.CanEquipFieldSkills(member.HeroId, member.SkillIds)) return false;
        }
        _fieldSaveId = _data != null ? _data.SaveId : string.Empty;
        if (!_store.IsCurrent(_fieldSaveId)) return false;
        _fieldLoadout = next;
        members = CopyFieldMembers(next.Heroes.Members);
        message = string.Empty;
        return true;
    }

    internal bool TryConfirmFieldLoadout(IReadOnlyList<CHeroRunMemberState> members, out string message)
    {
        message = "The expedition changed. Reopen skill editing.";
        if (_fieldLoadout == null || _isRestoring || _isReadyForBattle || _mastery == null || _mastery.IsTraining
            || members == null || members.Count != _fieldLoadout.Heroes.Members.Length
            || (_data != null ? _data.SaveId : string.Empty) != _fieldSaveId) return false;
        CHeroRunMemberState[] updated = CopyFieldMembers(_fieldLoadout.Heroes.Members);
        for (int i = 0; i < members.Count; i++)
        {
            CHeroRunMemberState selected = members[i];
            CHeroRunMemberState original = updated[i];
            if (selected == null || selected.MemberId != original.MemberId || selected.HeroId != original.HeroId) return false;
            if (original.IsDead) continue;
            message = "Equip one to five different skills belonging to this Hero.";
            if (!_mastery.CanEquipFieldSkills(original.HeroId, selected.SkillIds)) return false;
            original.SkillIds = (string[])selected.SkillIds.Clone();
        }
        // 체력과 열, 강화 상태는 열었을 때 값으로 두고 장착 목록만 바꿈
        _fieldLoadout.Heroes.Members = updated;
        _fieldLoadout.SaveId = Guid.NewGuid().ToString("N");
        if (!_mastery.CanRestoreCheckpoint(_fieldLoadout.Mastery)
            || !_store.TryWrite(_fieldLoadout, _fieldSaveId, out message)) return false;
        _data = _fieldLoadout;
        _mastery.TryRestoreCheckpoint(_data.Mastery);
        _members.Clear();
        _fallenMembers.Clear();
        CancelFieldLoadout();
        message = string.Empty;
        return true;
    }

    internal void CancelFieldLoadout()
    {
        _fieldLoadout = null;
        _fieldSaveId = null;
    }

    private static CHeroRunMemberState[] CopyFieldMembers(IReadOnlyList<CHeroRunMemberState> members)
    {
        CHeroRunMemberState[] copy = new CHeroRunMemberState[members.Count];
        for (int i = 0; i < members.Count; i++)
        {
            CHeroRunMemberState member = members[i];
            copy[i] = new CHeroRunMemberState
            {
                MemberId = member.MemberId, HeroId = member.HeroId, Health = member.Health,
                Stress = member.Stress, IsDead = member.IsDead, Rank = member.Rank,
                SkillIds = member.SkillIds != null ? (string[])member.SkillIds.Clone() : null
            };
        }
        return copy;
    }
}
