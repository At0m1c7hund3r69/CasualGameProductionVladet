using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class TurnCounter : MonoBehaviour
{
    public static TurnCounter Instance;

    [Header("UI References")]
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private TMP_Text playerText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text winText;

    [Header("Player Turn Images")]
    [SerializeField] private Image playerTurnImage;
    [SerializeField] private Sprite playerOneSprite;
    [SerializeField] private Sprite playerTwoSprite;

    [Header("End-of-Match Flow")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float returnToMenuDelay = 3f;

    private int currentTurn = 1;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    private void Start()
    {
        StartCoroutine(InitializeTurnCounter());
    }

    private IEnumerator InitializeTurnCounter()
    {
        yield return new WaitForSeconds(.01f);
        currentTurn = 1;
        
        if (winPanel != null) winPanel.SetActive(false);

        if (RivalsModeManager.instance != null)
        {
            RivalsModeManager.instance.onTurnChanged.AddListener(OnRivalsTurnChanged);
            RivalsModeManager.instance.onPlayerWon.AddListener(OnRivalsPlayerWon);
            OnRivalsTurnChanged(RivalsModeManager.instance.activePlayer);
        }
        else
        {
            UpdateTurnUI();
        }
    }

    private void OnDestroy()
    {
        if (RivalsModeManager.instance != null)
        {
            RivalsModeManager.instance.onTurnChanged.RemoveListener(OnRivalsTurnChanged);
            RivalsModeManager.instance.onPlayerWon.RemoveListener(OnRivalsPlayerWon);
        }
    }

    private void OnRivalsTurnChanged(RivalsModeManager.RivalsPlayer activePlayer)
    {
        if (turnText != null)
        {
            turnText.text = "" + currentTurn;
        }


        if (activePlayer == RivalsModeManager.RivalsPlayer.Player1)
        {
            if (playerText != null)
                playerText.text = "Player 1";

            if (playerTurnImage != null)
                playerTurnImage.sprite = playerOneSprite;
        }
        else
        {
            if (playerText != null)
                playerText.text = "Player 2";

            if (playerTurnImage != null)
                playerTurnImage.sprite = playerTwoSprite;
        }

        currentTurn++;
    }

    private void OnRivalsPlayerWon(RivalsModeManager.RivalsPlayer winner)
    {
        string winMessage = (winner == RivalsModeManager.RivalsPlayer.Player1)
            ? "Player 1 Wins!"
            : "Player 2 Wins!";

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (winText != null)
        {
            winText.text = winMessage;
        }
        else if (playerText != null)
        {
            playerText.text = winMessage;
        }

        StartCoroutine(ReturnToMainMenuRoutine());
    }

    private IEnumerator ReturnToMainMenuRoutine()
    {
        yield return new WaitForSeconds(returnToMenuDelay);
        SceneManager.LoadScene("LevelSelect");
    }

    public void NextTurn(int amount)
    {
        currentTurn += amount;
        UpdateTurnUI();
    }

    private void UpdateTurnUI()
    {
        if (turnText != null)
        {
            turnText.text = "" + currentTurn;
        }

        if (currentTurn % 2 == 1)
        {
            if (turnText != null)
                playerText.text = "Player 1";

            if (playerTurnImage != null)
                playerTurnImage.sprite = playerOneSprite;
        }
        else
        {
            if (turnText != null)
                playerText.text = "Player 2";

            if (playerTurnImage != null)
                playerTurnImage.sprite = playerTwoSprite;
        }
    }
}