using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleSnakeGame.Core
{
    public class Settings
    {
        public static int Width  { get; set; }   
        public static int Height { get; set; }   
        public static int Speed  { get; set; }   
        public static int Score  { get; set; }   
        public static int Points { get; set; }   
        public static bool GameOver { get; set; }   
        public static Directions direction { get; set; }


        public Settings()
        {
            Width = 16; 
            Height = 16; 
            Speed = 16; 
            Score = 0;  // Start game
            Points = 100;
            GameOver = false;
            direction = Directions.Down;
        }
    }
}
