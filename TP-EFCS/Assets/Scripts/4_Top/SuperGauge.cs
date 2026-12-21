using UnityEngine;

// Jauge de superpouvoir à 3 boîtes
// Elle se remplit avec le temps en infligeant des dégâts
public class SuperGauge : MonoBehaviour
{
    public const int BoxCount = 3;

    [SerializeField, Min(0)] private float fillPerSecond = 0.04f;
    [SerializeField, Min(0)] private float fillPerDamage = 0.03f;

    // Suggestion de claude : Valeur entre 0 et BoxCount Ex. 1.5 = une boîte pleine et une à moitié.
    public float Value { get; private set; }
    public int FullBoxes => (int)Value;

    public void ResetGauge()
    {
        Value = 0;
    }

    public void PassiveFill(float deltaTime)
    {
        Add(fillPerSecond * deltaTime);
    }

    public void AddFromDamage(float damage)
    {
        Add(damage * fillPerDamage);
    }

    public void Add(float boxes)
    {
        Value = Mathf.Clamp(Value + boxes, 0, BoxCount);
    }

    public bool CanSpend(int boxes)
    {
        return FullBoxes >= boxes;
    }

    public bool TrySpend(int boxes)
    {
        if (!CanSpend(boxes)) return false;

        Value -= boxes;
        return true;
    }
}
