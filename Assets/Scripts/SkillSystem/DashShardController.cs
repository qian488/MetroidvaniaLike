using UnityEngine;

public class DashShardController : MonoBehaviour
{
    [Header("Shard settings")]
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float collectRadius = 1.5f;
    [SerializeField] private float cooldownReduction = 2f;

    [Header("Float animation")]
    [SerializeField] private float floatSpeed = 3f;
    [SerializeField] private float floatRange = 0.3f;

    private Transform player;
    private PlayerSkillManager skillManager;
    private Vector3 startPosition;
    private float timer;
    private float spawnProtection = 0.3f;

    private void Start()
    {
        startPosition = transform.position;
        timer = lifeTime;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            skillManager = playerObj.GetComponent<PlayerSkillManager>();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        spawnProtection -= Time.deltaTime;

        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
        transform.position = startPosition + new Vector3(0f, yOffset, 0f);

        if (spawnProtection > 0f) return;

        if (player != null && Vector2.Distance(transform.position, player.position) <= collectRadius)
        {
            Collect();
        }

        if (timer <= 0f)
            Destroy(gameObject);
    }

    private void Collect()
    {
        if (skillManager != null)
        {
            foreach (var skill in skillManager.AllSkills)
            {
                skill.ResetCooldownBy(cooldownReduction);
            }
        }

        Destroy(gameObject);
    }
}
