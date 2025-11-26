using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public enum Choice { Rock, Paper, Scissors }

    [Header("UI References")]
    public Image playerImage;
    public Image computerImage;

    public TMP_Text playerScoreText;
    public TMP_Text computerScoreText;
    public TMP_Text resultText;

    [Header("Sprites")]
    public Sprite unknownSprite;
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;

    int playerScore = 0;
    int computerScore = 0;

    // --------------------------
    // Called by UI Buttons
    // --------------------------
    public void PlayerSelect(int choiceIndex)
    {
        Choice playerChoice = (Choice)choiceIndex;
        Choice computerChoice = (Choice)Random.Range(0, 3);

        // Update images
        playerImage.sprite = GetSprite(playerChoice);
        computerImage.sprite = GetSprite(computerChoice);

        // Get result
        string result = GetResult(playerChoice, computerChoice);
        resultText.text = result;

        // Update score
        if (result == "You Win!") playerScore++;
        if (result == "Computer Wins!") computerScore++;

        // Update score text
        playerScoreText.text = playerScore.ToString();
        computerScoreText.text = computerScore.ToString();
    }

    // Helper: pick correct sprite
    Sprite GetSprite(Choice c)
    {
        switch (c)
        {
            case Choice.Rock: return rockSprite;
            case Choice.Paper: return paperSprite;
            case Choice.Scissors: return scissorsSprite;
        }
        return unknownSprite;
    }

    // Game Logic
    string GetResult(Choice player, Choice computer)
    {
        if (player == computer) return "Draw!";

        if ((player == Choice.Rock && computer == Choice.Scissors) ||
            (player == Choice.Paper && computer == Choice.Rock) ||
            (player == Choice.Scissors && computer == Choice.Paper))
        {
            return "You Win!";
        }

        return "Computer Wins!";
    }

    // Reset Button (optional)
    public void ResetGame()
    {
        playerScore = 0;
        computerScore = 0;

        playerScoreText.text = "0";
        computerScoreText.text = "0";
        resultText.text = "Select the button below";

        playerImage.sprite = unknownSprite;
        computerImage.sprite = unknownSprite;
    }
}
