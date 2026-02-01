using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("Collisions")]
    public float memberRadius = 0.5f;
    public float separationForce = 50f;

    [Header("Movement & Road")]
    public float sensitivity = 0.5f;
    public float smoothSpeed = 10f;
    public float roadLimit = 4.0f;

    [Header("Crowd Logic")]
    public string humanPoolTag = "PlayerMember";
    public int maxPlayers = 99;
    public float radiusScale = 0.4f;
    public float followDelay = 0.05f;
    public float leaderZOffset = -1.5f;

    //[Header("Crowd Shape")]
    //public float horizontalWidth = 1.5f;
    //public float verticalDepth = 1.0f;

    [Header("Snake Movement")]
    [Range(0.01f, 0.5f)]
    public float snakeLagFactor = 0.1f;

    [Header("Flock Wobble")]
    public float wobbleSpeed = 2f;
    public float wobbleAmount = 0.1f;

    private List<Transform> members = new List<Transform>();
    private Vector3 targetPosition;

    // Track collected humans to prevent double-collection
    private HashSet<GameObject> collectedHumans = new HashSet<GameObject>();

    void Start()
    {
        AddMember();
        targetPosition = transform.position;
    }

    void Update()
    {
        HandleInput();
        MoveParent();
        UpdateCrowdLayout();
        HandleCollisions();
    }

    void HandleInput()
    {
        float inputX = 0;
        if (Input.GetMouseButton(0)) inputX = Input.GetAxis("Mouse X") * sensitivity * 10f;
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
            inputX = Input.GetTouch(0).deltaPosition.x * sensitivity * Time.deltaTime;

        targetPosition.x += inputX;
        targetPosition.x = Mathf.Clamp(targetPosition.x, -roadLimit, roadLimit);
    }

    void MoveParent()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
    }

    public void TryCollectHuman(GameObject human)
    {
        
        if (collectedHumans.Contains(human))
            return;

        
        collectedHumans.Add(human);

       
        human.SetActive(false);

        
        AddMember();

        
        StartCoroutine(CleanupHumanTracking(human));
    }

    private System.Collections.IEnumerator CleanupHumanTracking(GameObject human)
    {
        yield return new WaitForSeconds(1f);
        collectedHumans.Remove(human);
    }

    public void AddMember()
    {
        
        if (members.Count >= maxPlayers)
        {
            // Remove first member (at index 0)
            Transform centerMember = members[0];
            members.RemoveAt(0);
            centerMember.gameObject.SetActive(false);
        }

        // Fetch from pool
        GameObject newMember = ObjectPooler.Instance.SpawnFromPool(humanPoolTag, transform.position, Quaternion.identity);

        if (newMember != null)
        {
            // Parent to this controller
            newMember.transform.SetParent(transform);

            // Initialize sensor
            MemberSensor sensor = newMember.GetComponent<MemberSensor>();
            if (sensor != null) sensor.Init(this);

            
            members.Add(newMember.transform);
        }
    }

    void HandleCollisions()
    {
        for (int i = 0; i < members.Count; i++)
        {
            for (int j = i + 1; j < members.Count; j++)
            {
                Transform p1 = members[i];
                Transform p2 = members[j];

                Vector3 diff = p1.localPosition - p2.localPosition;
                float dist = diff.magnitude;

                if (dist < memberRadius)
                {
                    Vector3 pushDir = dist == 0 ? Random.onUnitSphere : diff.normalized;
                    pushDir.y = 0;

                    // Push both away from each other
                    float pushAmount = separationForce * Time.deltaTime * 0.5f;
                    p1.localPosition += pushDir * pushAmount;
                    p2.localPosition -= pushDir * pushAmount;
                }
            }
        }
    }

    void UpdateCrowdLayout()
    {
        for (int i = 0; i < members.Count; i++)
        {
            // Vogel's spiral
            float goldenAngle = 137.5f * Mathf.Deg2Rad;
            float r = radiusScale * Mathf.Sqrt(i);
            float theta = i * goldenAngle;

            float x = r * Mathf.Cos(theta);
            float z = r * Mathf.Sin(theta);

            // Road clamp
            float currentWorldX = transform.position.x + x;
            x = Mathf.Clamp(x, -roadLimit - transform.position.x, roadLimit - transform.position.x);

            // Flock wobble
            float wobbleX = Mathf.Sin(Time.time * wobbleSpeed + (i * 0.7f)) * wobbleAmount;

            Vector3 targetLocalPos = new Vector3(x + wobbleX, 0, z + leaderZOffset);

            // Smooth movement
            members[i].localPosition = Vector3.Lerp(members[i].localPosition, targetLocalPos, Time.deltaTime * smoothSpeed);
        }
    }
}