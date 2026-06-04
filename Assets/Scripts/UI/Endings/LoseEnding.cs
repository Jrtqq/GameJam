using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseEnding : MonoBehaviour
{
    [SerializeField] private GameObject loseText;

    private void Start()
    {
        StartCoroutine(Animate());
    }

    private void Update()
    {
        if (loseText.activeSelf && Input.anyKey)
            SceneManager.LoadScene(1);
    }

    private IEnumerator Animate()
    {
        yield return new WaitForSeconds(3);

        loseText.SetActive(true);
    }
}
