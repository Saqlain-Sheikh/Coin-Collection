
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace CoinGame
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Level Settings")]
        public int totalLevels = 3;
        public int coinsToWinPerLevel = 20;
        public int startingLives = 3;

        [Header("Level Root Objects (index 0 = Level1)")]
        public GameObject[] levelRoots;
        public Transform[] playerSpawnPoints;

        [Header("Player")]
        public Transform player;
        public CharacterController playerController;

        [Header("UI - Main Menu")]
        public GameObject mainMenuPanel;
        public Text totalCoinsMenuText;
        public Text bestLevelText;

        [Header("UI - HUD")]
        public GameObject hudPanel;
        public Text coinsPerLevelText;
        public Text levelNumberText;
        public Text livesText;

        [Header("UI - Level Complete")]
        public GameObject levelCompletePanel;
        public Text levelCompleteInfoText;

        [Header("UI - Life Lost / Restart")]
        public GameObject lifeLostPanel;
        public Text lifeLostInfoText;

        private int currentLevelIndex = 0;
        private int coinsThisLevel = 0;
        private int livesRemaining;
        private int totalCoinsAllLevels;
        private int bestLevelReached;

        private const string TOTAL_COINS_KEY = "CoinGame_TotalCoins";
        private const string BEST_LEVEL_KEY = "CoinGame_BestLevel";

        void Awake()
        {
            Instance = this;
            totalCoinsAllLevels = PlayerPrefs.GetInt(TOTAL_COINS_KEY, 0);
            bestLevelReached = PlayerPrefs.GetInt(BEST_LEVEL_KEY, 0);
        }

        void Start()
        {
            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            mainMenuPanel.SetActive(true);
            hudPanel.SetActive(false);
            levelCompletePanel.SetActive(false);
            lifeLostPanel.SetActive(false);
            totalCoinsMenuText.text = "Total Coins: " + totalCoinsAllLevels;
            if (bestLevelText != null)
                bestLevelText.text = "Best Level Reached: " + bestLevelReached;

            foreach (var root in levelRoots)
                if (root != null) root.SetActive(false);

            if (playerController != null) playerController.enabled = false;
        }

        public void OnPlayButtonClicked()
        {
            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(true);
            currentLevelIndex = 0;
            StartLevel(currentLevelIndex, true);
        }

        public void OnNextLevelButtonClicked()
        {
            currentLevelIndex++;
            if (currentLevelIndex >= totalLevels)
            {
                currentLevelIndex = 0;
                levelCompletePanel.SetActive(false);
                ShowMainMenu();
                return;
            }
            levelCompletePanel.SetActive(false);
            hudPanel.SetActive(true);
            StartLevel(currentLevelIndex, true);
        }

        void StartLevel(int levelIndex, bool resetLives)
        {
            for (int i = 0; i < levelRoots.Length; i++)
                levelRoots[i].SetActive(i == levelIndex);

            coinsThisLevel = 0;
            if (resetLives) livesRemaining = startingLives;

            ResetCoinsForLevel(levelIndex);

            if (playerController != null) playerController.enabled = false;
            player.position = playerSpawnPoints[levelIndex].position;
            player.rotation = playerSpawnPoints[levelIndex].rotation;
            if (playerController != null) playerController.enabled = true;

            UpdateHUD();
        }

        void ResetCoinsForLevel(int levelIndex)
        {
            var coins = levelRoots[levelIndex].GetComponentsInChildren<CoinItem>(true);
            foreach (var c in coins) c.gameObject.SetActive(true);
        }

        void UpdateHUD()
        {
            coinsPerLevelText.text = "Coins: " + coinsThisLevel + " / " + coinsToWinPerLevel;
            levelNumberText.text = "Level: " + (currentLevelIndex + 1);
            livesText.text = "Lives: " + livesRemaining;
        }

        public void CollectCoin()
        {
            coinsThisLevel = Mathf.Clamp(coinsThisLevel + 1, 0, coinsToWinPerLevel);
            UpdateHUD();
            if (coinsThisLevel >= coinsToWinPerLevel) LevelComplete();
        }

        void LevelComplete()
        {
            totalCoinsAllLevels += coinsThisLevel;
            PlayerPrefs.SetInt(TOTAL_COINS_KEY, totalCoinsAllLevels);

            int reachedLevel = currentLevelIndex + 1;
            if (reachedLevel > bestLevelReached)
            {
                bestLevelReached = reachedLevel;
                PlayerPrefs.SetInt(BEST_LEVEL_KEY, bestLevelReached);
            }
            PlayerPrefs.Save();

            hudPanel.SetActive(false);
            levelCompletePanel.SetActive(true);
            levelCompleteInfoText.text = "Level " + (currentLevelIndex + 1) + " Complete!\nTotal Coins: " + totalCoinsAllLevels;

            if (playerController != null) playerController.enabled = false;
        }

        public void PlayerHitObstacle()
        {
            livesRemaining = Mathf.Clamp(livesRemaining - 1, 0, startingLives);
            UpdateHUD();
            if (livesRemaining <= 0) StartCoroutine(RestartLevelAfterDelay());
            else StartCoroutine(RespawnAfterHit());
        }

        IEnumerator RespawnAfterHit()
        {
            if (playerController != null) playerController.enabled = false;
            yield return new WaitForSeconds(0.1f);
            player.position = playerSpawnPoints[currentLevelIndex].position;
            player.rotation = playerSpawnPoints[currentLevelIndex].rotation;
            if (playerController != null) playerController.enabled = true;
        }

        IEnumerator RestartLevelAfterDelay()
        {
            hudPanel.SetActive(false);
            lifeLostPanel.SetActive(true);
            lifeLostInfoText.text = "Out of Lives!\nReturning to Main Menu...";
            if (playerController != null) playerController.enabled = false;

            yield return new WaitForSeconds(2f);

            lifeLostPanel.SetActive(false);
            currentLevelIndex = 0;
            ShowMainMenu();
        }
    }
}
