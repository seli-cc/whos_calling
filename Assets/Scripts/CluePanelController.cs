
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CluePanelController : MonoBehaviour
{
    [Header("Drawer")]
    public RectTransform drawer;
    public Button itemsButton;
    public Button closeButton;

    [Header("Clue List")]
    public Transform clueListContainer;
    public Button clueButtonPrefab;

    [Header("Clue Details")]
    public TMP_Text clueDetailText;

    [Header("Animation")]
    public float animationDuration = 0.3f;

    private List<CallScenario.ClueData> clues =
        new List<CallScenario.ClueData>();

    private bool isOpen = false;
    private Coroutine animationCoroutine;

    private float drawerWidth;

   
    private void Awake()
    {
        drawerWidth = drawer.rect.width;
        SetDrawerPosition(false);
    }

    private void Start()
    {
        itemsButton.onClick.AddListener(ToggleDrawer);
        closeButton.onClick.AddListener(CloseDrawer);
    }


    public void SetClues(
        List<CallScenario.ClueData> newClues)
    {
        clues = newClues;

        foreach (Transform child in clueListContainer)
        {
            Destroy(child.gameObject);
        }

        clueDetailText.text = "Select an item to inspect it.";

        foreach (var clue in clues)
        {
            Button newButton = Instantiate(
                clueButtonPrefab,
                clueListContainer
            );

            TMP_Text label =
                newButton.GetComponentInChildren<TMP_Text>();

            label.text = clue.clueName;

            newButton.onClick.AddListener(
                () => ShowClueDetails(clue)
            );
        }
    }

    private void ShowClueDetails(
        CallScenario.ClueData clue)
    {
        clueDetailText.text =
            clue.clueName + "\n\n" +
            clue.shortDescription + "\n\n" +
            clue.detailedDescription;
    }

    public void ToggleDrawer()
    {
        if (isOpen)
            CloseDrawer();
        else
            OpenDrawer();
    }

    public void OpenDrawer()
    {
        isOpen = true;
        AnimateDrawer(true);
    }

    public void CloseDrawer()
    {
        isOpen = false;
        AnimateDrawer(false);
    }

    private void SetDrawerPosition(bool open)
    {
        Vector2 position = drawer.anchoredPosition;

        position.x = open ? 0f : drawerWidth;

        drawer.anchoredPosition = position;
    }

    private void AnimateDrawer(bool open)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(
            SlideDrawer(open)
        );
    }

    private IEnumerator SlideDrawer(bool open)
    {
        float targetX = open ? 0f : drawerWidth;

        Vector2 startPosition = drawer.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration
            );

            // Smooth movement
            t = t * t * (3f - 2f * t);

            float newX = Mathf.Lerp(
                startPosition.x,
                targetX,
                t
            );

            drawer.anchoredPosition =
                new Vector2(newX, startPosition.y);

            yield return null;
        }

        drawer.anchoredPosition =
            new Vector2(targetX, startPosition.y);

        animationCoroutine = null;
    }
}
