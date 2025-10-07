using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Graphics
{
    public class Screen : IScreen
    {
        public int Height => _renderTarget.Height;

        public int Width => _renderTarget.Width;

        private RenderTarget2D _renderTarget;
        private bool _isSet;

        public Screen(RenderTarget2D renderTarget)
        {
            _renderTarget = renderTarget;
        }

        public Rectangle CalculateDestinationRectangle()
        {
            double aspectRatio = Width / Height;
            int scaledWidth;
            int scaledHeight;
            int windowWidth = _renderTarget.GraphicsDevice.Viewport.Width;
            int windowHeight = _renderTarget.GraphicsDevice.Viewport.Height;
            int xCoord;
            int yCoord;

            if (windowWidth > windowHeight)
            {
                scaledWidth = (int)(windowHeight * aspectRatio);
                scaledHeight = windowHeight;
                xCoord = (windowWidth - scaledWidth) / 2;
                yCoord = 0;
            }
            else
            {
                scaledWidth = windowWidth;
                scaledHeight = (int)(windowWidth / aspectRatio);
                xCoord = 0;
                yCoord = (windowHeight - scaledHeight) / 2;
            }

            return new Rectangle(xCoord, yCoord, scaledWidth, scaledHeight);
        }

        public void Dispose()
        {
            _renderTarget.GraphicsDevice.Dispose();
        }

        public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
        {
            spritesRenderer.Begin(textureFiltering);
            spritesRenderer.Draw(_renderTarget, CalculateDestinationRectangle(), Color.White);
            spritesRenderer.End();
        }

        public void Set()
        {
            if (!_isSet)
            {
                _renderTarget.GraphicsDevice.SetRenderTarget(_renderTarget);
                _isSet = true;
            }
        }

        public void UnSet()
        {
            if (_isSet)
            {
                _renderTarget.GraphicsDevice.SetRenderTarget(null);
                _isSet = false;
            }
        }
    }
}
