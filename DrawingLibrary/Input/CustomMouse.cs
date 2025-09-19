using DrawingLib.Graphics;
using DrawingLib.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Input
{
    public sealed class CustomMouse : ICustomMouse
    {
        private static CustomMouse _instance = null;

        public static CustomMouse Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CustomMouse();
                }
                return _instance;
            }
        }

        public Point WindowPosition => new Point(Current.X, Current.Y);

        public MouseState Previous;
        public MouseState Current;

        private CustomMouse()
        {
            Previous = new MouseState();
            Current = new MouseState();
        }

        public Vector2? GetScreenPosition(IScreen screen)
        {
            Rectangle gameScreen = screen.CalculateDestinationRectangle();
            int translatedXCoord;
            int translatedYCoord;
            if (WindowPosition.X < gameScreen.X || WindowPosition.X > gameScreen.Width + gameScreen.X || WindowPosition.Y < gameScreen.Y || WindowPosition.Y > gameScreen.Height + gameScreen.Y)
            {
                return null;
            } 
            if (gameScreen.X > gameScreen.Y)
            {
                translatedXCoord = WindowPosition.X - gameScreen.X;
                translatedYCoord = WindowPosition.Y;
            }
            else
            {
                translatedXCoord = WindowPosition.X;
                translatedYCoord = WindowPosition.Y - gameScreen.Y;
            }
            int scaledXCoord = (translatedXCoord * 640) / gameScreen.Width;
            int scaledYCoord = (translatedYCoord * 480) / gameScreen.Height;

            return new Vector2(scaledXCoord, scaledYCoord);
        }

        public bool IsLeftButtonClicked()
        {
            return Previous.LeftButton == ButtonState.Released && Current.LeftButton == ButtonState.Pressed;
        }

        public bool IsLeftButtonDown()
        {
            return Current.LeftButton == ButtonState.Pressed;

        }

        public bool IsLeftButtonUp()
        {
            return Current.LeftButton == ButtonState.Released;

        }

        public bool IsMiddleButtonClicked()
        {
            return Previous.MiddleButton == ButtonState.Released && Current.MiddleButton == ButtonState.Pressed;

        }

        public bool IsMiddleButtonDown()
        {
            return Current.MiddleButton == ButtonState.Pressed;
        }

        public bool IsRightButtonClicked()
        {
            return Previous.RightButton == ButtonState.Released && Current.RightButton == ButtonState.Pressed;
        }

        public bool IsRightButtonDown()
        {
            return Current.RightButton == ButtonState.Pressed;
        }

        public void Update()
        {
            Previous = Current;
            Current = Mouse.GetState();
        }
    }
}
