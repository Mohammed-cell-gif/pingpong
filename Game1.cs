using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace pingpong;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    Texture2D pixel;
    Rectangle leftpaddle = new Rectangle(0, 0, 20, 100);
    Rectangle rightpaddle = new Rectangle(800 - 20,0,20, 100);
    Rectangle ball = new Rectangle(390, 250, 20, 20);
    int ballSpeedX = 3;
    int ballSpeedY = 3;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        pixel = new Texture2D(GraphicsDevice, 1, 1);


        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        ball.Y += ballSpeedY;
        ball.X += ballSpeedX;
        if (ball.Bottom >= 480)
        {
            ball.Y = 480 - ball.Height;
            ballSpeedY *= -1;

        }
        if (ball.Y <= 0)
        {
            ball.Y = 0;
            ballSpeedY *= -1;
        }
        if (ball.Intersects(leftpaddle) || ball.Intersects(rightpaddle))
        {
            ballSpeedX *= -1;
        }
        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        _spriteBatch.Draw(pixel, leftpaddle, Color.DarkSalmon);
       _spriteBatch.Draw(pixel, rightpaddle, Color.DarkSalmon);
        _spriteBatch.Draw(pixel, ball, Color.Orange);
        _spriteBatch.End();
                // TODO: Add your drawing code here

                base.Draw(gameTime);
    }
}
