using UnityEngine;
using UnityEngine.UI;

public class NavigationPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private Button toggleButton;
    [SerializeField] private Sprite openIcon;
    [SerializeField] private Sprite closeIcon;

    private bool isOpen;

    private void Start()
    {
        panelRoot.SetActive(false);

        if (toggleButton != null)
            toggleButton.onClick.AddListener(TogglePanel);

        PopulateList();
    }

    private void PopulateList()
    {
        if (buttonPrefab == null || buttonContainer == null) return;

        foreach (Transform child in buttonContainer)
            Destroy(child.gameObject);

        var locations = SceneController.Instance.AllLocations;
        for (int i = 0; i < locations.Length; i++)
        {
            int index = i;
            GameObject btn = Instantiate(buttonPrefab, buttonContainer);
            var text = btn.GetComponentInChildren<Text>();
            if (text != null)
                text.text = locations[i].locationName;

            var icon = btn.transform.Find("Icon")?.GetComponent<Image>();
            if (icon != null && locations[i].thumbnail != null)
                icon.sprite = locations[i].thumbnail;

            btn.GetComponent<Button>()?.onClick.AddListener(() =>
            {
                SceneController.Instance.SwitchToLocation(index);
                var adv = SceneController.Instance.GetComponent<AutoAdvance>();
                if (adv != null) adv.ResetTimer();
                TogglePanel();
            });
        }
    }

    public void TogglePanel()
    {
        isOpen = !isOpen;
        panelRoot.SetActive(isOpen);

        if (toggleButton != null && toggleButton.image != null)
        {
            toggleButton.image.sprite = isOpen ? closeIcon : openIcon;
        }
    }
}
