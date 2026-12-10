using System;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using CustomPillows.Configuration.UI;
using Zenject;

namespace CustomPillows
{
    internal class MenuButtonManager : IInitializable, IDisposable
    {
        private readonly MenuButtons _menuButtons;
        private readonly MenuButton _menuButton;
        private readonly MainFlowCoordinator _mainFlowCoordinator;
        private readonly PillowFlowCoordinator _pillowFlowCoordinator;

        private MenuButtonManager(MenuButtons menuButtons, MainFlowCoordinator mainFlowCoordinator, PillowFlowCoordinator pillowFlowCoordinator)
        {
            _menuButtons = menuButtons;
            _mainFlowCoordinator = mainFlowCoordinator;
            _pillowFlowCoordinator = pillowFlowCoordinator;
            _menuButton = new MenuButton("Custom Pillows", "Weebify your play space", ShowPillowFlowCoordinator);
        }

        public void Initialize()
        {
            _menuButtons.RegisterButton(_menuButton);
        }

        public void Dispose()
        {
            _menuButtons.UnregisterButton(_menuButton);
        }

        private void ShowPillowFlowCoordinator()
        {
            _mainFlowCoordinator.PresentFlowCoordinator(_pillowFlowCoordinator);
        }
    }
}