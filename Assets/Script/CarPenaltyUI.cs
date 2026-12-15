using UnityEngine;
using TMPro;
using System.Collections;

public class CarPenaltyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI warningText;
    [SerializeField] private float showTime = 2f;

    private Coroutine routine;

    private void Start()
    {
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    public void ShowPenalty(string msg)
    {
        if (warningText == null) return;

        warningText.text = msg;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(Show());
    }

    private IEnumerator Show()
    {
        warningText.gameObject.SetActive(true);
        yield return new WaitForSeconds(showTime);
        warningText.gameObject.SetActive(false);
    }
}
