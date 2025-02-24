using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleSnakeGame.Core
{
    internal class Input
    {
        // Load list of available keyboard buttons "Used to store keyboard cases"
        private static Hashtable KeyTable = new Hashtable();

        // Perform a check to see if a particular button is pressed
        public static bool KeyPressed(Keys key)
        {
            if (KeyTable[key] == null)
            {
                return false;
            }

            return (bool)KeyTable[key];
        }

        // Detect if a keyboard button is pressed
        public static void ChangeState (Keys key, bool state)
        {
            KeyTable[key] = state;
        }
    }
}
