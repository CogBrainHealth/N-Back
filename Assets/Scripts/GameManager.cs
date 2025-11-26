using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Scripts References")]
    public EmblemGenerator emblemGenerator;
    public UI ui;
    public ScoreManager scoreManager;

    [Header("UI")] 
    public GameObject start;
    public GameObject game;
    public GameObject end;
    public GameObject button1;
    public GameObject button2;
    public GameObject buttonX;
    
    [Header("Problem Flags")]
    public int currentProblem = 1;
    public int totalProblems = 8;
    
    [Header("Pause")]
    public GameObject pausePanel;
    public bool isPaused;
    private bool _wasAnswerPhase;

    void Awake()
    {
        start.SetActive(true);
        game.SetActive(false);
        end.SetActive(false);
        pausePanel.SetActive(false);
        isPaused = false;
    }
    
    public void GameStart()
    {
        ui.ProblemNumUpdate();
        StartCoroutine(emblemGenerator.ShowNextDiagram());
    }
    
    public void OnUserAnswerr(int selected)
    {
        if (isPaused) return; // 일시정지 중이면 무시
        
        Diagram curr = emblemGenerator.history[emblemGenerator.history.Count - 1];
        Diagram oneBack = emblemGenerator.history[emblemGenerator.history.Count - 2];
        Diagram twoBack = emblemGenerator.history[emblemGenerator.history.Count - 3];

        bool match2Back = curr == twoBack;
        bool match1Back = curr == oneBack;

        // 다중 정답 가능
        bool isCorrect =
            (selected == 2 && match2Back) ||
            (selected == 1 && match1Back) ||
            (selected == 0 && !match2Back && !match1Back);

        // 기록 저장
        int correctAnswer;
        if (match2Back && match1Back) correctAnswer = selected;
        else if (match2Back) correctAnswer = 2;
        else if (match1Back) correctAnswer = 1;
        else correctAnswer = 0;

        scoreManager.RecordAnswer(selected, correctAnswer);
    
        Debug.Log(isCorrect ? "정답" : "오답");
        StartCoroutine(ui.CorrectPopUp(isCorrect));

        currentProblem++;
        if (currentProblem <= totalProblems)
        {
            HideButtons();
            StartCoroutine(emblemGenerator.ShowNextDiagram());
        }
        else EndGame();
    }
    
    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;
        
        // 입력 단계 였는지 확인
        _wasAnswerPhase = button1.activeSelf;
        if (_wasAnswerPhase) HideButtons();

        // 프레임 정지
        Time.timeScale = 0f;

        if (pausePanel) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!isPaused) return;

        if (pausePanel) pausePanel.SetActive(false);

        // 프레임 재가동
        Time.timeScale = 1f;

        isPaused = false;

        if (_wasAnswerPhase) ShowButtons();
        _wasAnswerPhase = false;
    }
    
    public void ShowButtons()
    {
        button1.SetActive(true);
        button2.SetActive(true);
        buttonX.SetActive(true);
    }

    public void HideButtons()
    {
        button1.SetActive(false);
        button2.SetActive(false);
        buttonX.SetActive(false);
    }

    public void EndGame()
    {
        emblemGenerator.diagramPoint.enabled = false;
        HideButtons();
        game.SetActive(false);
        end.SetActive(true);
        ui.ScoreText();
        Debug.Log("게임 종료");
    }
    
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

}
