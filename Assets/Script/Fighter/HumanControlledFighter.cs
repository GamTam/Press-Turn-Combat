using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class HumanControlledFighter : Fighter
{
    public override void TakeAction()
    {
        base.TakeAction();
        _guarding = false;
        _animator.SetBool("Selected", true);
        UIManager.Instance.UpdateText("");
        UIManager.Instance.UpdateFighterName(_stats.Name);
        UIManager.Instance.ToggleActionButtonVisibility(true);
        UIManager.Instance.UpdateSkillList(Skills.ToList());
        UIManager.Instance.OnPlayerFighterAction += UseSkill;
    }

    private void UseSkill(Fighter target, FightActions actions, Skill skill)
    {
        _animator.SetBool("Selected", false);
        StartCoroutine(UseSkillCoroutine(target, actions, skill));
    }

    private IEnumerator UseSkillCoroutine(Fighter target, FightActions actions, Skill skill)
    {
       switch (actions)
        {
            case FightActions.Fight:
                yield return StartCoroutine(BasicAttack(target));
                break;
            case FightActions.Skill:
                yield return StartCoroutine(UseSkill(skill, target));
                break;
            case FightActions.Guard:
                Guard();
                yield return new WaitForSeconds(0.75f);
                break;
            case FightActions.Pass:
                PassTurn();
                yield return new WaitForSeconds(0.75f);
                break;
        }

        UIManager.Instance.ToggleActionButtonVisibility(false);
        UIManager.Instance.OnPlayerFighterAction -= UseSkill;

        _currentTeam.EndFighterAction(_targetAffinity);
    }
}
