using DrawingLib.Graphics;
using DrawingLib.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Input
{
    public sealed class CustomKeyboard : ICustomKeyboard
    {
        private static CustomKeyboard _instance = null;

        public static CustomKeyboard Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CustomKeyboard();
                }
                return _instance;
            }
        }

        public KeyboardState Previous { get; set; }
        public KeyboardState Current { get; set; }

        private CustomKeyboard()
        {
            Previous = new KeyboardState();
            Current = new KeyboardState();
        }

        public bool IsKeyClicked(Keys key)
        {
            return Previous.IsKeyUp(key) && Current.IsKeyDown(key);
        }

        public bool IsKeyDown(Keys key)
        {
            return Current.IsKeyDown(key);
        }

        public void Update()
        {
            Previous = Current;
            Current = Keyboard.GetState();
        }
    }
}
