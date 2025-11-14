using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using DrawingLib.Graphics;
using ShapeLibrary;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Fireworks;

namespace FireworksSimulator;

public class FireworksSimulatorGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private ShapesRenderer _shapesRenderer;
    private SpritesRenderer _spritesRenderer;
    private Screen _screen;
    private RenderTarget2D _renderTarget;
    private CustomKeyboard _customKeyboard;
    private FireworkEnvironment _fireworkEnvironment;
    private List<IFirework> _fireworks;
    private Texture2D _fadeTexture;
    public FireworksSimulatorGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        _customKeyboard= CustomKeyboard.Instance;
        _fireworkEnvironment = new FireworkEnvironment();
        _fireworks = _fireworkEnvironment.FireworksList;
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
        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);
        _fadeTexture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
        
    }

    protected override void Update(GameTime gameTime)
    {
        _customKeyboard.Update();
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || _customKeyboard.IsKeyClicked(Keys.Escape))
        {
            Exit();

        }
        if (_customKeyboard.IsKeyClicked(Keys.Space))
        {
            _screen.Set();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, Colour.GetRandomColour(), new ExplosionPattern()));
            _screen.UnSet();
        }
        if (_customKeyboard.IsKeyClicked(Keys.R))
        {
            _screen.Set();
            Colour colour = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateRectangle(0, 0, 5, 2, colour))));
            _screen.UnSet();
        }
        if (_customKeyboard.IsKeyClicked(Keys.C))
        {
            _screen.Set();
            Colour colour = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour))));
            _screen.UnSet();
        }
        if (_customKeyboard.IsKeyClicked(Keys.H))
        {
            _screen.Set();
            Colour colour = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, colour, new ShapeExplosionPattern(ShapesFactory.CreateTriangle(0, 0, 5, 5, colour))));
            _screen.UnSet();
        }
        if (_customKeyboard.IsKeyClicked(Keys.L))
        {
            _screen.Set();
            Colour colour1 = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, _screen.Width / 2, _screen.Height, colour1, 35, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour1))));
            Colour colour2 = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, _screen.Width / 4, _screen.Height, colour2, 35, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour2))));
            Colour colour3 = Colour.GetRandomColour();
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(_screen.Width, _screen.Height, _screen.Width / 4 + _screen.Width / 2, _screen.Height, colour3, 35, new ShapeExplosionPattern(ShapesFactory.CreateCircle(0, 0, 5, colour3))));
            _screen.UnSet();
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
