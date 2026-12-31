using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Assignment03;

//loads each texture once and keeps it by name
public class SpriteManager
{
    public static ContentManager Content { get; set; }

    private static Dictionary<string, Spritesheet> spritesheets = new Dictionary<string, Spritesheet>();

    public static void AddSprite(string name, string filePath, int columns = 1, int rows = 1)
    {
        Spritesheet spritesheet = new Spritesheet();
        spritesheet.Texture = Content.Load<Texture2D>(filePath);
        spritesheet.Columns = columns;
        spritesheet.Rows = rows;

        spritesheets[name] = spritesheet;
    }

    public static Spritesheet GetSprite(string name)
    {
        return spritesheets[name];
    }
}
