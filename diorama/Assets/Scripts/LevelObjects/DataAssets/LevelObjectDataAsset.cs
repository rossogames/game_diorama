using Rossoforge.Pool.DataConfig;
using UnityEngine;

namespace Rossogames.LevelObjects.DataAssets
{
    public abstract class LevelObjectDataAsset : ScriptableObject
    {
        [field: SerializeField]
        public PooledGameobjectDataConfig AssetReference { get; private set; }
    }
}
