using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private Image fade;
    [SerializeField] private GameObject main;
    [SerializeField] private GameObject settings;
    [SerializeField] private GameObject authors;
    [SerializeField] private float fadeSpeed;
    [SerializeField] private float gameTransitionDelay;

    public void LoadGame()
    {
        StartCoroutine(Fade());
    }

    public void OpenMain()
    {
        main.SetActive(true);
        settings.SetActive(false);
        authors.SetActive(false);
    }

    public void OpenSettings()
    {
        main.SetActive(false);
        settings.SetActive(true);
        authors.SetActive(false);
    }

    public void OpenCredits()
    {
        main.SetActive(false);
        settings.SetActive(false);
        authors.SetActive(true);
    }

    public void Exit()
    {
        Application.Quit();
    }

    private IEnumerator Fade()
    {
        float t = 0;
        fade.gameObject.SetActive(true);

        while (t < gameTransitionDelay)
        {
            fade.color = Color.Lerp(fade.color, new(fade.color.r, fade.color.g, fade.color.b, 1), fadeSpeed);

            t += Time.deltaTime;
            yield return null;
        }

        SceneManager.LoadScene(1);
    }
}
