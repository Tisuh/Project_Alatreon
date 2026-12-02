using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuFunctions : MonoBehaviour
{
    public void Exit()
    {
        Application.Quit();
    }

    public void LoadLevel(int sceneId)
    {
        SceneManager.LoadScene(sceneId);
    }

    public void SetTextColorBlack()
    {
        gameObject.GetComponent<Text>().color = Color.black;
    }

    public void SetTextColorWhite()
    {
        gameObject.GetComponent<Text>().color = Color.white;
    }
}