using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public GameObject levelCompleteUI;
    public float delay = 2f;
    public string nextSceneName;

    public void CompleteLevel()
    {
        StartCoroutine(LoadNextLevel());
    }

    IEnumerator LoadNextLevel()
    {
        // Show "Level Complete" UI
        if (levelCompleteUI != null)
            levelCompleteUI.SetActive(true);

        // Wait before changing scene
        yield return new WaitForSeconds(delay);

        // Load next scene
        SceneManager.LoadScene(nextSceneName);
    }
}
