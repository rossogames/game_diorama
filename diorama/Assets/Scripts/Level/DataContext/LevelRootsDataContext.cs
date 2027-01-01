using Sirenix.OdinInspector;
using System;
using UnityEngine;

namespace Rossogames.Level.DataContext
{
    [Serializable]
    public class LevelRootsDataContext
    {
        [field: SerializeField, BoxGroup("World")]
        public Transform Grid { get; private set; }

        [field: SerializeField, BoxGroup("World")]
        public Transform Tiles { get; private set; }
    }
}
