using BlueBeard.DialogSystem;
using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalChestState : MonoBehaviour, IActivatable
{
    [SerializeField] private Transform testPos;
    [SerializeField] private AudioSource noise;
    [SerializeField] private GameObject finalDoor;
    [SerializeField] private FinalDiary diary;
    [SerializeField] private Transform WifeVersesParent;
    [SerializeField] private new Collider collider;

    public event Action<object> Triggered;

    private bool completed = false;
    private bool startTalkEnded = false;
    private bool hintGiven = false;

    private void OnEnable()
    {
        StartCoroutine(StartTalk());   
    }

    public void Interact()
    {
        if (completed || startTalkEnded == false) return;

        if (hintGiven == false)
        {
            TextVisuilizer.Instance.Send("Ты уже закончила с загадкой? Если так, поговори со мной ещё раз - я проверю твои ответы.", testPos);
            hintGiven = true;
        }
        else
        {
            foreach (WifeVerse verse in WifeVersesParent.GetComponentsInChildren<WifeVerse>())
            {
                if (verse.CheckAnswer() == false)
                {
                    completed = true;
                    OnAnswersIncorrect();
                    Triggered?.Invoke(this);
                    return;
                }
            }

            completed = true;
            OnAnswersCorrect();
            Triggered?.Invoke(this);
        }
    }

    private void OnAnswersCorrect()
    {
        Debug.Log($"{PlayerContext.Instance.ScaleController.Compassion.Value} - {PlayerContext.Instance.ScaleController.Determination.Value}");

        if (PlayerContext.Instance.ScaleController.Compassion.Value >= PlayerContext.Instance.ScaleController.Determination.Value)
        {
            StartCoroutine(CompassionTalk());
        }
        else
        {
            StartCoroutine(DeterminationTalk());
        }
    }

    private void OnAnswersIncorrect()
    {
        StartCoroutine(LoseTalk());
    }

    private IEnumerator SendToEnding(int ending)
    {
        float t = 0;
        noise.Play();
        noise.volume = 0;

        while (t < 20)
        {
            noise.volume = Mathf.Lerp(0, 1, t / 10);

            t += Time.deltaTime;
            yield return null;
        }

        SceneManager.LoadScene(ending);
    }

    private IEnumerator StartTalk()
    {
        TextVisuilizer.Instance.Send("Спасибо тебе за диковинки, голубка! У меня к тебе есть последняя просьба.", testPos);
        yield return new WaitForSeconds(5.65f);
        TextVisuilizer.Instance.Send("Я заметил, что у тебя пытливый ум! Разгадаешь мою загадку? Взгляни в дневник!", testPos);
        yield return new WaitForSeconds(5.65f);
        startTalkEnded = true;
    }

    private IEnumerator LoseTalk()
    {
        TextVisuilizer.Instance.Send("Ох... жаль мне, милочка. Спасибо тебе за оказанную услугу и все такое...", testPos);
        yield return new WaitForSeconds(5);
        TextVisuilizer.Instance.Send("...Но боюсь, с задачей ты не справилась. Прощай, держись там! Беги, если услышишь шаги!", testPos);
        StartCoroutine(SendToEnding(3));
        yield return new WaitForSeconds(5);

        collider.enabled = false;
    }

    private IEnumerator DeterminationTalk()
    {
        TextVisuilizer.Instance.Send("Спасибо тебе, моя голубка! Ты большая молодец и заслужила награду.", testPos);
        yield return new WaitForSeconds(5);
        TextVisuilizer.Instance.Send("Иди, дитя мое. Дверь на выход более тебя не остановит. Береги себя.", testPos);
        finalDoor.SetActive(true);
        yield return new WaitForSeconds(5);

        enabled = false;
    }

    private IEnumerator CompassionTalk()
    {
        TextVisuilizer.Instance.Send("Знаешь, ты такая хорошая... и так искренне, девственно чисто любишь своего мужа.", testPos);
        yield return new WaitForSeconds(5);
        TextVisuilizer.Instance.Send("Ты меня растрогала! Давай ты останешься? Ты согласна? Замечательно! Будем с тобой друзьями!", testPos);
        StartCoroutine(SendToEnding(4));
    }
}