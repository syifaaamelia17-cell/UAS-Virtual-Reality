using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TourController : MonoBehaviour
{
    [System.Serializable]
    public class TourSpot
    {
        public string spotName;
        public string description;
        public Vector3 cameraPosition;
        public Vector3 lookAtTarget;
    }

    [Header("Tour Spots")]
    public List<TourSpot> spots = new List<TourSpot>();

    [Header("Camera")]
    public Camera tourCamera;
    public float lookSensitivity = 120f;
    public bool allowUserLook = true;

    [Header("Auto Tour")]
    public bool autoTour = true;
    public float holdDuration = 5f;

    [Header("Transition")]
    public float transitionDuration = 2.5f;

    [Header("UI")]
    public Text spotNameText;
    public Text spotDescText;
    public Button prevButton;
    public Button nextButton;

    int currentIndex = 0;
    bool isTransitioning;
    float transitionProgress;
    Vector3 transitionStartPos;
    Quaternion transitionStartRot;
    Vector3 targetPosition;
    Quaternion targetRotation;
    float pitch;
    float yaw;
    float autoTimer;
    bool autoPaused;

    void Start()
    {
        if (spots.Count == 0) SetupDefaultSpots();
        if (prevButton) prevButton.onClick.AddListener(() => { autoPaused = true; PrevSpot(); });
        if (nextButton) nextButton.onClick.AddListener(() => { autoPaused = true; NextSpot(); });
        if (tourCamera == null) tourCamera = Camera.main;
        GoToSpot(0, false);
        autoTimer = holdDuration;
    }

    void SetupDefaultSpots()
    {
        Vector3 monasCenter = new Vector3(0, 65, 0);
        spots = new List<TourSpot>
        {
            new TourSpot {
                spotName = "Pintu Masuk",
                description = "Selamat datang di Monumen Nasional (Monas).\nIkon kota Jakarta setinggi 132 meter.",
                cameraPosition = new Vector3(-80, 12, -120),
                lookAtTarget = monasCenter
            },
            new TourSpot {
                spotName = "Pelataran Monas",
                description = "Lapangan luas dengan pemandangan Tugu Monas.\nTempat favorit warga Jakarta.",
                cameraPosition = new Vector3(-40, 3, -30),
                lookAtTarget = monasCenter
            },
            new TourSpot {
                spotName = "Bawah Monas",
                description = "Menyaksikan kemegahan Tugu Monas dari bawah.\nLidah api berlapis emas 35 kg.",
                cameraPosition = new Vector3(-15, 3, -30),
                lookAtTarget = new Vector3(0, 100, 0)
            },
            new TourSpot {
                spotName = "Puncak Monas",
                description = "Pemandangan 360° Jakarta dari ketinggian 115 meter.",
                cameraPosition = new Vector3(0, 118, 5),
                lookAtTarget = new Vector3(0, 0, -200)
            }
        };
    }

    void Update()
    {
        if (isTransitioning)
        {
            transitionProgress += Time.deltaTime / transitionDuration;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(transitionProgress));

            tourCamera.transform.position = Vector3.Lerp(transitionStartPos, targetPosition, t);
            tourCamera.transform.rotation = Quaternion.Slerp(transitionStartRot, targetRotation, t);

            if (transitionProgress >= 1f)
            {
                tourCamera.transform.position = targetPosition;
                tourCamera.transform.rotation = targetRotation;
                isTransitioning = false;

                Vector3 dir = targetRotation * Vector3.forward;
                yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                pitch = -Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;

                autoTimer = holdDuration;
            }
            return;
        }

        if (allowUserLook && Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                autoPaused = true;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                float sens = lookSensitivity * 0.003f;
                pitch -= delta.y * sens;
                yaw += delta.x * sens;
                pitch = Mathf.Clamp(pitch, -85f, 85f);
                tourCamera.transform.localRotation = Quaternion.Euler(pitch, yaw, 0);
            }
        }

        if (autoTour && !autoPaused && !isTransitioning)
        {
            autoTimer -= Time.deltaTime;
            if (autoTimer <= 0f)
                NextSpot();
        }
    }

    public void GoToSpot(int index, bool animate = true)
    {
        if (index < 0 || index >= spots.Count) return;
        currentIndex = index;
        var spot = spots[currentIndex];

        targetPosition = spot.cameraPosition;
        targetRotation = Quaternion.LookRotation(spot.lookAtTarget - spot.cameraPosition);

        if (!animate)
        {
            tourCamera.transform.position = targetPosition;
            tourCamera.transform.rotation = targetRotation;

            Vector3 dir = targetRotation * Vector3.forward;
            yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            pitch = -Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;
        }
        else
        {
            transitionStartPos = tourCamera.transform.position;
            transitionStartRot = tourCamera.transform.rotation;
            transitionProgress = 0f;
            isTransitioning = true;
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        var spot = spots[currentIndex];
        if (spotNameText) spotNameText.text = spot.spotName;
        if (spotDescText) spotDescText.text = spot.description;
        if (prevButton) prevButton.interactable = currentIndex > 0;
        if (nextButton) nextButton.interactable = currentIndex < spots.Count - 1;
    }

    public void NextSpot() => GoToSpot((currentIndex + 1) % spots.Count, true);
    public void PrevSpot() => GoToSpot(Mathf.Max(currentIndex - 1, 0), true);
}
