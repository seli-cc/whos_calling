
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCall",
    menuName = "Game/Call Scenario"
)]
public class CallScenario : ScriptableObject
{
    [Header("Caller Information")]
    public string callerName;
    public string phoneNumber;

    [TextArea(3, 5)]
    public string openingMessage;

    [Header("Call Settings")]
    public int startingNodeIndex = 0;

    public int declineScoreChange = 0;

    [TextArea(2, 4)]
    public string declineFeedback;

    [Header("Dialogue")]
    public List<DialogueNode> dialogueNodes =
        new List<DialogueNode>();

    [Header("Clues")]
    public List<ClueData> clues =
        new List<ClueData>();

    [Serializable]
    public class DialogueNode
    {
        [TextArea(3, 6)]
        public string message;

        public List<DialogueChoice> choices =
            new List<DialogueChoice>();
    }

    [Serializable]
    public class DialogueChoice
    {
        public string optionText;

        public int nextNodeIndex = -1;

        public int scoreChange = 0;

        public bool endsCall = false;

        [TextArea(2, 4)]
        public string feedback;
    }

    [Serializable]
    public class ClueData
    {
        public string clueName;

        [TextArea(2, 5)]
        public string shortDescription;

        [TextArea(3, 8)]
        public string detailedDescription;
    }
}
