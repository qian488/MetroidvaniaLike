using UnityEngine;

public class HealingWispController : MonoBehaviour
{
    [Header("Wisp settings")]
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float collectRadius = 1.5f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float healAmount = 20f;
    [SerializeField] private float cleanseDuration = 1f;
    [SerializeField] private float cooldownReduction = 1f;

    [Header("Float animation")]
    [SerializeField] private float floatSpeed = 4f;
    [SerializeField] private float floatRange = 0.25f;

    private bool hasCleanse;
    private bool hasQuickThinking;
    private Transform player;
    private PlayerSkillManager skillManager;
    private EntityHealth playerHealth;
    private EntityStatusHandler playerStatus;
    private Vector3 startPosition;
    private float timer;
    private float spawnProtection = 0.5f;

    private void Start()
    {
        startPosition = transform.position;
        timer = lifeTime;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            skillManager = playerObj.GetComponent<PlayerSkillManager>();
            playerHealth = playerObj.GetComponent<EntityHealth>();
            playerStatus = playerObj.GetComponent<EntityStatusHandler>();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        spawnProtection -= Time.deltaTime;

        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
        Vector3 floatPos = startPosition + new Vector3(0f, yOffset, 0f);

        if (player != null)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            transform.position += dir * (moveSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = floatPos;
        }

        if (spawnProtection <= 0f && player != null &&
            Vector2.Distance(transform.position, player.position) <= collectRadius)
        {
            Collect();
        }

        if (timer <= 0f)
            Destroy(gameObject);
    }

    public void Initialize(bool cleanse, bool quickThinking)
    {
        hasCleanse = cleanse;
        hasQuickThinking = quickThinking;
    }

    private void Collect()
    {
        if (playerHealth != null)
            playerHealth.IncreaseHealth(healAmount);

        if (hasCleanse && playerStatus != null)
        {
            playerStatus.StopAllCoroutines();
            playerStatus.ClearStatusEffects();
        }

        if (hasQuickThinking && skillManager != null)
        {
            foreach (var skill in skillManager.AllSkills)
            {
                skill.ResetCooldownBy(cooldownReduction);
            }
        }

        Destroy(gameObject);
    }
}
