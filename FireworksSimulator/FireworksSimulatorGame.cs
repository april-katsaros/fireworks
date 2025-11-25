using DrawingLib.Graphics;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Fireworks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLibrary;
using System.Collections.Generic;
using System.Net.Http.Headers;
using static System.Net.Mime.MediaTypeNames;

namespace FireworksSimulator;

// any code related to displaying text on screen was implemented following theses tutorials:
// https://docs.monogame.net/articles/getting_to_know/howto/graphics/HowTo_Draw_Text.html
// https://docs.monogame.net/articles/getting_started/tools/mgcb.html
public class FireworksSimulatorGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private ShapesRenderer _shapesRenderer;
    private SpritesRenderer _spritesRenderer;
    private Screen _screen;
    private RenderTarget2D _renderTarget;
    private FireworkEnvironment _fireworkEnvironment;
    private List<IFirework> _fireworks;
    private List<IFirework> _queue;
    private bool _isQueueEnabled;
    private Texture2D _fadeTexture;
    private SpriteFont _font;
    private Vector2 _fontPosition;

    public FireworksSimulatorGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        _fireworkEnvironment = new FireworkEnvironment();
        _fireworks = _fireworkEnvironment.FireworksList;
        _queue = new List<IFirework>(5);
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _renderTarget = new RenderTarget2D(GraphicsDevice, 640, 480, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        _screen = new Screen(_renderTarget);
        _shapesRenderer = new ShapesRenderer(_graphics.GraphicsDevice);
        _spritesRenderer = new SpritesRenderer(_graphics.GraphicsDevice);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _font = Content.Load<SpriteFont>("QueueFont");
        _fontPosition = new Vector2(110, _screen.Height - 25);
        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);
        _fadeTexture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
        
    }

    protected override void Update(GameTime gameTime)
    {
        CustomKeyboard.Instance.Update();
        CustomMouse.Instance.Update();
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || CustomKeyboard.Instance.IsKeyClicked(Keys.Escape))
        {
            Exit();

        }

        if (CustomKeyboard.Instance.IsKeyClicked(Keys.Q))
        {
            _isQueueEnabled = !_isQueueEnabled;
            _queue.Clear();
        }

        if (CustomKeyboard.Instance.IsKeyClicked(Keys.Space))
        {
            _screen.Set();
            if (_isQueueEnabled)
            {
                if (_queue.Count < 5) _queue.Add(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, Colour.GetRandomColour(), new ExplosionPattern()));
            }
            else _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, Colour.GetRandomColour(), new ExplosionPattern()));
            _screen.UnSet();
        }
        if (CustomKeyboard.Instance.IsKeyClicked(Keys.R))
        {
            _screen.Set();
            Colour colour = Colour.GetRandomColour();
            if (_isQueueEnabled)
            {
                if (_queue.Count < 5) _queue.Add(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateRectangle(0, 0, 5, 2, colour))));
            }
            else _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateRectangle(0, 0, 5, 2, colour))));
            _screen.UnSet();
        }
        if (CustomKeyboard.Instance.IsKeyClicked(Keys.C))
        {
            _screen.Set();
            Colour colour = Colour.GetRandomColour();
            if (_isQueueEnabled)
            {
                if (_queue.Count < 5) _queue.Add(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour))));
            }
            else _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour))));
            _screen.UnSet();
        }
        if (CustomKeyboard.Instance.IsKeyClicked(Keys.H))
        {
            _screen.Set();
            Colour colour = Colour.GetRandomColour();
            if (_isQueueEnabled)
            {
                if (_queue.Count < 5) _queue.Add(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateTriangle(0, 0, 5, 5, colour))));
            }
            else _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateTriangle(0, 0, 5, 5, colour))));
            _screen.UnSet();
        }

        if (CustomKeyboard.Instance.IsKeyClicked(Keys.L) && !_isQueueEnabled)
        {
            _screen.Set();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, 0, _screen.Height, Colour.GetRandomColour(), 35, new DiagonalExplosionPattern(10, -8)));
            Colour colour = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, _screen.Width / 2, _screen.Height, colour, 35, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour))));
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, _screen.Width, _screen.Height, Colour.GetRandomColour(), 35, new DiagonalExplosionPattern(-10, -8)));
            _screen.UnSet();
        }

        if (CustomMouse.Instance.IsRightButtonClicked() && _isQueueEnabled && _queue.Count > 0)
        {
            _queue.RemoveAt(_queue.Count - 1);
        }

        if (CustomKeyboard.Instance.IsKeyClicked(Keys.Enter))
        {
            foreach (var firework in _queue)
            {
                _fireworkEnvironment.AddFirework(firework);
            }
            _queue.Clear();
            _isQueueEnabled = false;
        }

        // TODO: Add your update logic here
        _fireworkEnvironment.Update();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // TODO: Add your drawing code here
        _screen.Set();
        _shapesRenderer.Begin();
        _spritesRenderer.Begin(true);
        _spritesRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);

        if (_isQueueEnabled)
        {
            _spriteBatch.Begin();
            string message = "Queue Size: " + _queue.Count;
            Vector2 FontOrigin = _font.MeasureString(message) / 2;
            _spriteBatch.DrawString(_font, message, _fontPosition, Color.Red,
                0, FontOrigin, 1.0f, SpriteEffects.None, 0.5f);
            _spriteBatch.End();
        }

        foreach (var firework in _fireworks)
        {
            if (!firework.Exploded)
            {
                _shapesRenderer.DrawShape(firework.Launcher.Circle, 6f);
            }
            else
            {
                foreach (var particle in firework.Particles)
                {
                    _shapesRenderer.DrawShape(particle.Circle, 2f);
                }
            }
        }
        _spritesRenderer.End();
        _shapesRenderer.End();
        _screen.UnSet();
        _graphics.GraphicsDevice.Clear(Color.CornflowerBlue);
        _screen.Present(_spritesRenderer);
        base.Draw(gameTime);
    }
}
