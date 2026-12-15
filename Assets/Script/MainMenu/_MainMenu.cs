using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;   // ถ้าใช้ Button/Image/Text


public class _MainMenu : MonoBehaviour
{
    public GameObject manualMenu;
    public GameObject[] pages;
    private Button nextButton;
    private Button backButton;

    private int currentPage = 0;

    private void Start()
    {
        UpdatePage();

        nextButton.onClick.AddListener(nextPage);
        backButton.onClick.AddListener(previousPage);
    }

    private void UpdatePage()
    {
        for (int i = 0; i < pages.Length ; i++)
        {
            pages[i].SetActive(i == currentPage);
        }

        backButton.interactable = currentPage > 0;
        nextButton.interactable |= currentPage < pages.Length - 1;
    }


    public void gameStart()
    {
        SceneManager.LoadScene(1);
    }
    public void Quit()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Exits play mode
        #endif
    }
    public void OpenManual()
    {
        currentPage = 0;
        manualMenu.SetActive(true);
    }

    public void CloseManual()
    {
        manualMenu.SetActive(false);
    }

    public void nextPage()
    {
        if(currentPage < pages.Length - 1)
        {
            currentPage++;
            UpdatePage();
        }
    }

    public void previousPage()
    {
        if(currentPage > 0)
        {
            currentPage--;
            UpdatePage();
        }
    }



}
