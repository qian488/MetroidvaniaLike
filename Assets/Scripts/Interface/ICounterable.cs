using UnityEngine;

public interface ICounterable
{
    public bool canBeCounter { get;} // 是否可以被弹反
    public void HandleCounter();

    //ToDo: 弹反需要优化 添加屏幕抖动
}
