using System;
using System.Collections.Generic;
using System.Windows;

namespace XiaoQiaoWealthJourney.Models
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        LevelComplete,
        GameOver,
        BankLevel
    }

    public class GameManager
    {
        /// <summary>
        /// 游戏状态
        /// </summary>
        public GameState CurrentState { get; private set; }
        
        /// <summary>
        /// 玩家
        /// </summary>
        public Player Player { get; private set; }
        
        /// <summary>
        /// 游戏对象集合
        /// </summary>
        public List<Coin> Coins { get; private set; }
        public List<Obstacle> Obstacles { get; private set; }
        
        /// <summary>
        /// 游戏数据
        /// </summary>
        public int CurrentLevel { get; private set; }
        /// <summary>
        /// 分数
        /// </summary>
        public int Score { get; set; } 
        public int TargetScore { get; private set; }
        public int Lives { get; private set; }
        public double RemainingTime { get; private set; }
        
        /// <summary>
        /// 游戏区域大小
        /// </summary>
        public double GameWidth { get; private set; }
        public double GameHeight { get; private set; }
        
        /// <summary>
        /// 游戏难度参数
        /// </summary>
        private double coinSpawnRate;
        private double obstacleSpawnRate;
        private double coinSpawnTimer;
        private double obstacleSpawnTimer;
        
        /// <summary>
        /// 连续收集相同面额的计数
        /// </summary>
        private CoinType lastCollectedCoinType;
        private int consecutiveCollectionCount;
        
        /// <summary>
        /// 无伤通关标志
        /// </summary>
        public bool tookDamage;
        
        /// <summary>
        /// 陷阱效果
        /// </summary>
        private bool trapActive;
        private double trapTimer;
        
        /// <summary>
        /// 随机数生成器
        /// </summary>
        private Random random;
        
        /// 事件
        public event EventHandler<int> OnScoreChanged;
        public event EventHandler<int> OnLivesChanged;
        public event EventHandler<double> OnTimeChanged;
        public event EventHandler<GameState> OnGameStateChanged;
        
        public GameManager(double width, double height)
        {
            GameWidth = width;
            GameHeight = height;
            
            Coins = new List<Coin>();
            Obstacles = new List<Obstacle>();
            random = new Random();
            
            ResetGame();
        }
        /// <summary>
        /// 重置游戏
        /// </summary>
        public void ResetGame()
        {
            CurrentLevel = 1;
            Score = 0;
            Lives = 3;
            CalculateTargetScore();
            
            Player = new Player(GameWidth / 2, GameHeight - 100);
            
            Coins.Clear();
            Obstacles.Clear();
            
            coinSpawnRate = 2.0; // 每2秒生成一个钱币
            obstacleSpawnRate = 5.0; // 每5秒生成一个障碍物
            coinSpawnTimer = 0;
            obstacleSpawnTimer = 0;
            
            RemainingTime = 60; // 60秒关卡时间
            
            lastCollectedCoinType = CoinType.Coin5;
            consecutiveCollectionCount = 0;
            
            tookDamage = false;
            
            trapActive = false;
            trapTimer = 0;
            
            CurrentState = GameState.MainMenu;
            OnGameStateChanged?.Invoke(this, CurrentState);
        }
        /// <summary>
        /// 开始游戏
        /// </summary>
        public void StartGame()
        {
            CurrentState = GameState.Playing;
            OnGameStateChanged?.Invoke(this, CurrentState);
        }
        /// <summary>
        /// 暂停
        /// </summary>
        public void PauseGame()
        {
            if (CurrentState == GameState.Playing)
            {
                CurrentState = GameState.Paused;
                OnGameStateChanged?.Invoke(this, CurrentState);
            }
        }
        
        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                CurrentState = GameState.Playing;
                OnGameStateChanged?.Invoke(this, CurrentState);
            }
        }
        
        public void Update(double deltaTime)
        {
            if (CurrentState != GameState.Playing)
                return;
            
            // 更新时间
            RemainingTime -= deltaTime;
            OnTimeChanged?.Invoke(this, RemainingTime);
            
            if (RemainingTime <= 0)
            {
                // 时间到，检查是否达到目标分数
                if (Score >= TargetScore)
                {
                    CompleteLevel();
                }
                else
                {
                    GameOver();
                }
                return;
            }
            
            // 更新陷阱效果
            if (trapActive)
            {
                trapTimer -= deltaTime;
                if (trapTimer <= 0)
                {
                    trapActive = false;
                }
            }
            
            // 更新玩家
            Player.Update(deltaTime);
            
            // 限制玩家在游戏区域内
            if (Player.X < 0)
                Player.X = 0;
            if (Player.X + Player.Width > GameWidth)
                Player.X = GameWidth - Player.Width;
            if (Player.Y < 0)
                Player.Y = 0;
            if (Player.Y + Player.Height > GameHeight)
                Player.Y = GameHeight - Player.Height;
            
            // 生成钱币
            coinSpawnTimer += deltaTime;
            if (coinSpawnTimer >= coinSpawnRate)
            {
                SpawnCoin();
                coinSpawnTimer = 0;
            }
            
            // 生成障碍物
            obstacleSpawnTimer += deltaTime;
            if (obstacleSpawnTimer >= obstacleSpawnRate)
            {
                SpawnObstacle();
                obstacleSpawnTimer = 0;
            }
            
            // 更新钱币
            for (int i = Coins.Count - 1; i >= 0; i--)
            {
                Coins[i].Update(deltaTime);
                
                // 检查钱币是否超出屏幕底部
                if (Coins[i].Y > GameHeight)
                {
                    Coins.RemoveAt(i);
                    continue;
                }
                
                // 检查玩家是否收集到钱币
                if (!trapActive && CheckCollision(Player, Coins[i]))
                {
                    // 收集钱币
                    CollectCoin(Coins[i]);
                    Coins.RemoveAt(i);
                }
            }
            
            // 更新障碍物
            for (int i = Obstacles.Count - 1; i >= 0; i--)
            {
                Obstacles[i].Update(deltaTime);
                
                // 检查障碍物是否超出屏幕底部
                if (Obstacles[i].Y > GameHeight)
                {
                    Obstacles.RemoveAt(i);
                    continue;
                }
                
                // 检查玩家是否碰到障碍物
                if (CheckCollision(Player, Obstacles[i]))
                {
                    // 处理障碍物效果
                    HandleObstacleEffect(Obstacles[i]);
                    Obstacles.RemoveAt(i);
                }
            }
            
            // 检查是否达到目标分数
            if (Score >= TargetScore)
            {
                CompleteLevel();
            }
        }
        
        private void SpawnCoin()
        {
            // 随机生成钱币类型
            int coinTypeRandom = random.Next(100);
            CoinType coinType;
            
            // 根据关卡难度调整钱币类型概率
            if (coinTypeRandom < 5) // 5%概率生成假币
            {
                coinType = CoinType.FakeCoin;
            }
            else if (coinTypeRandom < 10) // 5%概率生成红包
            {
                coinType = CoinType.RedPacket;
            }
            else if (coinTypeRandom < 15 && CurrentLevel >= 3) // 5%概率生成100元（仅在3关以后）
            {
                coinType = CoinType.Coin100;
            }
            else if (coinTypeRandom < 25 && CurrentLevel >= 2) // 10%概率生成50元（仅在2关以后）
            {
                coinType = CoinType.Coin50;
            }
            else if (coinTypeRandom < 40 && CurrentLevel >= 1) // 15%概率生成20元
            {
                coinType = CoinType.Coin20;
            }
            else if (coinTypeRandom < 65) // 25%概率生成10元
            {
                coinType = CoinType.Coin10;
            }
            else // 35%概率生成5元
            {
                coinType = CoinType.Coin5;
            }
            
            // 随机生成钱币位置
            double x = random.NextDouble() * (GameWidth - 30);
            
            // 创建钱币
            Coin coin = new Coin(x, -30, coinType);
            Coins.Add(coin);
        }
        
        private void SpawnObstacle()
        {
            // 随机生成障碍物类型
            ObstacleType obstacleType = random.Next(2) == 0 ? ObstacleType.Thief : ObstacleType.Trap;
            
            // 随机生成障碍物位置
            double x = random.NextDouble() * (GameWidth - 40);
            
            // 创建障碍物
            Obstacle obstacle = new Obstacle(x, -40, obstacleType);
            Obstacles.Add(obstacle);
        }
        
        private void CollectCoin(Coin coin)
        {
            // 增加分数
            Score += coin.Value;
            OnScoreChanged?.Invoke(this, Score);
            
            // 检查连续收集相同面额
            if (coin.Type == lastCollectedCoinType && coin.Type != CoinType.FakeCoin)
            {
                consecutiveCollectionCount++;
                if (consecutiveCollectionCount >= 5)
                {
                    // 连续收集5个相同面额，奖励5个子
                    Score += 5;
                    OnScoreChanged?.Invoke(this, Score);
                    consecutiveCollectionCount = 0;
                }
            }
            else
            {
                lastCollectedCoinType = coin.Type;
                consecutiveCollectionCount = 1;
            }
        }
        
        private void HandleObstacleEffect(Obstacle obstacle)
        {
            tookDamage = true;
            
            switch (obstacle.Type)
            {
                case ObstacleType.Thief:
                    // 小偷：碰到会被偷走50个子
                    Score = Math.Max(0, Score - 50);
                    OnScoreChanged?.Invoke(this, Score);
                    break;
                case ObstacleType.Trap:
                    // 陷阱：踩中后5秒内无法收集钱币
                    trapActive = true;
                    trapTimer = 5.0;
                    break;
            }
        }
        
        private void CompleteLevel()
        {
            // 检查是否是银行关卡（每3关）
            if (CurrentLevel % 3 == 0)
            {
                CurrentState = GameState.BankLevel;
                OnGameStateChanged?.Invoke(this, CurrentState);
            }
            else
            {
                // 检查是否无伤通关
                if (!tookDamage)
                {
                    // 无伤通关奖励100个子
                    Score += 100;
                    OnScoreChanged?.Invoke(this, Score);
                }
                
                // 检查是否达成目标分数的150%
                if (Score >= TargetScore * 1.5)
                {
                    // 获得"金元宝"道具（可抵挡一次障碍）
                    // 这里可以添加金元宝道具的逻辑
                }
                
                CurrentState = GameState.LevelComplete;
                OnGameStateChanged?.Invoke(this, CurrentState);
            }
        }
        
        public void NextLevel()
        {
            CurrentLevel++;
            CalculateTargetScore();
            
            // 清空游戏对象
            Coins.Clear();
            Obstacles.Clear();
            
            // 重置玩家位置
            Player.X = GameWidth / 2;
            Player.Y = GameHeight - 100;
            
            // 调整游戏难度
            coinSpawnRate = Math.Max(0.5, 2.0 - (CurrentLevel - 1) * 0.1); // 每关减少0.1秒
            obstacleSpawnRate = Math.Max(2.0, 5.0 - (CurrentLevel - 1) * 0.2); // 每关减少0.2秒
            
            // 重置计时器
            coinSpawnTimer = 0;
            obstacleSpawnTimer = 0;
            RemainingTime = 60;
            
            // 重置状态
            tookDamage = false;
            trapActive = false;
            trapTimer = 0;
            
            // 开始新关卡
            CurrentState = GameState.Playing;
            OnGameStateChanged?.Invoke(this, CurrentState);
        }
        
        public void BankLevelComplete(bool doubleScore)
        {
            if (doubleScore)
            {
                // 将当前"子"兑换为双倍分数
                Score *= 2;
                OnScoreChanged?.Invoke(this, Score);
            }
            
            // 进入下一关
            NextLevel();
        }
        
        private void GameOver()
        {
            CurrentState = GameState.GameOver;
            OnGameStateChanged?.Invoke(this, CurrentState);
        }
        
        public void LoseLife()
        {
            tookDamage = true;
            Lives--;
            OnLivesChanged?.Invoke(this, Lives);
            
            if (Lives <= 0)
            {
                GameOver();
            }
        }
        
        private void CalculateTargetScore()
        {
            // 根据关卡计算目标分数
            TargetScore = 100 * CurrentLevel;
        }
        
        private bool CheckCollision(GameObject obj1, GameObject obj2)
        {
            return obj1.X < obj2.X + obj2.Width &&
                   obj1.X + obj1.Width > obj2.X &&
                   obj1.Y < obj2.Y + obj2.Height &&
                   obj1.Y + obj1.Height > obj2.Y;
        }
        
        // 添加公共方法来获取无伤通关状态
        public bool GetNoHitStatus()
        {
            return !tookDamage;
        }
        
        // 添加公共方法来增加分数
        public void AddScore(int value)
        {
            Score += value;
            OnScoreChanged?.Invoke(this, Score);
        }
    }
}