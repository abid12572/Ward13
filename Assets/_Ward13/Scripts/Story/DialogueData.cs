using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ward13.Story
{
    /// <summary>One line of a conversation. Speaker "{player}" is the selected character; "Thought" and "Hint" lines
    /// are shown in italics without a name.</summary>
    [Serializable]
    public class DialogueLine
    {
        public string speaker;
        [TextArea(2, 4)] public string text;

        public DialogueLine() { }
        public DialogueLine(string speaker, string text) { this.speaker = speaker; this.text = text; }
    }

    /// <summary>
    /// One conversation (a list of caption lines). Each conversation is an asset in Assets/_Ward13/Data/Dialogue,
    /// so the text can be edited in the Inspector without touching code. {player} in a line becomes "Player 1/2/3".
    /// </summary>
    [CreateAssetMenu(menuName = "Ward 13/Dialogue", fileName = "Dialogue")]
    public class DialogueData : ScriptableObject
    {
        public List<DialogueLine> lines = new List<DialogueLine>();
    }
}
