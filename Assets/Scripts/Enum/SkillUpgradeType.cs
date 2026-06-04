using UnityEngine;

public enum SkillUpgradeType
{
    // ------- Dash Tree -------
    Dash, // Dash to avoid damage
    Dash_CloneOnStart, // create a clone when dash starts
    Dash_CloneOnStartAndArrival, // create a clone when dash starts and ends
    Dash_ShardOnStart, // create a shard when dash starts
    Dash_ShardOnStartAndArrival, // create a shard when dash starts and ends

    // ------- TimeEcho Tree -------
    TimeEcho, // Create a time echo that distracts enemies
    TimeEcho_TimelessAttack, // Echo can perform 1 attack
    TimeEcho_HealingWise, // When echo dies, releases healing wisp
    TimeEcho_Cleanse, // Healing wisp reduces negative status duration by 1s
    TimeEcho_QuickThinking, // Healing wisp reduces other skill cooldowns by 1s
}
