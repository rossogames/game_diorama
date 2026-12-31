using Rossoforge.Events.Service;
using Rossoforge.Pool.Service;
using Rossoforge.Services.Locator;
using Rossogames.Progression.Service;
using System;

namespace Rossogames.Level.Service
{
    public abstract class LevelHandlerBase : IDisposable
    {
        protected readonly IEventService _eventService;
        protected readonly ILevelService _levelService;
        protected readonly IPoolService _poolService;
        protected private IProgressionService _progressionService;

        protected LevelDataService _serviceData;

        public LevelHandlerBase(LevelDataService serviceData)
        {
            _serviceData = serviceData;

            _eventService = ServiceLocator.Get<IEventService>();
            _levelService = ServiceLocator.Get<ILevelService>();
            _poolService = ServiceLocator.Get<IPoolService>();
            _progressionService = ServiceLocator.Get<IProgressionService>();
        }

        public virtual void Initialize()
        {
        }

        public virtual void Dispose()
        {
        }

#if UNITY_EDITOR
        public virtual void OnDrawGizmos()
        {
        }
#endif
    }
}
