using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class UIManager : MonoBehaviour
{

    [Header("Sound")]
    public AudioSource clickSound;

    public float delay = 0.2f;

    public void LoadNextScene()
    {
        StartCoroutine(PlaySoundAndLoad());
    }

    IEnumerator PlaySoundAndLoad()
    {
        if (clickSound != null)
            clickSound.Play();

        yield return new WaitForSeconds(delay);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }
}
