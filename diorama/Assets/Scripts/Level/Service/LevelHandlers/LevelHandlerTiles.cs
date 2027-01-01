using UnityEngine;

namespace Rossogames.Level.Service
{
    public class LevelHandlerTiles : LevelHandlerBase
    {
        private Transform _root;

        public LevelHandlerTiles(LevelDataService serviceData, Transform root) : base(serviceData)
        {
            _root = root;
        }
    }
}
