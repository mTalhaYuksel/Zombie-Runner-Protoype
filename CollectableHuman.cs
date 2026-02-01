using UnityEngine;

public class CollectableHuman : MonoBehaviour
{
    private bool isCollected = false;

    // Returns true ONLY the first time it is called
    public bool TryCollect()
    {
        if (isCollected) return false;

        isCollected = true;
        return true;
    }
}