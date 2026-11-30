
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.UI;

public class CHeroSkillLoadout : MonoBehaviour
{
    #region Inspector
    [Header("UI")]
    [SerializeField] private GameObject _preparationOverlay;

    [SerializeField] private List<Image> _heroLabel;
    [SerializeField] private List<Button> _heroFormationBtn;
    [SerializeField] private List<Text> _heroNameList;

    [SerializeField] private Text _currentHeroName;

    [SerializeField] private List<Button> _availableSkillSlots;
    [SerializeField] private List<Image> _availableSkillLabels;
    [SerializeField] private List<Text> _availableSkillName;
    [SerializeField] private List<Image> _availableSkillIcon;

    [SerializeField] private List<Button> _equipSkillSlots;
    [SerializeField] private List<Image> _equipSkillIcon;
    [SerializeField] private List<Text> _equipSkillName;

    [SerializeField] private Button _applyButton;
    [SerializeField] private Button _cancleButton;

    [Header("Option")]
    [SerializeField] private Color _selectColor = new Color(115, 79, 26, 255);
    [SerializeField] private Color _unSelectColor = new Color(43, 54, 64, 255);
    #endregion

    #region Field
    private IReadOnlyList<CSkillDataSO> _heroAvailableSkills;
    private List<CSkillDataSO> _currentEquipSkills = new List<CSkillDataSO>();
    private int _cursor = 0;
    #endregion


    private void Awake()
    {
        BindButton(_availableSkillSlots, index => SelectSkillSlot(index));
        BindButton(_equipSkillSlots, index => RemoveEquipSkillSlot(index));
        BindButton(_heroFormationBtn, index => SelectHeroSlot(index));

        _applyButton.onClick.RemoveAllListeners();
        _cancleButton.onClick.RemoveAllListeners();

        _applyButton.onClick.AddListener(() => TryApply());
        _cancleButton.onClick.AddListener(() => ExitSkillLoadout());
    }

    private void OnDestroy()
    {
        UnBindButton(_availableSkillSlots);
        UnBindButton(_equipSkillSlots);
        UnBindButton(_heroFormationBtn);

        _applyButton.onClick.RemoveAllListeners();
        _cancleButton.onClick.RemoveAllListeners();
    }

    private void BindButton(List<Button> buttons, System.Action<int> onClick)
    {
        if (buttons == null)
        {
            CPrint.Log("버튼이 없습니다. 체크 필요");
            return;
        }

        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i] == null)
            {
                continue;
            }

            int index = i;
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => onClick?.Invoke(index));
        }
    }

    private void UnBindButton(List<Button> buttons)
    {
        if (buttons == null)
        {
            CPrint.Log("버튼이 없습니다. 체크 필요");
            return;
        }
        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i] != null)
            {
                buttons[i].onClick.RemoveAllListeners();
            }
        }
    }

    private void Update()
    {
        ToggleKey();
    }

    private void ToggleKey()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (_preparationOverlay.activeSelf)
            {
                CHeroFieldLoadout.Instance.Cancel();
                _preparationOverlay.SetActive(false);
                return;
            }

            CHeroFieldLoadout.Instance.Cancel();

            bool tryOpen = CHeroFieldLoadout.Instance.TryOpen();

            if (!tryOpen)
            {
                CPrint.Warn(CHeroFieldLoadout.Instance.Notice);
                return;
            }

            for (int i = 0; i < CHeroFieldLoadout.Instance.HeroCount; i++)
            {
                if (i == 0)
                {
                    GetHeroSkillData(i);
                }

                _heroNameList[i].text = CHeroFieldLoadout.Instance.GetHeroData(i).Name;
            }
            _preparationOverlay.SetActive(tryOpen);
        }
    }


    private void GetHeroSkillData(int index)
    {
        CPrint.Log($"{index}번 영웅 선택");
        _heroLabel[_cursor].color = _unSelectColor;

        _cursor = index;

        _currentHeroName.text = CHeroFieldLoadout.Instance.GetHeroData(index).Name;
     
        _heroLabel[_cursor].color = _selectColor;

        _heroAvailableSkills = CHeroFieldLoadout.Instance.GetAvailableSkills(index);

        for (int i = 0; i < _heroAvailableSkills.Count; i++)
        {
            CSkillDataSO skill = _heroAvailableSkills[i];
            _availableSkillName[i].text = skill.SkillName;
            _availableSkillIcon[i].sprite = skill.SkillIcon;
            _availableSkillLabels[i].color = _unSelectColor;
        }

        _currentEquipSkills = (List<CSkillDataSO>)CHeroFieldLoadout.Instance.GetEquippedSkills(index);

        for (int i = 0; i < _equipSkillSlots.Count; i++)
        {
            if (_currentEquipSkills.Count <= i)
            {
                _equipSkillIcon[i].sprite = null;
                _equipSkillName[i].text = "Empty";
                continue;
            }

            CSkillDataSO skill = _currentEquipSkills[i];
            _equipSkillName[i].text = skill.SkillName;
            _equipSkillIcon[i].sprite = skill.SkillIcon;

            for (int j = 0; j < _heroAvailableSkills.Count; j++)
            {
                // 장착된 스킬 강조
                if (_currentEquipSkills[i].Equals(_heroAvailableSkills[j]))
                {
                    _availableSkillLabels[j].color = _selectColor;
                }
            }
        }
    }
    // 버튼 이벤트
    private void SelectHeroSlot(int index)
    {
        GetHeroSkillData(index);
    }

    private void SelectSkillSlot(int index)
    {
        CPrint.Log("SelectSkillSlot : " + index.ToString());

        CSkillDataSO skill = _heroAvailableSkills[index];

        for (int i = 0; i < _currentEquipSkills.Count; i++)
        {
            // 동일 스킬 장착중 -> 해제
            if (_currentEquipSkills[i].Equals(skill))
            {
                CPrint.Log("동일스킬 발견 장착 해제");
                _availableSkillLabels[index].color = _unSelectColor;
                _currentEquipSkills.Remove(skill);

                for (int j = 0; j < _equipSkillSlots.Count; j++)
                {

                    if (_currentEquipSkills.Count <= j)
                    {
                        _equipSkillIcon[j].sprite = null;
                        _equipSkillName[j].text = "Empty";
                        continue;
                    }

                    CSkillDataSO equipSkill = _currentEquipSkills[j];
                    _equipSkillName[j].text = equipSkill.SkillName;
                    _equipSkillIcon[j].sprite = equipSkill.SkillIcon;
                }
                return;
            }

        }

        if (_currentEquipSkills.Count >= 5)
        {
            return;
        }

        _availableSkillLabels[index].color = _selectColor;
        _currentEquipSkills.Add(skill);

        for (int i = 0; i < _equipSkillSlots.Count; i++)
        {

            if (_currentEquipSkills.Count <= i)
            {
                _equipSkillIcon[i].sprite = null;
                _equipSkillName[i].text = "Empty";
                continue;
            }

            CSkillDataSO equipSkill = _currentEquipSkills[i];
            _equipSkillName[i].text = equipSkill.SkillName;
            _equipSkillIcon[i].sprite = equipSkill.SkillIcon;
        }
    }

    private void RemoveEquipSkillSlot(int index)
    {
        CPrint.Log("RemoveEquipSkillSlot : " + index.ToString());

        CSkillDataSO skill = _currentEquipSkills[index];

        for (int i = 0; i < _heroAvailableSkills.Count; i++)
        {
            if (_heroAvailableSkills[i].Equals(skill))
            {
                _availableSkillLabels[i].color = _unSelectColor;
                _currentEquipSkills.RemoveAt(index);
                break;
            }
        }

        for (int i = 0; i < _equipSkillSlots.Count; i++)
        {

            if (_currentEquipSkills.Count <= i)
            {
                _equipSkillIcon[i].sprite = null;
                _equipSkillName[i].text = "";
                continue;
            }

            CSkillDataSO equipSkill =  _currentEquipSkills[i];
            _equipSkillName[i].text = equipSkill.SkillName;
            _equipSkillIcon[i].sprite = equipSkill.SkillIcon;
        }
    }

    private void TryApply()
    {
        bool setEquipSkill = CHeroFieldLoadout.Instance.TrySetSkills(_cursor, _currentEquipSkills);
        bool setConfirm = CHeroFieldLoadout.Instance.TryConfirm();

        if (setEquipSkill)
        {
            CPrint.Log("선택목록 스킬 적용");
        }
        else
        {
            CPrint.Warn("선택목록 스킬 적용 실패");
        }

        if (setConfirm)
        {
            CPrint.Log("장착 스킬 적용 성공");
        }
        else
        {
            CPrint.Warn("장착 스킬 적용 실패");
        }

        CHeroFieldLoadout.Instance.TryOpen();
    }

    private void ExitSkillLoadout()
    {
        CHeroFieldLoadout.Instance.Cancel();
        _preparationOverlay.SetActive(false);
    }
}
