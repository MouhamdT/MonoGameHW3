using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Assignment03;

//an image on the screen
public class Sprite : GameObject, IDrawable
{
    public Spritesheet Spritesheet { get; set; }
    public Color Color { get; set; } = Color.White;
    public int SortingOrder { get; set; } = 0;
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;

    //0 is the top left and 1 is the bottom right, so 0.5 is the center
    public Vector2 Origin { get; set; } = new Vector2(0.5f, 0.5f);

    //the part of the texture we draw
    protected Rectangle frame;

    public Sprite(string name)
    {
        Spritesheet = SpriteManager.GetSprite(name);
        frame = Spritesheet[0, 0];
    }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        //monogame wants the origin in texture pixels
        Vector2 originInPixels = new Vector2(frame.Width * Origin.X, frame.Height * Origin.Y);

        spriteBatch.Draw(
            Spritesheet.Texture,
            Transform.Position,
            frame,
            Color,
            MathHelper.ToRadians(Transform.Rotation),
            originInPixels,
            Transform.Scale,
            Effects,
            LayerDepth.FromSortingOrder(SortingOrder)
        );
    }
}
