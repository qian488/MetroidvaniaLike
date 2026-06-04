using UnityEngine;

public class SkillTimeEcho : SkillBase
{
    [Header("Echo Prefab")]
    [SerializeField] private GameObject echoPrefab;

    private Player player;

    protected override void Awake()
    {
        base.Awake();
        player = GetComponentInParent<Player>();
    }

    public bool UseEcho(Vector2 position, int facingDirection)
    {
        if (!CanUseSkill()) return false;
        SetSkillOnCooldown();

        GameObject echo = Instantiate(echoPrefab, position, Quaternion.identity);
        TimeEchoController controller = echo.GetComponent<TimeEchoController>();
        if (controller != null)
        {
            SpriteRenderer playerSr = player.GetComponentInChildren<SpriteRenderer>();
            controller.Initialize(
                playerSr != null ? playerSr.sprite : null,
                facingDirection,
                Unlocked(SkillUpgradeType.TimeEcho_TimelessAttack),
                Unlocked(SkillUpgradeType.TimeEcho_HealingWise),
                Unlocked(SkillUpgradeType.TimeEcho_Cleanse),
                Unlocked(SkillUpgradeType.TimeEcho_QuickThinking)
            );
        }

        return true;
    }
}
