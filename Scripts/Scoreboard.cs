using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
    [SerializeField] TMP_Text scoreBoardtext; 
    int score = 0;
    public void IncreaseScore(int amount)
    {
        score += amount;
        scoreBoardtext.text = score.ToString();
    }
}
