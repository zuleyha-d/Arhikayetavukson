using UnityEngine;
using System.Collections;

public class Scene05Controller : MonoBehaviour
{
    public GameObject sceneRoot;
    public Animator chickenAnimator;
    public AudioSource audioSource;

    public QuizManager quizManager;

    private Coroutine waitRoutine;
    private bool quizOpened = false;

    void Start()
    {
        if (sceneRoot != null)
            sceneRoot.SetActive(false);
    }

    public void OnTargetFound()
    {
        Debug.Log("Scene05: Target Found");

        if (sceneRoot != null)
            sceneRoot.SetActive(true);

        if (chickenAnimator != null)
            chickenAnimator.Play(0);

        if (audioSource != null)
        {
            audioSource.loop = false;
            audioSource.Stop();
            audioSource.Play();
            Debug.Log("Scene05: Audio Started -> " + audioSource.clip.name);
        }

        quizOpened = false;

        if (waitRoutine != null)
            StopCoroutine(waitRoutine);

        waitRoutine = StartCoroutine(WaitForAudioFinish_RealTime());
    }

    IEnumerator WaitForAudioFinish_RealTime()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogWarning("Scene05: AudioSource/Clip BOS!");
            yield break;
        }

        // Time.timeScale=0 olsa bile çalýþýr
        float t = audioSource.clip.length;
        Debug.Log("Scene05: Waiting " + t + " seconds (realtime)");

        yield return new WaitForSecondsRealtime(t);

        if (quizOpened) yield break;
        quizOpened = true;

        Debug.Log("Scene05: Audio Finished -> Opening Quiz");

        if (quizManager != null)
            quizManager.StartQuiz();
        else
            Debug.LogWarning("Scene05: QuizManager BAGLI DEGIL!");
    }

    public void OnTargetLost()
    {
        Debug.Log("Scene05: Target Lost");

        if (audioSource != null)
            audioSource.Stop();

        if (sceneRoot != null)
            sceneRoot.SetActive(false);

        if (waitRoutine != null)
        {
            StopCoroutine(waitRoutine);
            waitRoutine = null;
        }
    }
}
