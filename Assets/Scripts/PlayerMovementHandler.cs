using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;


public class PlayerMovementHandler : MonoBehaviour
{
    public RoadManager roadManager;
    public Rigidbody playerRigidbody;
    public float speed;
    public float movementSpeed;
    public GameObject gameOverPanel;
    bool IsGameOver = false;

    [Header("Stats")]
    public TMP_Text scoreText;
    public TMP_Text HighScoreText;
    public TMP_Text SpeedText;


    private void Start()
    {
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
        HighScoreText.text = "High Score: " + currentHighScore.ToString("##");
    }
    // Update is called once per frame
    void Update()
    { 
        
        
        HAndleScore();
        UpdateSpeedUI();
    }

    private void FixedUpdate()
    {
        if (!IsGameOver)
        {
            HandleMovement();
        }
    }

    void UpdateSpeedUI()
    {
        SpeedText.text = "Speed: " + playerRigidbody.linearVelocity.magnitude.ToString("##") + "Km/s";
    }

    void HAndleScore()
    {
        scoreText.text = "Score: " + (transform.position.z + 147).ToString("##");
    }


    public void HandleMovement()
    {

        playerRigidbody.AddForce(Vector3.forward * speed);


        //LeftMovement
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            MoveLeft();
            Debug.Log("Left Arrow Pressed");
        }

        //RightMovement
        if (Input.GetKey(KeyCode.RightArrow))
        {
            MoveRight();
            Debug.Log("Right Arrow Pressed");
        }

        if(transform.position.x <-5 || transform.position.x > 5)
        {
            OnGameOver();
        }
    }

    public void MoveLeft()
    {
        playerRigidbody.AddForce(Vector3.left * movementSpeed);
    }

    public void MoveRight()
    {
        playerRigidbody.AddForce(Vector3.right * movementSpeed);
    }

    private void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.CompareTag("Obstacle"))
        {
            OnGameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "RoadEnd")
        {
            roadManager.SpawnARoad();
        }
    }

    void OnGameOver()
    {
        gameOverPanel.SetActive(true);
        IsGameOver = true;
        CalculateAndSaveHighScore();
        Debug.Log("Game Over");
    }

    void CalculateAndSaveHighScore()
    {
        int currentScore = (int)(transform.position.z + 147);
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if(currentScore > currentHighScore)
        {
            PlayerPrefs.SetInt("HighScore", currentScore);
            currentHighScore = currentScore;
        }
    }
    public void PlayAgain()
    {
        SceneManager.LoadScene(0);
    }
}
