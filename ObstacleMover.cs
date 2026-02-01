using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        // If it goes past the player, disable it so it can be reused
        if (transform.position.z < -20f)
        {
            gameObject.SetActive(false);
        }
    }
}