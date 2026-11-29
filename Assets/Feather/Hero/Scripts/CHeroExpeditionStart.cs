using System;

public partial class CHeroBattleStateService
{
    public bool TryStartExpeditionFromParty(string runId, string battleId, CHeroPartySO party,
        int masteryPoints, int healthPercent, int stress, out string message)
    {
        message = "파티 복원·장착 편집 중에는 새 원정을 시작할 수 없습니다.";
        if (_isRestoring || _fieldLoadout != null) return false;
        message = "강화 서비스가 없거나 여관 강화 중입니다. 설정을 확인하거나 강화를 종료해 주세요.";
        if (_mastery == null || _mastery.IsTraining) return false;
        message = "선택한 파티 데이터가 없습니다.";
        if (party == null) return false;
        if (!party.TryValidate(out message)) return false;
        message = "새 원정·전투 ID가 비어 있거나 길이가 잘못되었거나 기존 원정 ID와 같습니다.";
        if (string.IsNullOrWhiteSpace(runId) || runId.Length > 128 || runId == RunId
            || string.IsNullOrWhiteSpace(battleId) || battleId.Length > 128) return false;
        message = "시작 강화 포인트는 0 이상, 체력은 1~100%, 스트레스는 0~9여야 합니다.";
        if (masteryPoints < 0 || healthPercent < 1 || healthPercent > 100 || stress < 0 || stress > 9) return false;

        CHeroBattleSaveData next = new CHeroBattleSaveData
        {
            SaveId = Guid.NewGuid().ToString("N"), BattleId = battleId,
            Heroes = new CHeroRunSaveData { RunId = runId, Members = new CHeroRunMemberState[party.Members.Count] },
            Mastery = new CHeroMasterySaveData { RunId = runId, Points = masteryPoints }
        };
        for (int i = 0; i < party.Members.Count; i++)
        {
            CHeroPartyMember member = party.Members[i];
            message = (i + 1) + "번째 영웅의 장착 스킬을 카탈로그에서 찾을 수 없습니다.";
            if (!_mastery.TryCaptureFieldSkillIds(member.Prefab.HeroData.Id, member.Loadout.Skills, out string[] ids)) return false;
            next.Heroes.Members[i] = new CHeroRunMemberState
            {
                MemberId = Guid.NewGuid().ToString("N"), HeroId = member.Prefab.HeroData.Id,
                Rank = member.Rank, SkillIds = ids, Stress = stress,
                Health = Math.Max(1, UnityEngine.Mathf.RoundToInt(member.Prefab.HeroData.MaxHealth * healthPercent / 100.0f))
            };
        }
        message = "새 원정의 강화 상태를 초기화할 수 없습니다.";
        if (!_mastery.CanRestoreCheckpoint(next.Mastery)) return false;
        if (!_store.TryWrite(next, _data != null ? _data.SaveId : string.Empty, out message)) return false;
        _data = next;
        _mastery.TryRestoreCheckpoint(next.Mastery);
        _members.Clear();
        _fallenMembers.Clear();
        _isReadyForBattle = false;
        message = string.Empty;
        return true;
    }
}
