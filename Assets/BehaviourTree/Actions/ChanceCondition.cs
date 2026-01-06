using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Chance", story: "[chance] to succeed ( out of 1 )", category: "Conditions", id: "3ca85854a3421fc581db55964093d68f")]
public partial class ChanceCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> Chance;

    public override bool IsTrue()
    {
        if (Chance == null) return false;

        float chance = Mathf.Clamp01(Chance.Value);
        return UnityEngine.Random.value <= chance;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
