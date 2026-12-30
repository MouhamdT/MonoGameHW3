using Microsoft.Xna.Framework.Graphics;

namespace Assignment03;

//anything that can be drawn on the screen
public interface IDrawable
{
    void Draw(SpriteBatch spriteBatch);
}
