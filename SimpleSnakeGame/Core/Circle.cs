using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleSnakeGame.Core
{
    internal class Circle
    {
        public int X { get; set; }   // To horizontal position
        public int Y { get; set; }   // To vertical position

        public Circle()
        {
            X = 0;
            Y = 0;
        }

    }
}
