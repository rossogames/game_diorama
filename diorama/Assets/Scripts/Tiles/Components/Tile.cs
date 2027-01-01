using Rossogames.LevelObjects.Components;
using Rossogames.Tiles.DataBehaviour;

namespace Rossogames.Tiles.Components
{
    public abstract class Tile : LevelObject
    {
        public TileDataBehaviour DataBehaviour { get; private set; }

        public virtual void Initialize(TileDataBehaviour dataBehaviour)
        {
            DataBehaviour = dataBehaviour;
        }
    }
}
