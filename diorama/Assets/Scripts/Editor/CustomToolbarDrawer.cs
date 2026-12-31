using Rossoforge.Editor.Toolbar.Buttons;
using UnityEditor.Toolbars;
using UnityEngine;

namespace Rossogames.Editor
{
    public static class CustomToolbarDrawer
    {
        public static ButtonDataTool _bootAndPlayButton = Resources.Load<ButtonDataTool>("Boot&PlayButton");
        public static ButtonDataTool _editSceneButton = Resources.Load<ButtonDataTool>("EditSceneButton");

        [MainToolbarElement("Custom Toolbar/Boot & Play", defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement LoadBootAndPlayButtonToolbar()
        {
            return _bootAndPlayButton.ToolbarElement();
        }

        [MainToolbarElement("Custom Toolbar/Edit Scene", defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement EditSceneButtonToolbar()
        {
            return _editSceneButton.ToolbarElement();
        }
    }
}