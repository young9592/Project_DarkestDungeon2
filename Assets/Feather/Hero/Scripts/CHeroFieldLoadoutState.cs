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
        message = "이미 장착 스킬을 편집 중입니다. 기존 편집을 완료하거나 Cancel() 후 다시 열어 주세요.";
        if (_fieldLoadout != null) return false;
        message = "파티를 복원 중입니다. 복원이 끝난 뒤 장착 창을 열어 주세요.";
        if (_isRestoring) return false;
        message = "전투용 파티가 준비된 상태입니다. 전투를 종료한 뒤 장착 창을 열어 주세요.";
        if (_isReadyForBattle) return false;
        message = "스킬 강화 서비스 연결이 없습니다. 원정 설정을 확인해 주세요.";
        if (_mastery == null) return false;
        message = "여관에서 스킬 강화 중입니다. 강화를 확정하거나 취소한 뒤 장착 창을 열어 주세요.";
        if (_mastery.IsTraining) return false;
        message = "저장된 전투가 아직 종료되지 않았습니다. 전투 종료 저장 후 다시 열어 주세요.";
        if (_data != null && !IsBattleFinished && CompletedBattles > 0) return false;

        CHeroBattleSaveData next;
        if (_data != null) next = Copy();
        else
        {
            message = "새 원정의 기본 파티 설정이 없습니다.";
            if (defaultParty == null) return false;
            if (!defaultParty.TryValidate(out message)) return false;
            message = "시작 체력은 1~100%, 시작 스트레스는 0~9여야 합니다.";
            if (healthPercent < 1 || healthPercent > 100 || stress < 0 || stress > 9) return false;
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
                message = "기본 파티의 " + (i + 1) + "번째 영웅 스킬을 카탈로그에서 찾을 수 없습니다. 장착 목록을 확인해 주세요.";
                if (!_mastery.TryCaptureFieldSkillIds(member.Prefab.HeroData.Id, member.Loadout.Skills, out string[] ids)) return false;
                next.Heroes.Members[i] = new CHeroRunMemberState
                {
                    MemberId = Guid.NewGuid().ToString("N"), HeroId = member.Prefab.HeroData.Id,
                    Rank = member.Rank, SkillIds = ids, Stress = stress,
                    Health = Math.Max(1, UnityEngine.Mathf.RoundToInt(member.Prefab.HeroData.MaxHealth * healthPercent / 100.0f))
                };
            }
        }
        ERank occupied = ERank.None;
        for (int i = 0; i < next.Heroes.Members.Length; i++)
        {
            CHeroRunMemberState member = next.Heroes.Members[i];
            if (!member.IsDead) occupied |= member.Rank;
        }
        for (int i = 0; i < next.Heroes.Members.Length; i++)
        {
            CHeroRunMemberState member = next.Heroes.Members[i];
            if (!member.IsDead && member.Rank == ERank.None)
            {
                if (!TryPrepareLegacyFieldMember(member, defaultParty, occupied))
                {
                    message = "이전 저장의 기본 장착 스킬과 배치 설정을 확인해 주세요.";
                    return false;
                }
                occupied |= member.Rank;
            }
            message = "저장된 " + (i + 1) + "번째 영웅(" + member.HeroId + ")의 장착 스킬이 유효하지 않습니다. 카탈로그와 장착 목록을 확인해 주세요.";
            if (!member.IsDead && !_mastery.CanEquipFieldSkills(member.HeroId, member.SkillIds)) return false;
        }
        _fieldSaveId = _data != null ? _data.SaveId : string.Empty;
        message = "장착 창을 준비하는 동안 저장이 변경되었거나 다시 읽을 수 없습니다. 다시 열어 주세요.";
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

    private bool TryPrepareLegacyFieldMember(CHeroRunMemberState member, CHeroPartySO defaultParty, ERank occupied)
    {
        if (defaultParty == null || !defaultParty.TryValidate(out _)) return false;
        for (int i = 0; i < defaultParty.Members.Count; i++)
        {
            CHeroPartyMember preset = defaultParty.Members[i];
            if (preset.Prefab.HeroData.Id != member.HeroId) continue;
            if (!_mastery.TryCaptureFieldSkillIds(member.HeroId, preset.Loadout.Skills, out string[] ids)) return false;
            ERank rank = preset.Rank;
            if ((occupied & rank) != ERank.None)
            {
                rank = ERank.None;
                for (int j = 0; j < 4; j++)
                {
                    ERank candidate = (ERank)(1 << j);
                    if ((occupied & candidate) != ERank.None) continue;
                    rank = candidate;
                    break;
                }
            }
            if (rank == ERank.None) return false;
            member.Rank = rank;
            member.SkillIds = ids;
            return true;
        }
        return false;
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
