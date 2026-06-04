using UnityEngine;

public class SkillDash : SkillBase
{
    [Header("Dash Clone")]
    [SerializeField] private GameObject dashClonePrefab;

    [Header("Dash Shard")]
    [SerializeField] private GameObject dashShardPrefab;

    private Player player;

    protected override void Awake()
    {
        base.Awake();
        player = GetComponentInParent<Player>();
    }

    public void OnStartEffect()
    {
        if(Unlocked(SkillUpgradeType.Dash_CloneOnStart) || Unlocked(SkillUpgradeType.Dash_CloneOnStartAndArrival))
        {
            CreateClone();
        }

        if(Unlocked(SkillUpgradeType.Dash_ShardOnStart) || Unlocked(SkillUpgradeType.Dash_ShardOnStartAndArrival))
        {
            CreateShard();
        }
    }

    public void OnEndEffect()
    {
        if(Unlocked(SkillUpgradeType.Dash_CloneOnStartAndArrival))
        {
            CreateClone();
        }

        if(Unlocked(SkillUpgradeType.Dash_ShardOnStartAndArrival))
        {
            CreateShard();
        }
    }

    private void CreateClone()
    {
        if (dashClonePrefab == null) return;

        GameObject clone = Instantiate(dashClonePrefab, player.transform.position, Quaternion.identity);
        DashCloneController controller = clone.GetComponent<DashCloneController>();
        if (controller != null)
        {
            SpriteRenderer playerSr = player.GetComponentInChildren<SpriteRenderer>();
            controller.Initialize(playerSr != null ? playerSr.sprite : null, player.facingDirection);
        }
    }

    private void CreateShard()
    {
        if (dashShardPrefab == null) return;

        Instantiate(dashShardPrefab, player.transform.position, Quaternion.identity);
    }
}
