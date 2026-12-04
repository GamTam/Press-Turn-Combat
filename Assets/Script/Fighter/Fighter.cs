using System.Collections;
using UnityEngine;

public class Fighter : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] protected FighterStats _stats = new FighterStats();
    
    [Space]
    [SerializeField] protected int _HP;
    [SerializeField] protected int _MP;
    [SerializeField] protected float _timeBetweenMultihitAttacks = 0.1f;

    protected Buffs _currentBuffs;
    protected Buffs _tempBuffs;
    
    [SerializeField] protected StatusEffectType _currentStatusEffect;
    [SerializeField] protected Animator _animator;
    
    [Space]
    [Header("UI")]
    [SerializeField] private GameObject _reticleTarget;
    [SerializeField] public UIHPContainer _uihpContainer;
    
    [Space]
    [Header("Voicelines")]
    [SerializeField] private AK.Wwise.Event _battleOpenVoiceline;
    [SerializeField] private AK.Wwise.Event _attackVoiceline;
    [SerializeField] private AK.Wwise.Event _bigAttackVoiceline;
    [SerializeField] private AK.Wwise.Event _skillVoiceline;
    [SerializeField] private AK.Wwise.Event _signatureSkillVoiceline;
    [SerializeField] private AK.Wwise.Event _guardVoiceline;
    [SerializeField] private AK.Wwise.Event _hitVoiceline;
    [SerializeField] private AK.Wwise.Event _bigHitVoiceline;
    [SerializeField] private AK.Wwise.Event _itemVoiceline;
    [SerializeField] private AK.Wwise.Event _dieVoiceline;
    [SerializeField] private AK.Wwise.Event _reviveVoiceline;

    protected bool _physCharge;
    protected bool _magCharge;
    protected bool _turnComplete;
    protected FighterTeam _currentTeam;
    protected bool _guarding;
    protected AffinityTypes _targetAffinity;

    public string Name => _stats.Name;
    public int HP => _HP;
    public int MaxHP => _stats.MaxHP;
    public int MP => _MP;
    public int MaxMP => _stats.MaxMP;
    public Skill[] Skills => _stats.Skills.ToArray();
    public StatusEffectType CurrentStatusEffect => _currentStatusEffect;
    public FighterTeam CurrentTeam => _currentTeam;

    public Vector3 ReticlePos => _reticleTarget.transform.position;

    public void SetFighterTeam(FighterTeam team)
    {
        _currentTeam = team;
    }

    private void Awake()
    {
        _HP = _stats.MaxHP;
        _MP = _stats.MaxMP;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        sr.material = new Material(sr.material);

        if (_animator == null) _animator = GetComponent<Animator>();
        
        _animator.Play("Idle", 0, Random.Range(0f, 1f));
    }

    private AffinityTypes AttemptDamage(int attackPower, DamageTypes element, bool healing=false)
    {
        _animator.SetFloat("Random", Random.Range(0f, 1f));
        
        AffinityTypes affinityToAttack = AffinityTypes.NONE;

        try { affinityToAttack = _stats.BaseAffinities[element]; }
        catch { /* ignored */ }

        if (healing) affinityToAttack = AffinityTypes.ABSORB;

        if (affinityToAttack == AffinityTypes.WEAK)
        {
            if (!_guarding) _HP -= attackPower * 2;
            else
            {
                _HP -= (int)(attackPower * 0.75);
                affinityToAttack = AffinityTypes.NONE;
            }
        }
        else if (affinityToAttack == AffinityTypes.RESIST)
            _HP -= attackPower / 2;
        else if (affinityToAttack == AffinityTypes.ABSORB)
            _HP += attackPower;
        else if (affinityToAttack == AffinityTypes.NONE)
        {
            if (!_guarding) _HP -= attackPower;
            else _HP -= (int)(attackPower * 0.75);
        }

        if (_HP > _stats.MaxHP) _HP = _stats.MaxHP;
        
        if (_HP <= 0)
        {
            _animator.Play("Take Damage");
            _animator.SetBool("Dead", true);
            
            _HP = 0;
            _currentStatusEffect = StatusEffectType.DEAD;
            _dieVoiceline.Post(gameObject);
        }
        else
        {
            switch (affinityToAttack)
            {
                case AffinityTypes.NONE:
                case AffinityTypes.RESIST:
                    _hitVoiceline.Post(gameObject);
                    _animator.Play("Take Damage");
                    break;
                case AffinityTypes.WEAK:
                    _bigHitVoiceline.Post(gameObject);
                    _animator.Play("Take Damage");
                    break;
            }
        }

        if (healing) affinityToAttack = AffinityTypes.NONE;
        
        if (_uihpContainer != null) _uihpContainer.UpdateState(_stats.Name, _HP, _stats.MaxHP, _MP, _stats.MaxMP);
        return affinityToAttack;
    }

    private bool CheckIfCanUseSkill(Skill skill)
    {
        if (skill.CostsHP & _HP >= skill.CostAmount) return true;
        if (!skill.CostsHP & _MP >= skill.CostAmount) return true;

        return false;
    }

    protected IEnumerator BasicAttack(Fighter target)
    {
        _targetAffinity = target.AttemptDamage((int)Random.Range(_stats.STR * 0.75f, _stats.STR * 1.25f),
            _stats.BaseAttackType);

        string str = "Basic attack\n";
        
        if (_targetAffinity == AffinityTypes.WEAK)
            str += "<color=red>Weakness!\n";
        else if (_targetAffinity == AffinityTypes.RESIST)
            str += "<color=red>Resistance!\n";
        else if (_targetAffinity == AffinityTypes.NULL)
            str += "<color=red>Blocked!\n";
        else if (_targetAffinity == AffinityTypes.ABSORB)
            str += "<color=red>Absorbed!\n";

        UIManager.Instance.UpdateText(str);
        _animator.Play("Attack");
        _animator.Update(0);
        
        float time = 0;
        float duration = _animator.GetCurrentAnimatorClipInfo(0).Length + 0.4f;
        
        if (_targetAffinity == AffinityTypes.WEAK)
            _bigAttackVoiceline.Post(gameObject); 
        else 
            _attackVoiceline.Post(gameObject);

        while (time < duration)
        {
            time += Time.deltaTime;
            yield return null;
        }
    }

    protected IEnumerator UseSkill(Skill skill, Fighter target = null)
    {
        _targetAffinity = AffinityTypes.NONE;
        
        if (!CheckIfCanUseSkill(skill))
        {
            UIManager.Instance.UpdateText(_stats.Name + " tried to cast " + skill.Name + "... but couldn't afford it!\n");
            yield break;
        }
        
        if (skill.CostsHP) _HP -= skill.CostAmount;
        else _MP -= skill.CostAmount;

        if (target == null) yield break;

        _animator.Play("Skill");

        float time = 0;
        float duration = _animator.GetCurrentAnimatorClipInfo(0).Length + 0.4f;
        
        if (_targetAffinity == AffinityTypes.WEAK)
            _bigAttackVoiceline.Post(gameObject); 
        else 
            _skillVoiceline.Post(gameObject);
        
        if (_uihpContainer != null) _uihpContainer.UpdateState(_stats.Name, _HP, _stats.MaxHP, _MP, _stats.MaxMP);
        
        string str;
        
        if (skill.Multihit)
        {
            str = skill.Name + "\n";
            UIManager.Instance.UpdateText(str);
            
            AffinityTypes currentWeakestAffinity = AffinityTypes.NONE;
            
            foreach (Fighter fighter in target.CurrentTeam.PartyMembers)
            {
                if (fighter._currentStatusEffect == StatusEffectType.DEAD) continue;
                
                AffinityTypes fighterAffinity =
                    fighter.AttemptDamage(skill.BaseDamage, skill.ElementType, skill.Healing);

                if (fighterAffinity == AffinityTypes.WEAK)
                    currentWeakestAffinity = AffinityTypes.WEAK;
                else if (currentWeakestAffinity != AffinityTypes.WEAK && (fighterAffinity == AffinityTypes.ABSORB ||
                                                                          fighterAffinity == AffinityTypes.NULL ||
                                                                          fighterAffinity == AffinityTypes.REPEL))
                    currentWeakestAffinity = fighterAffinity;
                else
                    currentWeakestAffinity = fighterAffinity;

                duration -= Time.deltaTime;
                yield return new WaitForSeconds(_timeBetweenMultihitAttacks);
            }
            
            if (!skill.Healing)
            {
                if (_targetAffinity == AffinityTypes.WEAK)
                    str += "<color=red>Weakness!\n";
                else if (_targetAffinity == AffinityTypes.RESIST)
                    str += "<color=red>Resistance!\n";
                else if (_targetAffinity == AffinityTypes.NULL)
                    str += "<color=red>Blocked!\n";
                else if (_targetAffinity == AffinityTypes.ABSORB)
                    str += "<color=red>Absorbed!\n";
            }
            
            UIManager.Instance.UpdateText(str);
        }
        else
        {
            _targetAffinity = target.AttemptDamage(skill.BaseDamage, skill.ElementType, skill.Healing);

            str = skill.Name + "\n";

            if (!skill.Healing)
            {
                if (_targetAffinity == AffinityTypes.WEAK)
                    str += "<color=red>Weakness!\n";
                else if (_targetAffinity == AffinityTypes.RESIST)
                    str += "<color=red>Resistance!\n";
                else if (_targetAffinity == AffinityTypes.NULL)
                    str += "<color=red>Blocked!\n";
                else if (_targetAffinity == AffinityTypes.ABSORB)
                    str += "<color=red>Absorbed!\n";
            }
            
            UIManager.Instance.UpdateText(str);
        }

        while (time < duration)
        {
            time += Time.deltaTime;
            yield return null;
        }
    }

    protected void PassTurn()
    {
        UIManager.Instance.UpdateText("");
        _guardVoiceline.Post(gameObject);
        _targetAffinity = AffinityTypes.WEAK;
    }
    
    protected void UseItem() {}

    protected void Guard()
    {
        _animator.Play("Guard");
        UIManager.Instance.UpdateText("");
        _guarding = true;
        _guardVoiceline.Post(gameObject);
        _targetAffinity = AffinityTypes.NONE;
    }

    public virtual void TakeAction()
    {
        _animator.Play("Idle");
    }
}
