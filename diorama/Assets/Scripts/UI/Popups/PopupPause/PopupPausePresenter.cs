using Rossoforge.Popups.Popup;

namespace Rossogames.Popups.Pause
{
    public class PopupPausePresenter : PopupPresenter<PopupPauseView, PopupPausePresenter, PopupPauseData>
    {
        public PopupPausePresenter(PopupPauseView view) : base(view)
        {
        }

        public void GoToMainMenu()
        {
            Data.ReturnToMain = true;
            View.Close();
        }
    }
}
