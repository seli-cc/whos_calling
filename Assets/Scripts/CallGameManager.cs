
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CallGameManager : MonoBehaviour
{
    [Header("Call Sequence")]
    public CallScenario[] callSequence;

    [Header("Main Panels")]
    public GameObject incomingCallPanel;
    public GameObject conversationPanel;
    public GameObject feedbackPanel;

    [Header("Incoming Call UI")]
    public TMP_Text incomingCallerName;
    public TMP_Text phoneNumberText;
    public Button answerButton;
    public Button declineButton;

    [Header("Conversation UI")]
    public TMP_Text callerNameText;
    public TMP_Text dialogueText;
    public TMP_Text scoreText;
    public Button[] optionButtons;

    [Header("Feedback UI")]
    public TMP_Text feedbackText;
    public TMP_Text finalScoreText;
    public Button nextCallButton;
    public Button replayAllButton;

    [Header("Clue System")]
    public CluePanelController cluePanel;

    private int currentCallIndex = 0;
    private int currentNodeIndex = 0;
    private int score = 0;

    private string lastFeedback = "";

    private CallScenario CurrentCall =>
        callSequence[currentCallIndex];

    private void Start()
    {
        answerButton.onClick.AddListener(AnswerCall);
        declineButton.onClick.AddListener(DeclineCall);
        nextCallButton.onClick.AddListener(LoadNextCall);
        replayAllButton.onClick.AddListener(ReplayAllCalls);

        LoadCall();
    }

    private void LoadCall()
    {
        score = 0;
        lastFeedback = "";

        currentNodeIndex = CurrentCall.startingNodeIndex;

        incomingCallerName.text = CurrentCall.callerName;
        phoneNumberText.text = CurrentCall.phoneNumber;

        incomingCallPanel.SetActive(true);
        conversationPanel.SetActive(false);
        feedbackPanel.SetActive(false);

        UpdateScore();

        cluePanel.SetClues(CurrentCall.clues);
        cluePanel.CloseDrawer();
    }

    public void AnswerCall()
    {
        incomingCallPanel.SetActive(false);
        conversationPanel.SetActive(true);

        callerNameText.text = CurrentCall.callerName;

        dialogueText.text = CurrentCall.openingMessage;

        ShowDialogueNode();
    }

    public void DeclineCall()
    {
        score += CurrentCall.declineScoreChange;

        lastFeedback = CurrentCall.declineFeedback;

        EndCall();
    }

    private void ShowDialogueNode()
    {
        var node = CurrentCall.dialogueNodes[currentNodeIndex];

        dialogueText.text = node.message;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            Button button = optionButtons[i];

            button.onClick.RemoveAllListeners();

            if (i < node.choices.Count)
            {
                var choice = node.choices[i];

                button.gameObject.SetActive(true);

                TMP_Text buttonText =
                    button.GetComponentInChildren<TMP_Text>();

                buttonText.text = choice.optionText;

                button.onClick.AddListener(
                    () => SelectChoice(choice)
                );
            }
            else
            {
                button.gameObject.SetActive(false);
            }
        }

        UpdateScore();
    }

    private void SelectChoice(
        CallScenario.DialogueChoice choice)
    {
        score += choice.scoreChange;

        if (!string.IsNullOrWhiteSpace(choice.feedback))
        {
            lastFeedback = choice.feedback;
        }

        UpdateScore();

        if (choice.endsCall || choice.nextNodeIndex < 0)
        {
            EndCall();
            return;
        }

        currentNodeIndex = choice.nextNodeIndex;

        ShowDialogueNode();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    private void EndCall()
    {
        conversationPanel.SetActive(false);
        incomingCallPanel.SetActive(false);

        cluePanel.CloseDrawer();

        feedbackPanel.SetActive(true);

        feedbackText.text = lastFeedback;
        finalScoreText.text = "Score: " + score;

        bool hasNextCall =
            currentCallIndex < callSequence.Length - 1;

        nextCallButton.gameObject.SetActive(hasNextCall);

        replayAllButton.gameObject.SetActive(!hasNextCall);
    }
    
    public void ReplayAllCalls()
    {
        currentCallIndex = 0;

        LoadCall();
    }
    
    
    public void LoadNextCall()
    {
        if (currentCallIndex >= callSequence.Length - 1)
            return;

        currentCallIndex++;

        LoadCall();
    }
}
