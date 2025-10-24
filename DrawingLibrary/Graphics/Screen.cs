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
        public int Width => _renderTarget.GraphicsDevice.Viewport.Width;
        public int Height => _renderTarget.GraphicsDevice.Viewport.Height;

        public int Width => _renderTarget.GraphicsDevice.Viewport.Width;
        private double _aspectRatio;
        private RenderTarget2D _renderTarget;
        private bool _isSet;

        public Screen(RenderTarget2D renderTarget)
        {
            _renderTarget = renderTarget;
            _aspectRatio = renderTarget.Width / renderTarget.Height;
        }

        public Rectangle CalculateDestinationRectangle()
        {
            int scaledWidth;
            int scaledHeight;
            int xCoord;
            int yCoord;

            if (Width > Height)
            {
                scaledWidth = (int)(Height * _aspectRatio);
                scaledHeight = Height;
                xCoord = (Width - scaledWidth) / 2;
                yCoord = 0;
            }
            else
            {
                scaledWidth = Width;
                scaledHeight = (int)(Width / _aspectRatio);
                xCoord = 0;
                yCoord = (Height - scaledHeight) / 2;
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
