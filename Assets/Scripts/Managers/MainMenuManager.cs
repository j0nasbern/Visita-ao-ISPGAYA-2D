using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TMP_Text textCarregarJogo;           // Load game button text
    public GameObject objBtnCarregarJogo;       // Load game button GameObject

    void Start()
    {
        Button btnCarregarJogo = objBtnCarregarJogo.GetComponent<Button>();

        Color cBtnEnabled = new Color(0.1960784f, 0.1960784f, 0.1960784f, 1.0f);
        Color cBtnDisabled = new Color(0.1960784f, 0.1960784f, 0.1960784f, 0.2f);

        // Changes the load button's text color and enables it if save file exists
        if (SaveManager.SaveExists())
        {
            textCarregarJogo.color = cBtnEnabled;
            btnCarregarJogo.interactable = true;
            Debug.Log("Button CarregarJogo enabled");
        } else
        {
            textCarregarJogo.color = cBtnDisabled;
            btnCarregarJogo.interactable = false;
            Debug.Log("Button CarregarJogo disabled");
        }
    }

    // OnClick method for new game button
    public void OnNewGame()
    {
        GameManager.Instance.StartNewGame();
        SceneManager.LoadScene("GameScene");
    }

    // OnClick method for load game button
    public void OnLoadGame()
    {
        // Double check if save file exists before choosing to load game or start new game
        if (SaveManager.SaveExists())
        {
            GameManager.Instance.LoadGame();
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("No save found! Starting new game instead.");
            OnNewGame();
        }
    }
}
