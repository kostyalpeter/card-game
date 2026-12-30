using UnityEngine;

public class Asked : MonoBehaviour, ISaveable
{
    public GameObject bg;
    public SaveManager SaveManager;
    public GameObject heart1;
    public GameObject heart2;
    public static int lives = 0;
    public GameObject asked;

    private void OnApplicationQuit()
    {
        if (SaveManager.RunActive)
        {
            SaveManager.SaveGame();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Bg()
    {
        bg.SetActive(false);
        asked.SetActive(false);
    }

    public void Hearts()
    {
        GameUIStart.Set = 1;
        lives = 2;
        SaveManager.RunActive = true;
    }

    void Update()
    {
        if (lives == 2)
        {
            heart1.SetActive(true);
            heart2.SetActive(true);
        }
        else if (lives == 1)
        {
            heart2.SetActive(false);
        }
        else if (lives == 0)
        {
            heart1.SetActive(false);
        }
    }

    public void SaveData(Save data)
    {
        data.Lives = lives;
    }

    public void LoadData(Save data)
    {
        lives = data.Lives;
    }
}
    