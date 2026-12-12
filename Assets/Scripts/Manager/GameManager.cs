using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] Player_Controller playerController;
    [SerializeField] TMPro.TMP_Text TimeText;
    [SerializeField] GameObject GameOverText;
    [SerializeField] float StartTime = 60f;

    float TimeLeft; 
    bool gameOver = false;

    public bool GameOver => gameOver;


    void Start()
       {
        TimeLeft = StartTime;
       }

    void Update()
        {
        DecreaseTime();
        }
    public void AddTime(float timeToAdd)
    {
        TimeLeft += timeToAdd;
    }

     void DecreaseTime()
        {
            if (gameOver) return;

            TimeLeft -= Time.deltaTime;
            TimeText.text = TimeLeft.ToString("F1");

            if (TimeLeft <= 0)
            {
                PlayerGameOver();
            }

            
        }
    void PlayerGameOver()
        {
            gameOver = true;
            playerController.enabled = false;
            Time.timeScale = .1f;
            GameOverText.SetActive(true);
        }

    }

