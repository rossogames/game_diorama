using Rossoforge.Events.Service;
using Rossoforge.Pool.Service;
using Rossoforge.Services.Locator;
using Rossoforge.Services.Service;
using Rossogames.Level.DataContext;
using Rossogames.Level.Events;
using UnityEngine;

namespace Rossogames.Level.Service
{
    public class LevelService : ILevelService, IInitializable
    {
        private IEventService _eventService;
        private IPoolService _poolService;

        private LevelHandlerGrid _levelHandlerGrid;
        private LevelHandlerTiles _levelHandlerTiles;

        public LevelDataService _dataService { get; private set; }

        public LevelService(LevelDataService dataService)
        {
            _dataService = dataService;
        }
        public void Initialize()
        {
            _eventService = ServiceLocator.Get<IEventService>();
            _poolService = ServiceLocator.Get<IPoolService>();
        }

        // -- LEVEL --
        public void LoadLevel(LevelRootsDataContext levelRoots)
        {
            _levelHandlerGrid = new LevelHandlerGrid(_dataService, levelRoots.Grid);
            _levelHandlerTiles = new LevelHandlerTiles(_dataService, levelRoots.Tiles);

            _levelHandlerGrid.Initialize();
            _levelHandlerTiles.Initialize();

            _eventService.Raise(new LevelLoadedEvent(_dataService.LevelDataAsset));
        }
        public async Awaitable UnloadLevel()
        {
            _levelHandlerGrid?.Dispose();
            _levelHandlerTiles?.Dispose();

            _poolService.ForceReturnAll();
            await Awaitable.NextFrameAsync();
        }


#if UNITY_EDITOR
        public void OnDrawGizmos()
        {
            _levelHandlerGrid.OnDrawGizmos();
            _levelHandlerTiles.OnDrawGizmos();  
        }
#endif
    }
}