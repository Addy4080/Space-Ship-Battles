using TMPro;
using UnityEngine;

public class Dialoguelines : MonoBehaviour
{
    [SerializeField] string[] timelineTextLine;
    [SerializeField] TMP_Text dialogueText;

    int currentLine = 0;
    public void NextDialogueLine()
    {
        currentLine++;
        dialogueText.text = timelineTextLine[currentLine]; 
    }
}
