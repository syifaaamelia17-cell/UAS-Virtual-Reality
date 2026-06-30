using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Location Info")]
    [SerializeField] private Text locationNameText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private GameObject infoPanel;

    [Header("Navigation")]
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;

    [Header("Counters")]
    [SerializeField] private Text locationCounter;

    private void Start()
    {
        if (prevButton != null)
            prevButton.onClick.AddListener(() => SceneController.Instance.GoToPrevious());

        if (nextButton != null)
            nextButton.onClick.AddListener(() => SceneController.Instance.GoToNext());
    }

    public void OnLocationChanged(LocationData location, int index)
    {
        if (locationNameText != null)
            locationNameText.text = location.locationName;

        if (descriptionText != null)
            descriptionText.text = location.description;

        if (locationCounter != null)
            locationCounter.text = $"{index + 1} / {SceneController.Instance.AllLocations.Length}";

        if (prevButton != null)
            prevButton.interactable = SceneController.Instance.CanGoPrevious();

        if (nextButton != null)
            nextButton.interactable = SceneController.Instance.CanGoNext();

        if (infoPanel != null)
            infoPanel.SetActive(true);
    }
}
