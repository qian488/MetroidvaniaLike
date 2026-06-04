using System.Collections.Generic;
using UnityEngine;

public class PlayerSkillManager : MonoBehaviour
{
    public SkillDash dash { get; private set; }
    public SkillTimeEcho timeEcho { get; private set; }

    public IEnumerable<SkillBase> AllSkills
    {
        get
        {
            if (dash != null) yield return dash;
            if (timeEcho != null) yield return timeEcho;
        }
    }

    private void Awake()
    {
        dash = GetComponentInChildren<SkillDash>();
        timeEcho = GetComponentInChildren<SkillTimeEcho>();
    }

    public SkillBase GetSkillByType(SkillType type)
    {
        return type switch
        {
            SkillType.Dash => dash,
            SkillType.TimeEcho => timeEcho,
            _ => null
        };
    }
}
