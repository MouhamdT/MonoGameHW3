using Microsoft.Xna.Framework;

namespace Assignment03;

//base class for everything in the game
public class GameObject : IUpdatable
{
    public Transform Transform { get; set; } = new Transform();

    //virtual so every child can do its own thing here
    public virtual void Start()
    {
    }

    public virtual void Update(GameTime gameTime)
    {
    }
}
