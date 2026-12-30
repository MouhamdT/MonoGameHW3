using Microsoft.Xna.Framework;

namespace Assignment03;

//anything that needs to run every frame
public interface IUpdatable
{
    void Start();
    void Update(GameTime gameTime);
}
