using UnityEngine;

public class LoreItem : MonoBehaviour
{
    [field:SerializeField] public float Determination { get; private set; }
    [field: SerializeField] public float Compassion { get; private set; }
    [field: SerializeField] public string NpcText { get; private set; }
    [field: SerializeField] public bool GivesKey { get; private set; }
}
