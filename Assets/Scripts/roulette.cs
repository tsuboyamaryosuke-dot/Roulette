using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class roulette : MonoBehaviour
{
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI spinsText;

    public TextMeshProUGUI historyText;

    private const int MAX_SPINS = 5;
    private int spinsLeft;
    private int currentScore;

    private List<int> resultHistory = new List<int>();
    private bool isGameOver = false;

    float rouletteSpeed = 0;
    bool isRouletteStop = true;
    bool isDecelerating = false;
    public Transform rouletteTransform;

    private const int numberOfSectors = 10;
    private const float sectorAngle = 360f / numberOfSectors;

    void Start()
    {
        if (rouletteTransform == null)
        {
            rouletteTransform = transform;
        }

        Application.targetFrameRate = 60;

        spinsLeft = MAX_SPINS;
        currentScore = 0;
        isGameOver = false;
        resultHistory.Clear();

        UpdateGameUI();
        resultText.text = "Click to Start Game!";
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (isGameOver)
            {
                SceneManager.LoadScene("TitleScene");
                return;
            }

            if (isRouletteStop == true && spinsLeft > 0)
            {
                rouletteSpeed = 10;
                isRouletteStop = false;
                resultText.text = "Rotating...";
            }
            else if (isRouletteStop == false && !isDecelerating)
            {
                isDecelerating = true;
            }
        }

        rouletteTransform.Rotate(0, 0, rouletteSpeed);

        if (isDecelerating == true)
        {
            rouletteSpeed *= 0.95f;

            if (rouletteSpeed <= 0.01f)
            {
                rouletteSpeed = 0f;
            }

            if (rouletteSpeed == 0f)
            {
                isRouletteStop = true;
                isDecelerating = false;

                OnRoulletteStopped();
            }
        }
    }

    public int DetermineResultNumber()
    {
        float currentRotationZ = rouletteTransform.localEulerAngles.z;
        float clockwiseAngle = (360f - currentRotationZ) % 360f;
        int sectorIndex = Mathf.FloorToInt(clockwiseAngle / sectorAngle);
        int resultNumber = sectorIndex + 1;
        return resultNumber;
    }

    public void OnRoulletteStopped()
    {
        int finalResult = DetermineResultNumber();

        resultHistory.Add(finalResult);

        currentScore += finalResult;
        spinsLeft--;

        resultText.text = $"Last Result: {finalResult}";

        UpdateGameUI();
        UpdateHistoryUI();

        if (spinsLeft == 0)
        {
            resultText.text = $"Game Over! \nTotal Score: {currentScore}\nClick to return to Title";
            isGameOver = true;
        }
    }

    void UpdateGameUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Total Score: {currentScore}";
        }
        if (spinsText != null)
        {
            spinsText.text = $"Spins Left: {spinsLeft}/{MAX_SPINS}";
        }
    }

    void UpdateHistoryUI()
    {
        if (historyText == null) return;

        string historyString = "SPIN HISTORY\n";

        for (int i = 0; i < resultHistory.Count; i++)
        {
            historyString += $"Spin {i + 1}: {resultHistory[i]}\n";
        }

        historyText.text = historyString;
    }
}