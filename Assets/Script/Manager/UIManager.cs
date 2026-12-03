using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private TMP_Text _updateTextPrefab;
    [SerializeField] private TMP_Text _turnText;
    [SerializeField] private TMP_Text _fighterNameText;
    [SerializeField] private GameObject _actionButtons;
    [SerializeField] private GameObject _backButton;
    [SerializeField] private UIHPContainer _uihpContainerPrefab;
    [SerializeField] private BattleTarget _targetReticle;
    [Space] [SerializeField] private GameObject _skillGrid;
    [SerializeField] private Button _skillButtonPrefab;
    [Space] [SerializeField] private AK.Wwise.Event _confirmSound;
    [SerializeField] private AK.Wwise.Event _backSound;

    private List<UIHPContainer> _playerPartyHealth = new List<UIHPContainer>();

    private List<Button> _skillButtonList = new List<Button>();
    private List<Skill> _skillList = new List<Skill>();
    private int _skillToUse = 0;
    [SerializeField] private int _currentSelectedEnemy = 0;
    private Canvas _canvas;

    private bool _selectingSkill;
    private FightActions _nextAction;
    public event Action<Fighter, FightActions, Skill> OnPlayerFighterAction;

    private void Awake()
    {
        _canvas = GetComponent<Canvas>();
        InputManager.Controls.UI.Cancel.performed += BackButtonPressed;  
    }

    public void InitHPBars()
    {
        foreach (Fighter fighter in BattleManager.Instance.Teams[0].PartyMembers)
        {
            UIHPContainer container = Instantiate(_uihpContainerPrefab, _uihpContainerPrefab.transform.parent);
            container.Init(fighter.Name, fighter.HP, fighter.MaxHP, fighter.MP, fighter.MaxMP);
            container.gameObject.SetActive(true);
        
            fighter._uihpContainer = container;
        }
    }
    
    public void UpdateText(string str)
    {
        _updateTextPrefab.text = str;
        _updateTextPrefab.gameObject.SetActive(true);
    }

    public void UpdateFighterName(string str)
    {
        _fighterNameText.text = str;
    }

    public void UpdateSkillList(List<Skill> skillList)
    {
        _skillList = skillList;
    }

    public void ToggleActionButtonVisibility(bool on = false)
    {
        if (on)
        {
            InputManager.SetControlMode(InputManager.ControlType.Battle);
            EventSystem.current.SetSelectedGameObject(null);
            InputManager.Controls.Battle.Attack.performed += FightButtonPressed;
            InputManager.Controls.Battle.Skill.performed += SkillButtonPressed;
            InputManager.Controls.Battle.Guard.performed += GuardButtonPressed;
            InputManager.Controls.Battle.Pass.performed += PassButtonPressed;
            InputManager.Controls.Battle.SelectTarget.performed += OnSelectTarget;

            while (BattleManager.Instance.Teams[1].PartyMembers[_currentSelectedEnemy].CurrentStatusEffect ==
                   StatusEffectType.DEAD)
            {
                _currentSelectedEnemy -= 1;
                if (_currentSelectedEnemy >= BattleManager.Instance.Teams[1].PartyMembers.Count) _currentSelectedEnemy = 0;
                else if (_currentSelectedEnemy < 0) _currentSelectedEnemy = BattleManager.Instance.Teams[1].PartyMembers.Count - 1;
            }
            UpdateReticle(false);
        }
        else
        {
            InputManager.SetControlMode(InputManager.ControlType.UI);
            InputManager.Controls.Battle.Attack.performed -= FightButtonPressed;
            InputManager.Controls.Battle.Skill.performed -= SkillButtonPressed;
            InputManager.Controls.Battle.Guard.performed -= GuardButtonPressed;
            InputManager.Controls.Battle.Pass.performed -= PassButtonPressed; 
            InputManager.Controls.Battle.SelectTarget.performed -= OnSelectTarget; 
        }
        
        _targetReticle.gameObject.SetActive(on);
        _actionButtons.SetActive(on);
    }
    
    private void OnSelectTarget(InputAction.CallbackContext ctx)
    {
        Vector2 selection = ctx.ReadValue<Vector2>();
        
        if (selection.x == 0) return;

        do {
            _currentSelectedEnemy += (int)selection.x;
            if (_currentSelectedEnemy >= BattleManager.Instance.Teams[1].PartyMembers.Count) _currentSelectedEnemy = 0;
            else if (_currentSelectedEnemy < 0)
                _currentSelectedEnemy = BattleManager.Instance.Teams[1].PartyMembers.Count - 1;
        } while (BattleManager.Instance.Teams[1].PartyMembers[_currentSelectedEnemy].CurrentStatusEffect == StatusEffectType.DEAD);

        UpdateReticle(true);
    }

    private void UpdateReticle(bool playSound)
    {
        Vector2 enemyPos = Camera.main.WorldToScreenPoint(BattleManager.Instance.Teams[1]
            .PartyMembers[_currentSelectedEnemy].ReticlePos);
        float scaleFactor = _canvas.scaleFactor;

        enemyPos = new Vector2(enemyPos.x / scaleFactor, enemyPos.y / scaleFactor);

        int currentHP = BattleManager.Instance.Teams[1].PartyMembers[_currentSelectedEnemy].HP;
        int maxHP = BattleManager.Instance.Teams[1].PartyMembers[_currentSelectedEnemy].MaxHP;
        
        _targetReticle.SetPosition(enemyPos, currentHP, maxHP, playSound);
    }

    private void FightButtonPressed(InputAction.CallbackContext ctx)
    {
        FightButtonPressed();
    }
    
    public void FightButtonPressed()
    {
        _skillToUse = 0;
        _nextAction = FightActions.Fight;
        _confirmSound.Post(gameObject);
        ToggleActionButtonVisibility(false);
        
        OnPlayerFighterAction?.Invoke(BattleManager.Instance.Teams[1].PartyMembers[_currentSelectedEnemy], FightActions.Fight, new Skill());
    }
    
    private void SkillButtonPressed(InputAction.CallbackContext ctx)
    {
        SkillButtonPressed();
    }

    public void SkillButtonPressed()
    {
        foreach (Button button in _skillButtonList)
        {
            Destroy(button.gameObject);
        }

        _skillButtonList = new List<Button>();
        
        _skillToUse = 0;
        _selectingSkill = true;
        _nextAction = FightActions.Skill;
        _confirmSound.Post(gameObject);
        _backButton.gameObject.SetActive(true);
        ToggleActionButtonVisibility(false);
        _skillGrid.SetActive(true);

        foreach (Skill skill in _skillList)
        {
            Button button = Instantiate(_skillButtonPrefab, _skillButtonPrefab.transform.parent);
            button.gameObject.SetActive(true);
            _skillButtonList.Add(button);
            string costType = skill.CostsHP ? "HP" : "SP";
            button.GetComponentInChildren<TMP_Text>().text =
                skill.Name + " (" + skill.CostAmount + " " + costType + ")";
        }
        
        EventSystem.current.SetSelectedGameObject(_skillButtonList[0].GetComponentInChildren<Button>().gameObject);
    }

    public void SkillSelect(Transform obj)
    {
        _confirmSound.Post(gameObject);
        _skillToUse = obj.GetSiblingIndex() - 1;
        _backButton.gameObject.SetActive(false);
        
        foreach (Button button in _skillButtonList)
        {
            button.gameObject.SetActive(false);
        }
        
        OnPlayerFighterAction?.Invoke(BattleManager.Instance.Teams[1].PartyMembers[_currentSelectedEnemy], FightActions.Skill, _skillList[_skillToUse]);
    }

    private void GuardButtonPressed(InputAction.CallbackContext ctx)
    {
        GuardButtonPressed();
    }
    
    public void GuardButtonPressed()
    {
        ToggleActionButtonVisibility(false);
        OnPlayerFighterAction?.Invoke(null, FightActions.Guard, new Skill());
        _confirmSound.Post(gameObject);
    }
    
    private void PassButtonPressed(InputAction.CallbackContext ctx)
    {
        PassButtonPressed();
    }

    public void PassButtonPressed()
    {
        ToggleActionButtonVisibility(false);
        OnPlayerFighterAction?.Invoke(null, FightActions.Pass, new Skill());
        _confirmSound.Post(gameObject);
    }
    
    private void BackButtonPressed(InputAction.CallbackContext ctx)
    {
        if (_backButton.gameObject.activeSelf) BackButtonPressed();
    }

    public void BackButtonPressed()
    {
        _backSound.Post(gameObject);

        if (_nextAction == FightActions.Skill && _selectingSkill)
        {
            _backButton.gameObject.SetActive(false);
            _selectingSkill = false;
            foreach (Button button in _skillButtonList)
            {
                Destroy(button.gameObject);
            }

            _skillButtonList = new List<Button>();
            ToggleActionButtonVisibility(true);
        }
    }
    
    public void ShowBattleState()
    {
        string str;

        if (BattleManager.Instance.IsPlayerTurn) str = "Player's Turn\n";
        else str = "Enemy's Turn\n";

        foreach (PressTurn pressTurn in BattleManager.Instance.PressTurns)
        {
            if (pressTurn == PressTurn.Half) str += "o";
            else str += "O";
        }

        _turnText.text = str;   
    }
}
