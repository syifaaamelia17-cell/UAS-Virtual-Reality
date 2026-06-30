using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Hotspot : MonoBehaviour
{
    [Header("Info")]
    public string title = "Monumen Nasional";
    public string infoText = "Tugu Monas dibangun tahun 1961-1975.";
    public Sprite infoImage;

    [Header("Visual")]
    public GameObject highlightRing;
    public Color idleColor = Color.white;
    public Color hoverColor = Color.yellow;

    [Header("UI")]
    public GameObject infoPanel;
    public Text titleText;
    public Text infoTextComponent;
    public Image infoImageComponent;
    public Button closeButton;
    public Text promptText;

    [Header("Settings")]
    public float interactionRange = 30f;
    public float fadeDuration = 0.3f;

    Camera playerCamera;
    bool isShowing = false;
    bool wasInRange = false;
    CanvasGroup panelCanvasGroup;
    Transform playerTransform;
    CanvasGroup promptCanvasGroup;

    void Start()
    {
        playerCamera = Camera.main;
        if (playerCamera) playerTransform = playerCamera.transform;

        if (infoPanel)
        {
            panelCanvasGroup = infoPanel.GetComponent<CanvasGroup>();
            if (!panelCanvasGroup) panelCanvasGroup = infoPanel.AddComponent<CanvasGroup>();
            infoPanel.SetActive(false);
        }

        if (promptText)
        {
            promptCanvasGroup = promptText.GetComponent<CanvasGroup>();
            if (!promptCanvasGroup) promptCanvasGroup = promptText.gameObject.AddComponent<CanvasGroup>();
            promptText.gameObject.SetActive(false);
        }

        if (highlightRing) highlightRing.SetActive(false);

        if (closeButton) closeButton.onClick.AddListener(HideInfo);
    }

    void Update()
    {
        if (!playerCamera) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        bool inRange = dist <= interactionRange;

        if (highlightRing) highlightRing.SetActive(inRange);

        if (inRange)
        {
            if (!wasInRange)
            {
                wasInRange = true;
                if (promptText)
                {
                    promptText.gameObject.SetActive(true);
                    StartCoroutine(FadePrompt(0, 1));
                }
            }

            if (Input.GetMouseButtonDown(0) && !isShowing)
                ShowInfo();
        }
        else
        {
            if (wasInRange)
            {
                wasInRange = false;
                if (promptText)
                    StartCoroutine(FadePrompt(promptCanvasGroup.alpha, 0));
            }
        }
    }

    IEnumerator FadePrompt(float from, float to)
    {
        if (!promptCanvasGroup) yield break;
        float t = 0;
        promptCanvasGroup.alpha = from;
        promptText.gameObject.SetActive(true);
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            promptCanvasGroup.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }
        promptCanvasGroup.alpha = to;
        if (to == 0) promptText.gameObject.SetActive(false);
    }

    void ShowInfo()
    {
        if (!infoPanel) return;
        isShowing = true;
        infoPanel.SetActive(true);
        if (titleText) titleText.text = title;
        if (infoTextComponent) infoTextComponent.text = infoText;
        if (infoImageComponent && infoImage) infoImageComponent.sprite = infoImage;

        if (promptCanvasGroup)
        {
            StopAllCoroutines();
            promptCanvasGroup.alpha = 0;
            promptText.gameObject.SetActive(false);
        }

        if (panelCanvasGroup)
        {
            panelCanvasGroup.alpha = 0;
            StartCoroutine(FadeIn());
        }
        else
        {
            panelCanvasGroup.alpha = 1;
        }
    }

    IEnumerator FadeIn()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (panelCanvasGroup) panelCanvasGroup.alpha = t / fadeDuration;
            yield return null;
        }
        if (panelCanvasGroup) panelCanvasGroup.alpha = 1;
    }

    public void HideInfo()
    {
        if (infoPanel) infoPanel.SetActive(false);
        isShowing = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
