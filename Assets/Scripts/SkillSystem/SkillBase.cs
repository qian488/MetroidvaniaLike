using UnityEngine;

public class SkillBase : MonoBehaviour
{
    [Header("General details")]
    [SerializeField] private float cooldown;
    private float lastUsedTime;

    protected virtual void Awake()
    {
        lastUsedTime -= cooldown;
    }

    public bool CanUseSkill()
    {
        if (OnCooldown())
        {
            Debug.Log($"Skill {name} is on cooldown. Time left: {lastUsedTime + cooldown - Time.time} seconds.");
            return false;
        }

        // mana check
        // unlock check

        return true;
    }

    private bool OnCooldown() => Time.time < lastUsedTime + cooldown;
    public void SetSkillOnCooldown() => lastUsedTime = Time.time;
    public void ResetCooldownBy(float cooldownReduction) => lastUsedTime += cooldownReduction;
    public void ResetCooldown() => lastUsedTime = Time.time;
}
