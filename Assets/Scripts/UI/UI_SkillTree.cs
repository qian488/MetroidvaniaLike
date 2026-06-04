using System;
using UnityEngine;

[Obsolete("Skill tree is deprecated. Will be replaced with UIFramework-based UI.")]
public class UI_SkillTree : MonoBehaviour
{
    [SerializeField] private int skillPoints;
    [SerializeField] private UI_TreeConnectionHandler[] parentNodes; 
    public PlayerSkillManager skillManager { get; private set; }

    private void Awake()
    {
        skillManager = FindAnyObjectByType<PlayerSkillManager>();
        if (skillManager == null) Debug.LogError("No PlayerSkillManager found in the scene.");
    }

    private void Start()
    {
        UpdateAllConnections();
    }

    [ContextMenu("Reset Skill Tree")]
    public void RefundAllSkill()
    {
        UI_SkillTreeNode[] skillNodes = GetComponentsInChildren<UI_SkillTreeNode>(true);
        foreach (var node in skillNodes)
        {
            node.Refund();
        }
    }


    [ContextMenu("Update All Connections")]
    public void UpdateAllConnections()
    {
        foreach (var node in parentNodes)
        {
            node.UpdateAllConnections();
        }
    }

    public bool EnoughSkillPoints(int cost) => skillPoints >= cost;
    public void RemoveSkillPoints(int cost) => skillPoints -= cost;
    public void AddSkillPoints(int amount) => skillPoints += amount;
}
