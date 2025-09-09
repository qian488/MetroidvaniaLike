using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Stat 
{
    [SerializeField] private float baseValue; // 基础值
    [SerializeField] private List<StatModifier> modifiers = new List<StatModifier>();

    private bool needToReCalculated = true;
    private float finalValue;
    // ToDo: 应该可以同时支持获取基础值和运算后的值，暂时直接使用运算后的数值
    public float GetValue()
    {
        if (needToReCalculated)
        {
            finalValue = GetFinalValue();
            needToReCalculated = false;
        }
        return finalValue;
    }

    public void SetBaseValue(float value) => baseValue = value;

    public void AddModifier(float value,string source)
    {
        StatModifier modToAdd = new StatModifier(value,source);
        modifiers.Add(modToAdd);
        needToReCalculated = true;
    }

    public void RemoveModifier(string source)
    {
        modifiers.RemoveAll(mod => mod.source == source);
        needToReCalculated = true;
    }

    private float GetFinalValue()
    {
        float finalValue = baseValue;

        foreach (StatModifier modifier in modifiers)
        {
            finalValue += modifier.value;
        }

        return finalValue;
    }
}

[Serializable]
public class StatModifier
{
    public float value;
    public string source;

    public StatModifier(float value, string source)
    {
        this.value = value;
        this.source = source;
    }
}
