using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Endings : MonoBehaviour
{
    [SerializeField] private GameObject text;

    private void Start()
    {
        StartCoroutine(Animate());
    }

    private void Update()
    {
        if (text.activeSelf && Input.anyKey)
            SceneManager.LoadScene(0);
    }

    private IEnumerator Animate()
    {
        yield return new WaitForSeconds(3);

        text.SetActive(true);
    }
}
