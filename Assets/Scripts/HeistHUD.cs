using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class HeistHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text treasureCounter;
    [SerializeField] private GameObject winPanel;

    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultSubtitle;
    [SerializeField] private TMP_Text resultButtonText;

    [Header("Score UI")]
    [SerializeField] private GameObject scoreSection;
    [SerializeField] private TMP_Text treasureScoreText;
    [SerializeField] private TMP_Text attemptBonusText;
    [SerializeField] private TMP_Text timeBonusText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;

    [Header("Defeat Layout")]
    [SerializeField] private RectTransform resultCard;
    [SerializeField] private RectTransform resultButton;
    [SerializeField] private RectTransform resultDivider;


    // true while the win/lose panel is on screen.
    public bool IsResultShown => winPanel != null && winPanel.activeSelf;

    private void Awake()
    {
        HideInteraction();
        SetTreasureCount(0);

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void ShowInteraction(string message)
    {
        if (interactionText == null)
            return;

        interactionText.text = message;
        interactionText.gameObject.SetActive(true);

        if (interactionPanel != null)
            interactionPanel.SetActive(true);
    }

    public void HideInteraction()
    {
        if (interactionPanel != null)
        {
            interactionPanel.SetActive(false);
        }
        else if (interactionText != null)
        {
            interactionText.gameObject.SetActive(false);
        }
    }

    public void SetTreasureCount(int count)
    {
        treasureCounter.text = "TREASURES " + count + " / 3";
    }

    public void ShowVictory()
    {
        HideInteraction();

        if (resultTitle != null)
            resultTitle.text = "HEIST COMPLETE!";

        if (resultSubtitle != null)
            resultSubtitle.text = "You escaped with all the treasures.";

        if (resultButtonText != null)
            resultButtonText.text = "NEW HEIST";

        ScoreManager score =
            FindAnyObjectByType<ScoreManager>();

        // Show the score section only if we have a score
        if (scoreSection != null)
            scoreSection.SetActive(score != null);

        if (score != null)
        {
            if (treasureScoreText != null)
                treasureScoreText.text = score.TreasurePoints.ToString("N0");

            if (attemptBonusText != null)
                attemptBonusText.text = "+" + score.AttemptBonus.ToString("N0");

            if (timeBonusText != null)
                timeBonusText.text = "+" + score.TimeBonus.ToString("N0");

            if (finalScoreText != null)
                finalScoreText.text = score.FinalScore.ToString("N0");

            if (bestScoreText != null)
                bestScoreText.text = "BEST SCORE · " + score.BestScore.ToString("N0");
        }

        if (winPanel != null)
            winPanel.SetActive(true);
    }

    // fail state. Reuses the result panel with a different message.
    public void ShowCaught()
    {
        HideInteraction();

        HeistSessionManager session = HeistSessionManager.Instance;

        bool finalAttempt = session != null && session.IsLastAttempt;

        if (resultTitle != null)
        {
            resultTitle.text = finalAttempt
                ? "HEIST FAILED!"
                : "CAUGHT!";
        }

        if (resultSubtitle != null)
        {
            resultSubtitle.text = finalAttempt
                ? "No attempts left. The museum wins."
                : "All treasures have been confiscated. Try again!";
        }

        if (resultButtonText != null)
        {
            resultButtonText.text = finalAttempt
                ? "NEW HEIST"
                : "TRY AGAIN";
        }

        if (winPanel != null)
        {
            ApplyDefeatLayout();
            winPanel.SetActive(true);
        }

        if (scoreSection != null)
        {
            scoreSection.SetActive(false);
        }
    }


    public void RestartGame()
    {
        HeistSessionManager session =
            HeistSessionManager.Instance;

        if (session != null)
        {
            session.ContinueAfterResult();
        }
        else
        {
            // Fallback for test scenes without the manager.
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }

    private void ApplyDefeatLayout()
    {
        // Make the result card smaller
        if (resultCard != null)
        {
            resultCard.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 700f);

            resultCard.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 420f);
        }

        // Defeat title
        if (resultTitle != null)
        {
            RectTransform rect = resultTitle.rectTransform;
            rect.anchoredPosition = new Vector2(0, 110);
            rect.sizeDelta = new Vector2(620, 75);

            resultTitle.enableAutoSizing = false;
            resultTitle.fontSize = 52;
            resultTitle.color = new Color32(232, 134, 126, 255);
        }

        // Defeat subtitle
        if (resultSubtitle != null)
        {
            RectTransform rect = resultSubtitle.rectTransform;
            rect.anchoredPosition = new Vector2(0, 40);
            rect.sizeDelta = new Vector2(620, 70);

            resultSubtitle.enableAutoSizing = false;
            resultSubtitle.fontSize = 24;
        }

        // Divider
        if (resultDivider != null)
        {
            resultDivider.anchoredPosition = new Vector2(0, -25);
            resultDivider.sizeDelta = new Vector2(540, 2);
        }

        // Try Again / New Heist button
        if (resultButton != null)
        {
            resultButton.anchoredPosition = new Vector2(0, -130);
            resultButton.sizeDelta = new Vector2(310, 65);
        }
    }
}

