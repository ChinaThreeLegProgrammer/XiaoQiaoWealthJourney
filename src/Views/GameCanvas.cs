using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using XiaoQiaoWealthJourney.Models;

namespace XiaoQiaoWealthJourney.Views
{
    public class GameCanvas : FrameworkElement
    {
        private GameManager gameManager;
        private DispatcherTimer gameTimer;
        private DateTime lastUpdateTime;
        
        // 键盘输入状态
        public bool IsLeftKeyPressed { get; set; }
        public bool IsRightKeyPressed { get; set; }
        public bool IsUpKeyPressed { get; set; }
        public bool IsDownKeyPressed { get; set; }

        public GameCanvas()
        {
            Loaded += GameCanvas_Loaded;
        }

        private void GameCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            gameManager = new GameManager(ActualWidth, ActualHeight);
            
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(16); // 约60FPS
            gameTimer.Tick += GameTimer_Tick;
            
            lastUpdateTime = DateTime.Now;
            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // 计算时间增量
            DateTime currentTime = DateTime.Now;
            double deltaTime = (currentTime - lastUpdateTime).TotalSeconds;
            lastUpdateTime = currentTime;
            
            // 处理键盘输入
            if (gameManager != null && gameManager.Player != null)
            {
                // 根据键盘输入更新玩家位置
                double speed = 200; // 玩家移动速度
                if (IsLeftKeyPressed) gameManager.Player.X -= speed * deltaTime;
                if (IsRightKeyPressed) gameManager.Player.X += speed * deltaTime;
                if (IsUpKeyPressed) gameManager.Player.Y -= speed * deltaTime;
                if (IsDownKeyPressed) gameManager.Player.Y += speed * deltaTime;
            }
            
            // 更新游戏状态
            if (gameManager != null)
            {
                gameManager.Update(deltaTime);
            }
            
            // 重绘画布
            InvalidateVisual();
        }

        public void StartGame()
        {
            if (gameManager != null)
            {
                gameManager.StartGame();
            }
        }

        public void StartNextLevel()
        {
            if (gameManager != null)
            {
                gameManager.NextLevel();
            }
        }

        public void BankLevelComplete()
        {
            if (gameManager != null)
            {
                gameManager.BankLevelComplete(true); // 默认双倍分数
            }
        }

        public GameState GetGameState()
        {
            return gameManager != null ? gameManager.CurrentState : GameState.MainMenu;
        }

        public int GetCurrentLevel()
        {
            return gameManager != null ? gameManager.CurrentLevel : 1;
        }

        public int GetPlayerScore()
        {
            return gameManager != null ? gameManager.Score : 0;
        }

        public int GetPlayerLives()
        {
            return gameManager != null ? gameManager.Lives : 3;
        }

        public int GetTargetScore()
        {
            return gameManager != null ? gameManager.TargetScore : 100;
        }

        public double GetRemainingTime()
        {
            return gameManager != null ? gameManager.RemainingTime : 60;
        }

        public bool GetNoHitAchievement()
        {
            return gameManager != null ? gameManager.GetNoHitStatus() : false;
        }

        // 添加一个方法来增加玩家分数（用于无伤通关奖励）
        public void AddPlayerScore(int score)
        {
            if (gameManager != null)
            {
                gameManager.AddScore(score);
            }
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            
            // 清空背景
            drawingContext.DrawRectangle(Brushes.LightBlue, null, new Rect(0, 0, ActualWidth, ActualHeight));
            
            // 渲染游戏对象
            if (gameManager != null)
            {
                // 渲染玩家
                if (gameManager.Player != null)
                {
                    gameManager.Player.Render(drawingContext);
                }
                
                // 渲染钱币
                foreach (var coin in gameManager.Coins)
                {
                    coin.Render(drawingContext);
                }
                
                // 渲染障碍物
                foreach (var obstacle in gameManager.Obstacles)
                {
                    obstacle.Render(drawingContext);
                }
            }
        }
    }
}