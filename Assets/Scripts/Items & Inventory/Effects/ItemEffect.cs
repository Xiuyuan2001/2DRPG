using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemEffect : ScriptableObject
{
    public virtual void ExecuteEffect(Transform _enemeyPosition)
    {
        Debug.Log("Effect Executed!");
    }
}
