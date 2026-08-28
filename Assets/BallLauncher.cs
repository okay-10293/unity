using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BallLauncher : MonoBehaviour
{
    [Header("발사 설정")]
    public float maxLaunchForce = 600f;
    public float minLaunchForce = 100f;
    public float chargeRate = 200f;
    public float autoResetTime = 15f;
    public float moveSpeed = 5f;

    [Header("랜덤 범위 설정")]
    public float minRandomRange = 0.01f;
    public float maxRandomRange = 0.06f;

    [Header("질량(Mass) 설정")]
    public float minMass = 0.4f;
    public float maxMass = 1.0f;

    [Header("UI 연결")]
    public GameObject powerBarUI;
    public Slider powerSlider;
    public Image fillImage;

    private float currentLaunchForce;
    private bool isCharging, isLaunched, isResetting, isWaitingForPins;
    private Vector3 startPosition;
    private GameManager gameManager;
    private Rigidbody rb;

    void Awake()
    {
        gameManager = Object.FindFirstObjectByType<GameManager>();
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        startPosition = transform.position;
        if (powerBarUI != null) powerBarUI.SetActive(false);
    }

    void Update()
    {
        // 조작 키 추가
        if (Input.GetKeyDown(KeyCode.F)) SetMaxRandomRange(0.01f);
        if (Input.GetKeyDown(KeyCode.K)) SetMaxRandomRange(0.06f);

        if (isLaunched && !isResetting && transform.position.y < -100f)
        {
            StopAllCoroutines();
            StartCoroutine(AutoReset(0f));
            return;
        }

        if (isLaunched || isResetting || isWaitingForPins) return;

        if (!isCharging)
        {
            float x = Input.GetAxis("Horizontal");
            transform.Translate(new Vector3(x, 0, 0) * moveSpeed * Time.deltaTime);
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, -1f, 1f), transform.position.y, transform.position.z);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            isCharging = true;
            currentLaunchForce = minLaunchForce;
            if (powerBarUI != null) powerBarUI.SetActive(true);
        }

        if (isCharging && Input.GetKey(KeyCode.Space))
        {
            currentLaunchForce = Mathf.Clamp(currentLaunchForce + chargeRate * Time.deltaTime, minLaunchForce, maxLaunchForce);
            float fillRatio = (currentLaunchForce - minLaunchForce) / (maxLaunchForce - minLaunchForce);
            if (powerSlider != null) powerSlider.value = fillRatio;
            if (fillImage != null) fillImage.color = Color.Lerp(Color.green, Color.red, fillRatio);
        }

        if (isCharging && Input.GetKeyUp(KeyCode.Space))
        {
            isLaunched = true;
            isCharging = false;
            if (powerBarUI != null) powerBarUI.SetActive(false);

            float powerRatio = (currentLaunchForce - minLaunchForce) / (maxLaunchForce - minLaunchForce);
            rb.mass = Mathf.Lerp(minMass, maxMass, powerRatio);

            float currentRandomOffset = Mathf.Lerp(minRandomRange, maxRandomRange, powerRatio);
            float rx = Random.Range(-currentRandomOffset, currentRandomOffset);
            Vector3 shotDir = new Vector3(rx, 0, 1).normalized;

            rb.isKinematic = false;
            rb.AddForce(shotDir * currentLaunchForce, ForceMode.Impulse);
            StartCoroutine(AutoReset(autoResetTime));
        }
    }

    IEnumerator AutoReset(float delay)
    {
        if (delay > 0) yield return new WaitForSeconds(delay);
        if (isResetting) yield break;
        isResetting = true;

        gameManager?.OnBallReset();

        rb.linearVelocity = rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.mass = maxMass;
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;

        yield return new WaitForFixedUpdate();
        rb.isKinematic = false;

        isWaitingForPins = true;
        yield return new WaitForSeconds(2.0f);
        isWaitingForPins = false;
        isLaunched = isResetting = false;
    }

    void SetMaxRandomRange(float newValue)
    {
        maxRandomRange = newValue;
        Debug.Log("Max Random Range 변경됨: " + maxRandomRange);
    }
}