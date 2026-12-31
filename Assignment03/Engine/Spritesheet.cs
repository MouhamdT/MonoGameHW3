using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Assignment03;

//a texture that is split into frames
public class Spritesheet
{
    public Texture2D Texture { get; set; }
    public int Columns { get; set; }
    public int Rows { get; set; }

    //x is the column and y is the row
    public Rectangle this[int x, int y]
    {
        get
        {
            int width = Texture.Width / Columns;
            int height = Texture.Height / Rows;

            return new Rectangle(x * width, y * height, width, height);
        }
    }
}
