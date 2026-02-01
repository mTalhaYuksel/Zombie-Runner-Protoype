using UnityEngine;

[ExecuteInEditMode]

public class FPSLimit : MonoBehaviour
{
    [SerializeField] private int frameCap =60;
    void Start() { Application.targetFrameRate = frameCap; }
}
