using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private Material distortion;
    [SerializeField] private Material vignette;

    [SerializeField] private Image fade;
    [SerializeField] private GameObject main;
    [SerializeField] private GameObject authors;
    [SerializeField] private GameObject readme;
    [SerializeField] private float fadeSpeed;
    [SerializeField] private float gameTransitionDelay;
    [SerializeField] private AudioSource music;

    private bool isLoading = false;

    private void Awake()
    {
        int intensityID = Shader.PropertyToID("_Intensity");

        distortion.SetFloat(intensityID, 0);
        vignette.SetFloat(intensityID, 0);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (isLoading)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SceneManager.LoadScene(3);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            SceneManager.LoadScene(4);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            SceneManager.LoadScene(5);
    }

    public void LoadGame()
    {
        StartCoroutine(Fade());
    }

    public void OpenMain()
    {
        main.SetActive(true);
        readme.SetActive(false);
        authors.SetActive(false);
    }

    public void OpenCredits()
    {
        main.SetActive(false);
        readme.SetActive(false);
        authors.SetActive(true);
    }

    public void OpenReadme()
    {
        main.SetActive(false);
        readme.SetActive(true);
        authors.SetActive(false);
    }

    public void Exit()
    {
        Application.Quit();
    }

    private IEnumerator Fade()
    {
        isLoading = true;
        float t = 0;
        fade.gameObject.SetActive(true);

        while (t < gameTransitionDelay)
        {
            fade.color = Color.Lerp(fade.color, new(fade.color.r, fade.color.g, fade.color.b, 1), fadeSpeed);
            music.volume = Mathf.Lerp(music.volume, 0, fadeSpeed);

            t += Time.deltaTime;
            yield return null;
        }

        SceneManager.LoadScene(1);
    }
}
