using Rossoforge.Events.Bus;
using Rossogames.LevelObjects.Components;

namespace Rossogames.LevelObjects.Events
{
    public readonly struct LevelObjectSelectedEvent : IEvent
    {
        public readonly LevelObject LevelObject;

        public LevelObjectSelectedEvent(LevelObject levelObject)
        {
            LevelObject = levelObject;
        }
    }
}