using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class EmblemGenerator : MonoBehaviour
{
    [Header("Scripts References")]
    public GameManager gameManager;
    public UI ui;
    
    [Header("UI")]
    public GameObject gameCanvas;
    
    [Header("Diagram Flags")]
    public Diagram[] diagrams;
    public Image diagramPoint;
    public List<Diagram> history = new List<Diagram>();
    private bool _isShowingDiagram; // 중복 실행 방지

    [Header("Text")] 
    public GameObject ment_0;
    public GameObject ment_1;
    public GameObject question;
    public TextMeshProUGUI emblemCount;
    
    public IEnumerator ShowNextDiagram()
    {
        if (_isShowingDiagram) yield break; // 중복 실행 방지
        _isShowingDiagram = true;
        
        diagramPoint.enabled = false;
        question.SetActive(false);
        ment_1.SetActive(false);
        yield return new WaitForSeconds(1f);
        gameCanvas.SetActive(true);
        ui.ProblemNumUpdate();
        
        if (gameManager.currentProblem == 1 || gameManager.currentProblem == 3 || gameManager.currentProblem == 6)
        {
            yield return new WaitForSeconds(0.5f);
            ui.MentChange();
            ment_0.gameObject.SetActive(true); // 몇개의 도형인지
            yield return new WaitForSeconds(2f);
            ment_0.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    
        ment_1.gameObject.SetActive(true);
        int count = GetDiagramCount(gameManager.currentProblem);

        history.Clear();
        for (int i = 0; i < count - 1; i++) {
            Diagram d = diagrams[Random.Range(0, diagrams.Length)];
            history.Add(d);

            diagramPoint.sprite = d.sprite;
            diagramPoint.enabled = true;
            yield return new WaitForSeconds(1.5f);
            diagramPoint.enabled = false;
            yield return new WaitForSeconds(0.5f);
        }

        // 문제 출제
        ment_1.SetActive(false);
        Diagram questDiagram;
        float roll = Random.value;

        if (roll < 0.25f) questDiagram = history[count - 3]; // two-back
        else if (roll < 0.50f) questDiagram = history[count - 2]; // one-back
        else
        {
            do {
                questDiagram = diagrams[Random.Range(0, diagrams.Length)];
            } while (questDiagram == history[count - 3] || questDiagram == history[count - 2]);
        }

        history.Add(questDiagram); // 마지막 도형

        diagramPoint.sprite = questDiagram.sprite;
        diagramPoint.enabled = true;
        question.SetActive(true);
        gameManager.ShowButtons();

        _isShowingDiagram = false;
    }
    
    private int GetDiagramCount(int problemNum)
    {
        if (problemNum <= 2) return 4;
        else if (problemNum <= 5) return 6;
        else return 8;
    }

}

[System.Serializable]
public class Diagram
{
    public Sprite sprite;
}