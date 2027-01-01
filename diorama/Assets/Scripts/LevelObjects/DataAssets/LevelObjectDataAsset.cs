using Rossoforge.Pool.DataConfig;
using UnityEngine;

namespace Rossogames.LevelObjects.DataAssets
{
    public abstract class LevelObjectDataAsset : ScriptableObject
    {
        [field: SerializeField]
        public IPooledGameobjectDataConfig AssetReference { get; private set; }
    }
}
