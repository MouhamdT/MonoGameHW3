using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Assignment03;

//the level, made of sprites on different layers
public class Level : GameObject, IDrawable
{
    private List<Sprite> sprites = new List<Sprite>();

    public override void Start()
    {
        base.Start();

        //the sky is added last to show that only the sorting order matters
        AddSprite("tree_green", 215, 690, 1.05f, Layers.FrontTrees);
        AddSprite("tree_orange", 1090, 695, 1.1f, Layers.FrontTrees);

        AddSprite("bush", 90, 720, 1.0f, Layers.Bushes);
        AddSprite("bush", 700, 725, 0.8f, Layers.Bushes);
        AddSprite("bush", 1200, 722, 1.1f, Layers.Bushes);

        //the + 1 is for trees that overlap, so they dont share the same layer
        AddSprite("tree_orange", 420, 615, 0.6f, Layers.BackTrees);
        AddSprite("tree_green", 520, 618, 0.7f, Layers.BackTrees + 1);
        AddSprite("tree_green", 830, 616, 0.65f, Layers.BackTrees);
        AddSprite("tree_orange", 925, 618, 0.55f, Layers.BackTrees + 1);

        AddSprite("ground", 640, 720, 1.0f, Layers.Ground);
        AddSprite("hills_near", 640, 640, 1.0f, Layers.NearHills);
        AddSprite("hills_far", 640, 660, 1.0f, Layers.FarHills);

        AddSprite("cloud", 250, 210, 0.9f, Layers.Clouds);
        AddSprite("cloud", 950, 190, 1.0f, Layers.Clouds);
        AddSprite("cloud", 620, 130, 0.6f, Layers.Clouds);
        AddSprite("sun", 1060, 210, 1.0f, Layers.Sun);
        AddSprite("sky", 640, 720, 1.0f, Layers.Sky);
    }

    //x and y are where the bottom of the sprite stands
    private void AddSprite(string name, float x, float y, float scale, int sortingOrder)
    {
        Sprite sprite = new Sprite(name);
        sprite.Origin = new Vector2(0.5f, 1.0f);
        sprite.Transform.Position = new Vector2(x, y);
        sprite.Transform.Scale = new Vector2(scale, scale);
        sprite.SortingOrder = sortingOrder;
        sprites.Add(sprite);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Sprite sprite in sprites)
        {
            sprite.Draw(spriteBatch);
        }
    }
}
