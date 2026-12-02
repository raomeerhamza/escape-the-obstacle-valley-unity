using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Won, Lost }

/// <summary>Holds score, game state, HUD and the win / lose screens.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("Coins needed before the finish line counts as a win.")]
    public int requiredCoins = 15;

    public GameState State { get; private set; }
    public int Score { get; private set; }

    float timer;
    string endMessage = "";
    string hintMessage = "";
    float hintUntil;

    GUIStyle hudStyle, titleStyle, textStyle, hintStyle, buttonStyle;

    void Awake()
    {
        Instance = this;
        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (State == GameState.Playing) timer += Time.deltaTime;
        if (GameInput.RestartPressed()) Restart();
    }

    // ---------- game events ----------

    public void AddCoin()
    {
        if (State != GameState.Playing) return;
        Score++;
    }

    public void ReachFinish()
    {
        if (State != GameState.Playing) return;
        int needed = Mathf.Min(requiredCoins, LevelGenerator.TotalCoins);
        if (Score >= needed)
        {
            State = GameState.Won;
            endMessage = "You collected " + Score + " coins in " + timer.ToString("F1") + " seconds.";
        }
        else
        {
            hintMessage = "Need " + (needed - Score) + " more coin(s)! Go back and collect them.";
            hintUntil = Time.time + 3f;
        }
    }

    public void Lose(string reason)
    {
        if (State != GameState.Playing) return;
        State = GameState.Lost;
        endMessage = reason;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ---------- UI ----------

    void BuildStyles()
    {
        if (hudStyle != null) return;
        int s = Mathf.Max(14, Screen.height / 28);

        hudStyle = new GUIStyle(GUI.skin.label) { fontSize = s, fontStyle = FontStyle.Bold };
        hudStyle.normal.textColor = Color.white;

        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = s * 3, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        textStyle = new GUIStyle(GUI.skin.label) { fontSize = s * 3 / 2, alignment = TextAnchor.MiddleCenter };
        textStyle.normal.textColor = Color.white;

        hintStyle = new GUIStyle(GUI.skin.label) { fontSize = s, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        hintStyle.normal.textColor = new Color(1f, 0.9f, 0.3f);

        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = s * 3 / 2 };
    }

    void OnGUI()
    {
        BuildStyles();
        int needed = Mathf.Min(requiredCoins, LevelGenerator.TotalCoins);

        // HUD
        GUI.Label(new Rect(20, 15, 700, 50), "Score: " + Score + "   (need " + needed + " to win)", hudStyle);
        GUI.Label(new Rect(20, 15 + hudStyle.fontSize + 10, 700, 50), "Time: " + timer.ToString("F1") + "s", hudStyle);
        GUI.Label(new Rect(20, Screen.height - hudStyle.fontSize - 25, 1000, 50),
            "WASD / Arrows = move   Space = jump   R = restart", hudStyle);

        // Hint when reaching finish without enough coins
        if (Time.time < hintUntil)
            GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 60), hintMessage, hintStyle);

        // End screens
        if (State == GameState.Playing) return;

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        bool won = State == GameState.Won;
        titleStyle.normal.textColor = won ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.35f, 0.3f);

        float cx = Screen.width / 2f, cy = Screen.height / 2f;
        GUI.Label(new Rect(cx - 500, cy - 160, 1000, 120), won ? "YOU WIN!" : "GAME OVER", titleStyle);
        GUI.Label(new Rect(cx - 500, cy - 40, 1000, 60), endMessage, textStyle);
        GUI.Label(new Rect(cx - 500, cy + 20, 1000, 60), "Final Score: " + Score, textStyle);
        if (GUI.Button(new Rect(cx - 130, cy + 100, 260, 70), "Play Again (R)", buttonStyle)) Restart();
    }
}
