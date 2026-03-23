using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuController : MonoBehaviour
{
    public TMP_InputField inputName;

    public void StartGame()
    {
        // ===== LAB 1 =====
        // GameData.playerName = inputName.text;

        // ===== LAB 2 =====
        GameManager.instance.playerName = inputName.text;

        SceneManager.LoadScene("Game");
    }
}