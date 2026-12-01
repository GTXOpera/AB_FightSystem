using UnityEngine;

[CreateAssetMenu]
public class MoveData : ScriptableObject
{

    public string moveName;

    [Header("Data")]
    public float damage = 7f;
    public float pushForce = 2f;



}
