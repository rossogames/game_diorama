using Rossoforge.Events.Bus;
using Rossogames.LevelObjects.Components;

namespace Rossogames.LevelObjects.Events
{
    public readonly struct LevelObjectClickedEvent : IEvent
    {
        public readonly LevelObject LevelObject;

        public LevelObjectClickedEvent(LevelObject levelObject)
        {
            LevelObject = levelObject;
        }
    }
}