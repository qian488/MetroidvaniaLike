using UnityEngine;

public class EntityStats : MonoBehaviour
{
    public StatSetupSO defaultStatSetup;

    public Stat_ResourceGroup resources;
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;
    public Stat_MajorGroup major;

    public float GetPhysicalDamage(out bool isCrit, float scaleFactor = 1f)
    {
        float baseDamage = offense.damage.GetValue();
        float bonusDamage = major.strength.GetValue() * 2f; // Assuming each point of strength gives 2 physical damage
        float totalBaseDamage = baseDamage + bonusDamage;

        float baseCritChance = offense.critChance.GetValue();
        float bounsCritChance = major.agility.GetValue() * 0.3f; // Assuming each point of agility gives 0.3% crit chance
        float critChance = baseCritChance + bounsCritChance;

        float baseCritPower = offense.critPower.GetValue();
        float bonusCritPower = major.strength.GetValue() * 0.5f; // Assuming each point of strength gives 0.5% crit power
        float critPower = (baseCritPower + bonusCritPower) / 100;

        isCrit = UnityEngine.Random.Range(0f, 100f) < critChance;
        float finalDamage = isCrit ? totalBaseDamage * (1 + critPower) : totalBaseDamage;

        return finalDamage * scaleFactor;
    }

    public float GetElementalDamage(out ElementType elementType, float scaleFactor = 1f)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightingDamage = offense.lightingDamage.GetValue();
        float bonusElementalDamage = major.intelligence.GetValue() * 1.5f; // Assuming each point of intelligence gives 1.5 elemental damage

        float highestDamage = 0;
        elementType = ElementType.None;

        if (fireDamage > highestDamage)
        {
            highestDamage = fireDamage;
            elementType = ElementType.Fire;
        }

        if (iceDamage > highestDamage)
        {
            highestDamage = iceDamage;
            elementType = ElementType.Ice;
        }

        if (lightingDamage > highestDamage)
        {
            highestDamage = lightingDamage;
            elementType = ElementType.Lightning;
        }

        if (highestDamage == 0)
        {
            elementType = ElementType.None; // No elemental damage
            return 0;
        }

        // ToDo: 法术伤害的计算公式还没确定，目前先用最高的元素伤害 + 其他元素伤害减半。

        float bonusFireDamage = (fireDamage == highestDamage) ? 0 : fireDamage * 0.5f;
        float bonusIceDamage = (iceDamage == highestDamage) ? 0 : iceDamage * 0.5f;
        float bonusLightingDamage = (lightingDamage == highestDamage) ? 0 : lightingDamage * 0.5f;

        float weakerElementalDamage = bonusFireDamage + bonusIceDamage + bonusLightingDamage;

        float finalDamage = highestDamage + weakerElementalDamage + bonusElementalDamage;
        return finalDamage * scaleFactor;
    }

    public float GetElementalResistance(ElementType elementType)
    {
        float baseResistance = 0;
        float bonusResistance = major.intelligence.GetValue() * 0.5f; // Assuming each point of intelligence gives 0.5% resistance
        switch (elementType)
        {
            case ElementType.Fire:
                baseResistance = defense.fireRes.GetValue();
                break;
            case ElementType.Ice:
                baseResistance = defense.iceRes.GetValue();
                break;
            case ElementType.Lightning:
                baseResistance = defense.lightingRes.GetValue();
                break;
            default:
                return 0; // No resistance for None type
        }
        float totalResistance = baseResistance + bonusResistance;
        float resistanceCap = 75f; // Maximum resistance cap
        float finalResistance = Mathf.Clamp(totalResistance, 0, resistanceCap) / 100;
        return finalResistance;
    }

    public float GetArmorMitigation(float armorReduction)
    {
        float baseArmor = defense.armor.GetValue();
        float bonusArmor = major.vitality.GetValue() * 0.5f; // Assuming each point of vitality gives 0.5 armor
        float totalArmor = baseArmor + bonusArmor;

        float reductionMultiplier = Mathf.Clamp(1 - armorReduction, 0, 1); // Ensure reduction is between 0 and 1
        float effectiveArmor = totalArmor * reductionMultiplier;

        float armorMitigation = effectiveArmor / (effectiveArmor + 100); // Basic armor mitigation formula
        float armorCap = 0.75f; // Maximum armor mitigation cap
        float finalMitigation = Mathf.Clamp(armorMitigation, 0, armorCap);

        return finalMitigation;
    }

    public float GetArmorReduction()
    {
        float finalReduction = offense.armorReduction.GetValue() / 100;

        return finalReduction;
    }

    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 0.5f; // Assuming each point of agility gives 0.5% evasion
        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 75f; // Maximum evasion cap
        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap);
        return finalEvasion;
    }

    public float GetMaxHealth()
    {
        float baseMaxHealth = resources.maxHealth.GetValue();
        float bonusMaxHealth = major.vitality.GetValue() * 5f; // Assuming each point of vitality gives 5 HP
        float finalMaxHealth = baseMaxHealth + bonusMaxHealth;
        return finalMaxHealth;
    }

    public Stat GetStatByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return resources.maxHealth;
            case StatType.HealthRegen: return resources.healthRegen;
            case StatType.MaxMana: return resources.maxMana;
            case StatType.ManaRegen: return resources.manaRegen;

            case StatType.Strength: return major.strength;
            case StatType.Agility: return major.agility;
            case StatType.Intelligence: return major.intelligence;
            case StatType.Vitality: return major.vitality;

            case StatType.AttackSpeed: return offense.attackSpeed;
            case StatType.Damage: return offense.damage;
            case StatType.CritChance: return offense.critChance;
            case StatType.CritPower: return offense.critPower;
            case StatType.ArmorReduction: return offense.armorReduction;

            case StatType.FireDamage: return offense.fireDamage;
            case StatType.IceDamage: return offense.iceDamage;
            case StatType.LightningDamage: return offense.lightingDamage;

            case StatType.Armor: return defense.armor;
            case StatType.Evasion: return defense.evasion;

            case StatType.IceResistance: return defense.iceRes;
            case StatType.FireResistance: return defense.fireRes;
            case StatType.LiquidResistance: return defense.lightingRes;

            default:
                Debug.LogWarning($"StatType {type} is not supported.");
                return null;
        }
    }

    [ContextMenu("Update Default Stat Setup")]
    public void ApplyDefaultStatSetup()
    {
        if(defaultStatSetup == null)
        {
            Debug.Log("No default stat setup assigned");
            return;
        }

        resources.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resources.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);
        resources.maxMana.SetBaseValue(defaultStatSetup.maxMana);
        resources.manaRegen.SetBaseValue(defaultStatSetup.manaRegen);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.damage.SetBaseValue(defaultStatSetup.damage);
        offense.critChance.SetBaseValue(defaultStatSetup.critChance);
        offense.critPower.SetBaseValue(defaultStatSetup.critPower);
        offense.armorReduction.SetBaseValue(defaultStatSetup.armorReduction);

        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.fireDamage.SetBaseValue(defaultStatSetup.fireDamage);
        offense.lightingDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        defense.armor.SetBaseValue(defaultStatSetup.armor);
        defense.evasion.SetBaseValue(defaultStatSetup.evasion);

        defense.iceRes.SetBaseValue(defaultStatSetup.iceResistance);
        defense.fireRes.SetBaseValue(defaultStatSetup.fireResistance);
        defense.lightingRes.SetBaseValue(defaultStatSetup.lightningResistance);

    }
}
