using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Assignment03;

//loads the content and runs the main loop
public class Game1 : Game
{
    public static Vector2 ScreenSize { get; } = new Vector2(1280, 720);

    private GraphicsDeviceManager graphics;
    private SpriteBatch spriteBatch;

    //the loop only uses these lists, so new objects dont change it
    private List<IUpdatable> updatables = new List<IUpdatable>();
    private List<IDrawable> drawables = new List<IDrawable>();

    private Level level;

    public Game1()
    {
        graphics = new GraphicsDeviceManager(this);
        graphics.PreferredBackBufferWidth = (int)ScreenSize.X;
        graphics.PreferredBackBufferHeight = (int)ScreenSize.Y;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        SpriteManager.Content = Content;
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);

        SpriteManager.AddSprite("sky", "Images/sky");
        SpriteManager.AddSprite("sun", "Images/sun");
        SpriteManager.AddSprite("cloud", "Images/cloud");
        SpriteManager.AddSprite("hills_far", "Images/hills_far");
        SpriteManager.AddSprite("hills_near", "Images/hills_near");
        SpriteManager.AddSprite("tree_green", "Images/tree_green");
        SpriteManager.AddSprite("tree_orange", "Images/tree_orange");
        SpriteManager.AddSprite("bush", "Images/bush");
        SpriteManager.AddSprite("ground", "Images/ground");

        Start();
    }

    private void Start()
    {
        level = new Level();

        updatables.Add(level);
        drawables.Add(level);

        foreach (IUpdatable updatable in updatables)
        {
            updatable.Start();
        }
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        foreach (IUpdatable updatable in updatables)
        {
            updatable.Update(gameTime);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        //without this sort mode the layer depth is ignored
        spriteBatch.Begin(SpriteSortMode.FrontToBack);

        foreach (IDrawable drawable in drawables)
        {
            drawable.Draw(spriteBatch);
        }

        spriteBatch.End();

        base.Draw(gameTime);
    }
}
