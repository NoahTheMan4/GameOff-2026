using UnityEngine;

public class MasterCamera : MonoBehaviour
{
    public enum CameraState { FixedSnapshot, FullPlayerFollow, TallVerticalShaft }

    [Header("Core Tracking Settings")]
    [SerializeField] private float transitionSpeed = 12f;
    [SerializeField] private float turnSmoothSpeed = 6f;
    [SerializeField] private float verticalSmoothSpeed = 10f;
    [SerializeField] private float lookAheadDistance = 1f;
    public Vector3 cameraOffset = new Vector3(0, 0, -10);

    [Header("Heavy Impact Thud")]
    [SerializeField] private float thudDepth = 0.35f;
    [SerializeField] private float thudRecoverySpeed = 14f;

    public CameraState currentState = CameraState.FixedSnapshot;

    private Vector3 targetFixedCoordinates;
    private float lockedHorizontalX = 0f;
    private float currentLookAheadX = 0f;
    private float currentOffsetY = 0f;
    private float currentThudY = 0f;

    public PlayerMovement pM;

    void Start()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, cameraOffset.z);
        targetFixedCoordinates = transform.position;
    }

    void Update()
    {
        if (pM == null) return;

        if (pM.isGroundSlamming)
        {
            cameraOffset.y = -3f;
        }
        else
        {
            cameraOffset.y = 0f;
        }

        currentThudY = Mathf.Lerp(currentThudY, 0f, thudRecoverySpeed * Time.deltaTime);
    }

    void LateUpdate()
    {
        if (PlayerMovement.Instance == null) return;

        UpdateLookAhead();
        currentOffsetY = Mathf.Lerp(currentOffsetY, cameraOffset.y, verticalSmoothSpeed * Time.deltaTime);

        Vector3 playerPos = PlayerMovement.Instance.transform.position;

        switch (currentState)
        {
            case CameraState.FixedSnapshot:
                Vector3 fixedDest = new Vector3(
                    targetFixedCoordinates.x,
                    targetFixedCoordinates.y + currentThudY,
                    cameraOffset.z
                );
                transform.position = Vector3.MoveTowards(transform.position, fixedDest, transitionSpeed * Time.deltaTime);
                break;

            case CameraState.FullPlayerFollow:
                transform.position = new Vector3(
                    playerPos.x + currentLookAheadX,
                    playerPos.y + currentOffsetY + currentThudY,
                    cameraOffset.z
                );
                break;

            case CameraState.TallVerticalShaft:
                float smoothX = Mathf.MoveTowards(transform.position.x, lockedHorizontalX, transitionSpeed * Time.deltaTime);
                transform.position = new Vector3(
                    smoothX,
                    playerPos.y + currentOffsetY + currentThudY,
                    cameraOffset.z
                );
                break;
        }
    }

    public void TriggerHeavyThud()
    {
        currentThudY = -thudDepth;
    }

    private void UpdateLookAhead()
    {
        float targetX = 0f;

        if (pM != null)
        {
            if (pM.right)
            {
                targetX = lookAheadDistance;
            }
            else if (pM.left)
            {
                targetX = -lookAheadDistance;
            }
        }

        currentLookAheadX = Mathf.Lerp(currentLookAheadX, targetX, turnSmoothSpeed * Time.deltaTime);
    }

    public void SetToFixedRoom(Vector3 roomCoordinates)
    {
        currentState = CameraState.FixedSnapshot;
        targetFixedCoordinates = roomCoordinates;
    }

    public void SetToVerticalRoom(float fixedXPosition)
    {
        currentState = CameraState.TallVerticalShaft;
        lockedHorizontalX = fixedXPosition;
    }

    public void SetToFullFollow()
    {
        currentState = CameraState.FullPlayerFollow;
    }
}