using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using XiaoQiaoWealthJourney.Models;
using XiaoQiaoWealthJourney.Views;

namespace XiaoQiaoWealthJourney
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer uiUpdateTimer;
        private Views.GameCanvas gameCanvas;
        
        // UI控件引用
        private TextBlock levelText;
        private TextBlock scoreText;
        private TextBlock targetScoreText;
        private TextBlock livesText;
        private TextBlock timeText;
        private Grid mainMenuPanel;
        private Grid rulesPanel;
        private Grid gameOverPanel;
        private Grid levelCompletePanel;
        private Grid bankLevelPanel;
        private TextBlock finalScoreText;
        private TextBlock levelScoreText;
        private TextBlock achievementsText;
        private TextBlock currentScoreText;
        /// <summary>
        /// 正在显示规则
        /// </summary>
        bool isRuleState;

        public MainWindow()
        {
            InitializeComponent();
            
            // 初始化后获取控件引用
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 获取GameCanvas引用
            gameCanvas = FindName("GameCanvas") as Views.GameCanvas;
            
            // 获取其他控件引用
            levelText = FindName("LevelText") as TextBlock;
            scoreText = FindName("ScoreText") as TextBlock;
            targetScoreText = FindName("TargetScoreText") as TextBlock;
            livesText = FindName("LivesText") as TextBlock;
            timeText = FindName("TimeText") as TextBlock;
            mainMenuPanel = FindName("MainMenuPanel") as Grid;
            rulesPanel = FindName("RulesPanel") as Grid;
            gameOverPanel = FindName("GameOverPanel") as Grid;
            levelCompletePanel = FindName("LevelCompletePanel") as Grid;
            bankLevelPanel = FindName("BankLevelPanel") as Grid;
            finalScoreText = FindName("FinalScoreText") as TextBlock;
            levelScoreText = FindName("LevelScoreText") as TextBlock;
            achievementsText = FindName("AchievementsText") as TextBlock;
            currentScoreText = FindName("CurrentScoreText") as TextBlock;
            
            // 设置UI更新定时器
            uiUpdateTimer = new DispatcherTimer();
            uiUpdateTimer.Interval = TimeSpan.FromMilliseconds(100);
            uiUpdateTimer.Tick += UiUpdateTimer_Tick;
            uiUpdateTimer.Start();
        }

        private void UiUpdateTimer_Tick(object sender, EventArgs e)
        {
            UpdateUI();
            CheckGameState();
        }

        private void UpdateUI()
        {
            // 更新游戏信息
            if (levelText != null && gameCanvas != null)
                levelText.Text = gameCanvas.GetCurrentLevel().ToString();
            
            if (scoreText != null && gameCanvas != null)
                scoreText.Text = gameCanvas.GetPlayerScore().ToString();
            
            if (targetScoreText != null && gameCanvas != null)
                targetScoreText.Text = gameCanvas.GetTargetScore().ToString();
            
            if (livesText != null && gameCanvas != null)
                livesText.Text = gameCanvas.GetPlayerLives().ToString();
            
            if (timeText != null && gameCanvas != null)
                timeText.Text = Math.Ceiling(gameCanvas.GetRemainingTime()).ToString();
        }

        private void CheckGameState()
        {
            if (gameCanvas == null|| isRuleState) return;
            GameState state = gameCanvas.GetGameState();
            
            switch (state)
            {
                case GameState.MainMenu:
                    if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Visible;
                    if (rulesPanel != null) rulesPanel.Visibility = Visibility.Collapsed;
                    if (gameOverPanel != null) gameOverPanel.Visibility = Visibility.Collapsed;
                    if (levelCompletePanel != null) levelCompletePanel.Visibility = Visibility.Collapsed;
                    if (bankLevelPanel != null) bankLevelPanel.Visibility = Visibility.Collapsed;
                    break;
                    
                case GameState.Playing:
                    if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Collapsed;
                    if (rulesPanel != null) rulesPanel.Visibility = Visibility.Collapsed;
                    if (gameOverPanel != null) gameOverPanel.Visibility = Visibility.Collapsed;
                    if (levelCompletePanel != null) levelCompletePanel.Visibility = Visibility.Collapsed;
                    if (bankLevelPanel != null) bankLevelPanel.Visibility = Visibility.Collapsed;
                    break;
                    
                case GameState.GameOver:
                    if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Collapsed;
                    if (rulesPanel != null) rulesPanel.Visibility = Visibility.Collapsed;
                    if (gameOverPanel != null) gameOverPanel.Visibility = Visibility.Visible;
                    if (levelCompletePanel != null) levelCompletePanel.Visibility = Visibility.Collapsed;
                    if (bankLevelPanel != null) bankLevelPanel.Visibility = Visibility.Collapsed;
                    
                    if (finalScoreText != null)
                        finalScoreText.Text = $"最终得分: {gameCanvas.GetPlayerScore()}";
                    break;
                    
                case GameState.LevelComplete:
                    if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Collapsed;
                    if (rulesPanel != null) rulesPanel.Visibility = Visibility.Collapsed;
                    if (gameOverPanel != null) gameOverPanel.Visibility = Visibility.Collapsed;
                    if (levelCompletePanel != null) levelCompletePanel.Visibility = Visibility.Visible;
                    if (bankLevelPanel != null) bankLevelPanel.Visibility = Visibility.Collapsed;
                    
                    if (levelScoreText != null)
                        levelScoreText.Text = $"得分: {gameCanvas.GetPlayerScore()}";
                    
                    // 显示成就
                    string achievements = "";
                    if (gameCanvas.GetNoHitAchievement())
                    {
                        achievements += "无伤通关: +100子\n";
                        // 在下一关开始时加分
                    }
                    if (gameCanvas.GetPlayerScore() >= gameCanvas.GetTargetScore() * 1.5)
                    {
                        achievements += "超额完成: 获得金元宝\n";
                    }
                    if (achievementsText != null)
                        achievementsText.Text = achievements;
                    break;
                    
                case GameState.BankLevel:
                    if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Collapsed;
                    if (rulesPanel != null) rulesPanel.Visibility = Visibility.Collapsed;
                    if (gameOverPanel != null) gameOverPanel.Visibility = Visibility.Collapsed;
                    if (levelCompletePanel != null) levelCompletePanel.Visibility = Visibility.Collapsed;
                    if (bankLevelPanel != null) bankLevelPanel.Visibility = Visibility.Visible;
                    
                    if (currentScoreText != null)
                        currentScoreText.Text = $"当前分数: {gameCanvas.GetPlayerScore()}";
                    break;
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameCanvas == null) return;
            
            switch (e.Key)
            {
                case Key.Left:
                    gameCanvas.IsLeftKeyPressed = true;
                    break;
                case Key.Right:
                    gameCanvas.IsRightKeyPressed = true;
                    break;
                case Key.Up:
                    gameCanvas.IsUpKeyPressed = true;
                    break;
                case Key.Down:
                    gameCanvas.IsDownKeyPressed = true;
                    break;
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (gameCanvas == null) return;
            
            switch (e.Key)
            {
                case Key.Left:
                    gameCanvas.IsLeftKeyPressed = false;
                    break;
                case Key.Right:
                    gameCanvas.IsRightKeyPressed = false;
                    break;
                case Key.Up:
                    gameCanvas.IsUpKeyPressed = false;
                    break;
                case Key.Down:
                    gameCanvas.IsDownKeyPressed = false;
                    break;
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameCanvas != null)
                gameCanvas.StartGame();
        }

        private void RulesButton_Click(object sender, RoutedEventArgs e)
        {
            if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Collapsed;
            if (rulesPanel != null) rulesPanel.Visibility = Visibility.Visible;
            isRuleState = true;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (rulesPanel != null) rulesPanel.Visibility = Visibility.Collapsed;
            if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Visible;
            isRuleState = false;
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameCanvas != null)
                gameCanvas.StartGame();
        }

        private void MainMenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameCanvas != null)
                gameCanvas.GetGameState();
            
            if (mainMenuPanel != null) mainMenuPanel.Visibility = Visibility.Visible;
            if (gameOverPanel != null) gameOverPanel.Visibility = Visibility.Collapsed;
        }

        private void NextLevelButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameCanvas == null) return;
            
            // 如果无伤通关，奖励100个子
            if (gameCanvas.GetNoHitAchievement())
            {
                gameCanvas.AddPlayerScore(100);
            }
            
            gameCanvas.StartNextLevel();
        }

        private void BankDepositButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameCanvas != null)
                gameCanvas.BankLevelComplete();
        }
    }
}