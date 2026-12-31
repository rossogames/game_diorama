using UnityEngine;

namespace Rossogames.Level.Service
{
    public class LevelHandlerGrid : LevelHandlerBase
    {
        private Transform _root;

        public LevelHandlerGrid(LevelDataService serviceData, Transform root) : base(serviceData)
        {
            _root = root;
        }
    }
}
