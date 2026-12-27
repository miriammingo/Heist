
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private const string BestScoreKey = "Heist_BestScore";

    [Header("Time Bonus Limits (seconds)")]
    [SerializeField] private float excellentTime = 120f;
    [SerializeField] private float goodTime = 180f;
    [SerializeField] private float normalTime = 240f;
    [SerializeField] private float slowTime = 300f;

    // Score breakdown
    public int TreasurePoints { get; private set; }
    public int AttemptBonus { get; private set; }
    public int TimeBonus { get; private set; }
    public int FinalScore { get; private set; }

    public int BestScore =>
        PlayerPrefs.GetInt(BestScoreKey, 0);

    public float ElapsedTime { get; private set; }

    private bool finished = false;

    private void Update()
    {
        if (finished)
            return;

        HeistSessionManager session = HeistSessionManager.Instance;

        // Only count time while the attempt is active
        if (session != null && session.Outcome != HeistSessionManager.HeistOutcome.Playing)
        {
            return;
        }

        // Time.deltaTime respects the pause menu
        ElapsedTime += Time.deltaTime;
    }

    public void FinishHeist(int treasureValue)
    {
        if (finished)
            return;

        finished = true;

        // 1. Treasure points
        TreasurePoints = Mathf.Max(0, treasureValue);

        // 2. Attempt bonus
        HeistSessionManager session = HeistSessionManager.Instance;

        int currentAttempt =
            session != null ? session.CurrentAttempt : 1;

        int maxAttempts =
            session != null ? session.MaxAttempts : 5;

        AttemptBonus = Mathf.Max(0, maxAttempts - currentAttempt) * 500;

        // 3. Time bonus
        TimeBonus = CalculateTimeBonus(ElapsedTime);

        // 4. Final score
        FinalScore = TreasurePoints + AttemptBonus + TimeBonus;

        // 5. Save the best score
        if (FinalScore > BestScore)
        {
            PlayerPrefs.SetInt(BestScoreKey, FinalScore);
            PlayerPrefs.Save();
        }

        Debug.Log(
            "[SCORE] Treasures: " + TreasurePoints +
            " | Attempt bonus: " + AttemptBonus +
            " | Time: " + ElapsedTime.ToString("F1") + "s" +
            " | Time bonus: " + TimeBonus +
            " | FINAL: " + FinalScore +
            " | BEST: " + BestScore
        );
    }

    private int CalculateTimeBonus(float seconds)
    {
        if (seconds <= excellentTime)
            return 2000;

        if (seconds <= goodTime)
            return 1500;

        if (seconds <= normalTime)
            return 1000;

        if (seconds <= slowTime)
            return 500;

        return 0;
    }
}
