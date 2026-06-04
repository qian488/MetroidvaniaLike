using UnityEngine;

public class SkillBase : MonoBehaviour
{
    [Header("General details")]
    [SerializeField] protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    [SerializeField] private float cooldown;
    private float lastUsedTime;

    protected virtual void Awake()
    {
        lastUsedTime -= cooldown;
    }

    public void SetSkillUpgrade(UpgradeData upgrade)
    { 
        upgradeType = upgrade.upgradeType;
        cooldown = upgrade.cooldown;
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

    protected bool Unlocked(SkillUpgradeType upgradeToCheck) => true; // All skills default unlocked - skill tree deprecated

    private bool OnCooldown() => Time.time < lastUsedTime + cooldown;
    public void SetSkillOnCooldown() => lastUsedTime = Time.time;
    public void ResetCooldownBy(float cooldownReduction) => lastUsedTime += cooldownReduction;
    public void ResetCooldown() => lastUsedTime = Time.time;
}
