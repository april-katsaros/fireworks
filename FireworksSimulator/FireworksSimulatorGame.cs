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
    private CustomMouse _customMouse;
    private CustomKeyboard _customKeyboard;
    private List<ICircle> _circles;
    private List<IParticle> _particles;
    private List<IRectangle> _rectangles;
    private float _radius;
    private float _width;
    private float _height;
    private FireworkEnvironment _fireworkEnvironment;
    private List<IFirework> _fireworks;
    private Texture2D _fadeTexture;
    public FireworksSimulatorGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        _customMouse = CustomMouse.Instance;
        _customKeyboard= CustomKeyboard.Instance;
        _circles = new List<ICircle>();
        _rectangles = new List<IRectangle>();
        _particles = new List<IParticle>();
        _width = 50;
        _height = 20;
        _radius = 12;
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
            // TODO: generate random colour for each firework
            _fireworkEnvironment.AddFirework(FireworksFactory.CreateFirework(10, 10, new Colour(0, 0, 255), new ExplosionPattern()));
        }

        // TODO: Add your update logic here
        _customMouse.Update();
        Vector2? screenPosition = _customMouse.GetScreenPosition(_screen);
        if (_customMouse.IsLeftButtonClicked())
        {
            if (screenPosition != null)
            {
                _screen.Set();
                _circles.Add(ShapesFactory.CreateCircle(screenPosition.Value.X, screenPosition.Value.Y, _radius, new Colour(255, 0, 0)));
                _particles.Add(ParticlesFactory.CreateParticle(screenPosition.Value.X, screenPosition.Value.Y, new Colour(255, 0, 0), 50));
                _screen.UnSet();
            }
        }
        if (_customMouse.IsRightButtonClicked())
        {
            if (screenPosition != null) {
                _screen.Set();
                _rectangles.Add(ShapesFactory.CreateRectangle(screenPosition.Value.X, screenPosition.Value.Y, _width, _height, new Colour(0, 0, 255)));
                _screen.UnSet();

            }
        }
        if (_customMouse.IsMiddleButtonClicked())
        {
            _circles.Clear();
            _rectangles.Clear();
        }

        foreach (var particle in _particles)
        {
            particle.Update();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // TODO: Add your drawing code here
        _screen.Set();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _shapesRenderer.Begin();
        foreach (var circle in _circles)
        {
            _shapesRenderer.DrawShape(circle, 1f);
        }
        foreach (var particle in _particles)
        {
            if (!particle.Done)
            {
                _shapesRenderer.DrawShape(particle.Circle, 1f);
            }
        }
        foreach (var rectangle in _rectangles)
        {
            _shapesRenderer.DrawShape(rectangle, 1f);
        }
        _shapesRenderer.End();
        _screen.UnSet();
        _screen.Present(_spritesRenderer);
        base.Draw(gameTime);
    }
}
