using Rossogames.LevelObjects.DataAssets;
using Rossogames.Tiles.DataBehaviour;
using UnityEngine;

namespace Rossogames.Tiles.DataAssets
{
    [CreateAssetMenu(fileName = nameof(TileDataAsset), menuName = "Rossogames/Data Assets/Tile")]
    public class TileDataAsset : LevelObjectDataAsset
    {
        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public TileDataBehaviour DataBehaviour { get; private set; }
    }
}
