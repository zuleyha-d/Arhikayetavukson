using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string question;
        public string[] answers;   // 3 cevap
        public int correctIndex;   // 0-1-2
    }

    [Header("Canvases")]
    public GameObject storyCanvas;       // Pause/Resume burada
    public GameObject quizPanel;         // QuizPanel (QuizCanvas içinde)

    [Header("Buttons")]
    public GameObject quizStartButton;   // Quiz Başlat butonu (kaybolacak)

    [Header("UI")]
    public TMP_Text questionText;
    public Button[] answerButtons;       // 3 buton
    public TMP_Text resultText;
    public TMP_Text scoreText;

    [Header("Questions")]
    public Question[] questions;

    public int pointsPerCorrect = 10;

    private int currentIndex = 0;
    private int score = 0;
    private bool isQuizActive = false;

    void Start()
    {
        if (quizPanel != null) quizPanel.SetActive(false);
        if (resultText != null) resultText.text = "";
        UpdateScoreUI();
    }

    public void StartQuiz()
    {
        Time.timeScale = 1f;

        if (questions == null || questions.Length == 0)
        {
            Debug.LogWarning("Sorular boş! Inspector'dan Questions doldur.");
            return;
        }

        if (quizPanel == null || questionText == null || resultText == null || scoreText == null)
        {
            Debug.LogError("Quiz UI bağlantıları eksik! QuizPanel/Text alanlarını kontrol et.");
            return;
        }

        if (answerButtons == null || answerButtons.Length < 3)
        {
            Debug.LogError("AnswerButtons eksik! 3 tane buton bağla.");
            return;
        }

        // Quiz başlat butonu kaybolsun
        if (quizStartButton != null) quizStartButton.SetActive(false);

        isQuizActive = true;
        score = 0;
        currentIndex = 0;

        // Hikaye UI kapansın
        if (storyCanvas != null) storyCanvas.SetActive(false);

        // Quiz aç
        quizPanel.SetActive(true);

        resultText.text = "";
        UpdateScoreUI();
        ShowQuestion();
    }

    void ShowQuestion()
    {
        if (!isQuizActive) return;

        if (currentIndex >= questions.Length)
        {
            FinishQuiz();
            return;
        }

        var q = questions[currentIndex];

        if (q.answers == null || q.answers.Length < 3)
        {
            Debug.LogError("Answers eksik! Her soru için 3 cevap gir (Size=3).");
            return;
        }

        questionText.text = q.question;

        for (int i = 0; i < 3; i++)
        {
            int btnIndex = i;

            var btnText = answerButtons[i].GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = q.answers[i];

            answerButtons[i].interactable = true;
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => Answer(btnIndex));
        }
    }

    void Answer(int selectedIndex)
    {
        if (!isQuizActive) return;

        for (int i = 0; i < 3; i++)
            answerButtons[i].interactable = false;

        var q = questions[currentIndex];

        if (selectedIndex == q.correctIndex)
        {
            score += pointsPerCorrect;
            resultText.text = "✅ Doğru!";
        }
        else
        {
            resultText.text = "❌ Yanlış!";
        }

        UpdateScoreUI();
        currentIndex++;

        StartCoroutine(NextQuestionDelay());
    }

    IEnumerator NextQuestionDelay()
    {
        yield return new WaitForSecondsRealtime(0.6f);
        ShowQuestion();
    }

    void FinishQuiz()
    {
        isQuizActive = false;

        resultText.text = "🎉 Quiz bitti! Skor: " + score;

        PlayerPrefs.SetInt("LastScore", score);
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best) PlayerPrefs.SetInt("BestScore", score);
        PlayerPrefs.Save();

        StartCoroutine(CloseQuizDelay());
    }

    IEnumerator CloseQuizDelay()
    {
        yield return new WaitForSecondsRealtime(1.0f);
        CloseQuiz();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Skor: " + score;
    }

    public void CloseQuiz()
    {
        Time.timeScale = 1f;

        if (quizPanel != null) quizPanel.SetActive(false);

        // Hikaye UI geri açılsın
        if (storyCanvas != null) storyCanvas.SetActive(true);

        // Quiz Başlat butonu geri gelsin (İSTEMİYORSAN bu satırı sil)
        if (quizStartButton != null) quizStartButton.SetActive(true);
    }
}
