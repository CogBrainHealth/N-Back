using System.Collections;
using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    [Header("Scripts References")]
    public GameManager gameManager;
    public ScoreManager scoreManager;
    
    [Header("Text References")]
    public TextMeshProUGUI problemNum;
    public TextMeshProUGUI correctPopUp;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI ment_0;

    public void ProblemNumUpdate()
    {
        problemNum.text = $"{gameManager.currentProblem} / 8";
    }

    public IEnumerator CorrectPopUp(bool isCorrect)
    {
        correctPopUp.text = isCorrect ? "O" : "X";
        yield return new WaitForSeconds(1f);
        correctPopUp.text = "";
    }

    public void ScoreText()
    {
        float acc = scoreManager.Accuracy();
        float rt = scoreManager.AverageReactTime();
        float dPrime = scoreManager.CalculateDPrime();
        float finalScore = scoreManager.TotalScore();

        scoreText.text = (int)finalScore + "점";
    }

    public void MentChange()
    {
        if (gameManager.currentProblem > 2) ment_0.text = "5개의 도형이 나타납니다.";
        if (gameManager.currentProblem > 5) ment_0.text = "7개의 도형이 나타납니다.";
    }
}
