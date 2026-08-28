using UnityEngine;

public class PinStateChecker : MonoBehaviour
{
    public float fallenAngle = 45f;
    private bool isFallen = false;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Rigidbody rb;
    private MeshRenderer meshRenderer;

    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public bool IsFallen() => isFallen;

    void Update()
    {
        if (isFallen) return;
        
        // 핀이 설정한 각도(45도)보다 더 기울어지면 쓰러짐 처리
        if (Vector3.Angle(transform.up, Vector3.up) > fallenAngle) 
            isFallen = true;
    }

    public void ClearPin()
    {
        if (isFallen)
        {
            rb.isKinematic = true;
            meshRenderer.enabled = false;
            // 핀을 화면 아래로 치움
            transform.position = new Vector3(0, -10, 0);
        }
    }

    public void ResetPin()
    {
        isFallen = false;
        meshRenderer.enabled = true;
        rb.isKinematic = false;
        
        // 속도 초기화 및 처음 위치로 복구
        rb.linearVelocity = rb.angularVelocity = Vector3.zero;
        transform.position = initialPosition;
        transform.rotation = initialRotation;
    }
}