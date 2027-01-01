using Rossoforge.Events.Bus;
using Rossogames.LevelObjects.Components;

namespace Rossogames.LevelObjects.Events
{
    public readonly struct LevelObjectTargetedEvent : IEvent
    {
        public readonly LevelObject LevelObject;

        public LevelObjectTargetedEvent(LevelObject levelObject)
        {
            LevelObject = levelObject;
        }
    }
}