using System;
using System.Data;
using System.Drawing;
using SimpleSnakeGame.Core;

namespace SimpleSnakeGame
{
    public partial class SnakeGame : Form
    {
        private List<Circle> snake = new List<Circle>();
        private Circle food = new Circle();
        private int highScore = 0;

        public SnakeGame()
        {
            InitializeComponent();

            // Set settings to default
            new Settings();

            // Set game speeed and start timer 
            gameTimer.Interval = 1500 / Settings.Speed;
            gameTimer.Tick += UpdateScreen;
            gameTimer.Start(); // Start game

            // Start a new game
            StartGame();
        }

        private void StartGame()
        {
            lblGameOver.Visible = false;

            LoadHighScore();
            lblHighScore.Text = "Highest Score: " + highScore.ToString();


            // ٍSet settings todefault
            new Settings();

            // Create a new player object
            snake.Clear();
            Circle head = new Circle();
            head.X = 10;
            head.Y = 5;
            snake.Add(head);

            /*
            Set font and text color
            lblScore.Font = new Font("Arial", 28, FontStyle.Bold);
            lblScore.ForeColor = Color.Green;
            */

            lblScore.Text = "Score: " + Settings.Score.ToString();

            GenerateFood();
        }

        private void LoadHighScore()
        {
            if (File.Exists("highscore.txt"))
            {
                string scoreText = File.ReadAllText("highscore.txt");
                int.TryParse(scoreText, out highScore);
            }
            else
            {
                highScore = 0;
            }
        }

        private void SaveHighScore()
        {
            File.WriteAllText("highscore.txt", highScore.ToString());
        }


        // generate random food
        private void GenerateFood()
        {
            int maxXPos = pbCavcas.Size.Width / Settings.Width;
            int maxYPos = pbCavcas.Size.Height / Settings.Height;

            Random random = new Random();
            food = new Circle();
            food.X = random.Next(0, maxXPos);
            food.Y = random.Next(0, maxYPos);
        }

        private void UpdateScreen(object sender, EventArgs e)
        {
            // Check foe game over
            if (Settings.GameOver == true)
            {
                // Check if enter  is pressed
                if (Input.KeyPressed(Keys.Enter))
                {
                    StartGame();
                }

            }
            else
            {
                if (Input.KeyPressed(Keys.Right) && Settings.direction != Directions.Left)
                    Settings.direction = Directions.Right;

                else if (Input.KeyPressed(Keys.Left) && Settings.direction != Directions.Right)
                    Settings.direction = Directions.Left;

                else if (Input.KeyPressed(Keys.Up) && Settings.direction != Directions.Down)
                    Settings.direction = Directions.Up;

                else if (Input.KeyPressed(Keys.Down) && Settings.direction != Directions.Up)
                    Settings.direction = Directions.Down;

                MovePlayer();
            }

            pbCavcas.Invalidate();

        }


        private void pbCavcas_Paint(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;

            if (!Settings.GameOver)
            {

                // Set color of snake
                Brush snakeColor;

                // Draw sanke
                for (int i = 0; i < snake.Count; i++)
                {
                    if (i == 0)
                    {
                        snakeColor = Brushes.Black;  // Draw head
                    }
                    else
                    {
                        snakeColor = Brushes.Green;   // Rest of body
                    }

                    // Draw snake
                    canvas.FillEllipse(snakeColor,  // FillEllipse draw Elips
                        new Rectangle(snake[i].X * Settings.Width,
                                       snake[i].Y * Settings.Height,
                                       Settings.Width, Settings.Height));

                    //  Draw food
                    canvas.FillEllipse(Brushes.Red,
                        new Rectangle(food.X * Settings.Width,
                                      food.Y * Settings.Height,
                                      Settings.Width, Settings.Height));

                    // Draw food in random color
                    //Random random = new Random();
                    //Brush foodBrush = new SolidBrush(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
                    //canvas.FillEllipse(foodBrush,
                    //    new Rectangle(food.X * Settings.Width,
                    //                  food.Y * Settings.Height,
                    //                  Settings.Width, Settings.Height));
                }
            }
            else
            {
                string gameOver = $"Game over \nYour final score : {Settings.Score}\n" +
                    $"Press Enter to try again";
                lblGameOver.Text = gameOver;
                lblGameOver.Visible = true;
            }
        }

        private void MovePlayer()
        {
            // Move the snake's body to the previous location of the part before it.
            for (int i = snake.Count - 1; i >= 0; i--)
            {
                // Move head
                if (i == 0)
                {
                    switch (Settings.direction)
                    {
                        case Directions.Right:
                            snake[i].X++;
                            break;

                        case Directions.Left:
                            snake[i].X--;
                            break;
                        case Directions.Up:
                            snake[i].Y--;
                            break;

                        case Directions.Down:
                            snake[i].Y++;
                            break;
                    }

                    // Get max X and Y pos
                    int maxXPos = pbCavcas.Size.Width / Settings.Width;
                    int maxYPos = pbCavcas.Size.Height / Settings.Height;

                    // Detect collission with game border
                    if (snake[i].X < 0 || snake[i].Y < 0
                        || snake[i].X >= maxXPos || snake[i].Y >= maxYPos)
                    {
                        Die();
                    }

                    // Detect collission with body
                    for (int j = 1; j < snake.Count; j++)
                    {
                        // Check for collision with snake body
                        if (snake[i].X == snake[j].X &&
                            snake[i].Y == snake[j].Y)
                        {
                            Die();
                        }
                    }

                    // Detect collission with food piece
                    if (snake[0].X == food.X && snake[0].Y == food.Y)
                    {
                        Eat();
                    }


                }
                else
                {
                    // Move body
                    snake[i].X = snake[i - 1].X;
                    snake[i].Y = snake[i - 1].Y;
                }

            }
        }

        private void Die()
        {
            Settings.GameOver = true;

            if (Settings.Score > highScore)
            {
                highScore = Settings.Score;
                SaveHighScore();
                lblHighScore.Text = "Highest Score: " + highScore.ToString();
            }
        }

        private void Eat()
        {
            // Add circle to body
            Circle food = new Circle();
            food.X = snake[snake.Count - 1].X;
            food.Y = snake[snake.Count - 1].Y;

            snake.Add(food);

            // Update score
            Settings.Score += Settings.Points;
            // Set font and text color when increasing score
            //lblScore.Font = new Font("Arial", 28, FontStyle.Bold);
            //lblScore.ForeColor = Color.Green;

            lblScore.Text = "Score: " + Settings.Score.ToString();


            GenerateFood();
        }

        private void SnakeGame_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void SnakeGame_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }

        //private void lblHighScore_Click(object sender, EventArgs e)
        //{

        //}
    }
}