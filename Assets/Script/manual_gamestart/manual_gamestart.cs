using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class manual_gamestart : MonoBehaviour
{
    public GameObject[] pages;
    private Button nextButton;
    private Button backButton;
    private int currentPage;

    private void Start()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            if (button.name == "next") nextButton = button;
            else if (button.name == "back") backButton = button;
        }

        AddRulesAndItemsPage();

        if (nextButton != null && !HasPersistentListener(nextButton, "nextPage")) nextButton.onClick.AddListener(nextPage);
        if (backButton != null && !HasPersistentListener(backButton, "previousPage")) backButton.onClick.AddListener(previousPage);
        UpdatePage();
    }

    private void AddRulesAndItemsPage()
    {
        if (pages == null || pages.Length == 0 || pages[0] == null) return;

        Transform pageParent = pages[0].transform.parent;
        GameObject page = new GameObject("RulesAndItemsPage", typeof(RectTransform), typeof(Image));
        RectTransform pageRect = page.GetComponent<RectTransform>();
        pageRect.SetParent(pageParent, false);
        pageRect.anchorMin = Vector2.zero;
        pageRect.anchorMax = Vector2.one;
        pageRect.offsetMin = Vector2.zero;
        pageRect.offsetMax = Vector2.zero;
        Image background = page.GetComponent<Image>();
        background.color = new Color(0.025f, 0.055f, 0.11f, 0.97f);
        background.raycastTarget = false;
        pageRect.SetSiblingIndex(Mathf.Min(1, pageParent.childCount - 1));

        CreateText(pageRect, "Heading", "DRIVING RULES & ITEM GUIDE", 42f, new Vector2(0.08f, 0.83f), new Vector2(0.92f, 0.96f), new Color(1f, 0.78f, 0.25f), TextAlignmentOptions.Center);
        string guide =
            "ROAD RULES\n" +
            "Stop at red lights. Yellow is not an automatic penalty; stop when safe.\n" +
            "Follow posted speed limits and watch for pedestrians.\n" +
            "Use Q for left signal and E for right signal. Drive with WASD / arrow keys; SPACE brakes.\n\n" +
            "COLLECTIBLE ITEMS\n" +
            "TURBO ORB  -  1.5x engine power for 8 seconds\n" +
            "CLOCK ITEM  -  adds 20 seconds\n\n" +
            "Reach the finish before time runs out and keep at least 700 points.\n" +
            "Drive through the glowing turbo orb or the clock item to collect it.";
        CreateText(pageRect, "GuideText", guide, 27f, new Vector2(0.09f, 0.23f), new Vector2(0.91f, 0.82f), Color.white, TextAlignmentOptions.Center);

        GameObject startObject = new GameObject("StartDrivingButton", typeof(RectTransform), typeof(Image), typeof(Button));
        RectTransform startRect = startObject.GetComponent<RectTransform>();
        startRect.SetParent(pageRect, false);
        startRect.anchorMin = new Vector2(0.5f, 0.1f);
        startRect.anchorMax = new Vector2(0.5f, 0.1f);
        startRect.sizeDelta = new Vector2(320f, 76f);
        startRect.anchoredPosition = Vector2.zero;
        Image startImage = startObject.GetComponent<Image>();
        startImage.color = new Color(0.12f, 0.68f, 0.33f, 1f);
        Button startButton = startObject.GetComponent<Button>();
        startButton.targetGraphic = startImage;
        startButton.onClick.AddListener(StartGame);
        CreateText(startRect, "StartLabel", "START DRIVING", 28f, Vector2.zero, Vector2.one, Color.white, TextAlignmentOptions.Center);

        GameObject[] oldPages = pages;
        pages = new GameObject[oldPages.Length + 1];
        pages[0] = page;
        Array.Copy(oldPages, 0, pages, 1, oldPages.Length);
    }

    private TextMeshProUGUI CreateText(Transform parent, string objectName, string value, float size, Vector2 anchorMin, Vector2 anchorMax, Color color, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = new Vector2(12f, 8f);
        rect.offsetMax = new Vector2(-12f, -8f);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
        return text;
    }

    private bool HasPersistentListener(Button button, string methodName)
    {
        for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            if (button.onClick.GetPersistentMethodName(i) == methodName) return true;
        return false;
    }
    private void UpdatePage()
    {
        if (pages == null) return;
        for (int i = 0; i < pages.Length; i++)
            if (pages[i] != null) pages[i].SetActive(i == currentPage);

        if (backButton != null) backButton.interactable = currentPage > 0;
        if (nextButton != null) nextButton.interactable = currentPage < pages.Length - 1;
    }

    public void closeButton()
    {
        StartGame();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    public void nextPage()
    {
        if (pages != null && currentPage < pages.Length - 1)
        {
            currentPage++;
            UpdatePage();
        }
    }

    public void previousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdatePage();
        }
    }
}







