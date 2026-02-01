using UnityEngine;

public class MemberSensor : MonoBehaviour
{
    private PlayerController manager;

    public void Init(PlayerController controller)
    {
        manager = controller;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (manager == null) return;

        if (other.CompareTag("Human"))
        {
            // Let the manager handle the collection logic
            // This prevents multiple triggers from different members
            manager.TryCollectHuman(other.gameObject);
        }
    }
}