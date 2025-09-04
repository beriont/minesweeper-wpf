using Microsoft.Win32;
using MineSweeperGame.Model;
using MineSweeperGame.Persistence;
using MineSweeperGame.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MineSweeperGame.View
{
    public partial class App : Application
    {
        private IMineSweeperDataAccess _dataAccess = null!;
        private IMineSweeperModel _model = null!;
        private MineSweeperViewModel _viewModel = null!;
        private MineSweeperWindow _window = null!;
        private NewGameWindow _newGameWindow = null!;
        private OpenFileDialog? _openFileDialog;
        private SaveFileDialog? _saveFileDialog;

        public App()
        {
            Startup += new StartupEventHandler(App_Startup);
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _dataAccess = new MineSweeperTextFileDataAccess();

            _model = new BasicMineSweeperModel(_dataAccess);
            _model.GameWon += new EventHandler<GameWonEventArgs>(Model_GameWon);
            _model.GameOver += new EventHandler(Model_GameOver);
            _model.NewGame();

            _viewModel = new MineSweeperViewModel(_model);
            _viewModel.LoadGame += new EventHandler(ViewModel_LoadGame);
            _viewModel.SaveGame += new EventHandler(ViewModel_SaveGame);
            _viewModel.NewGameWindowOpenExecuted += new EventHandler(ViewModel_NewGameWindowOpen);
            _viewModel.NewGameWindowCloseExecuted += new EventHandler(ViewModel_NewGameWindowCloseExecuted);

            _window = new MineSweeperWindow();
            _window.DataContext = _viewModel;
            _window.Closed += new EventHandler(MineSweeperWindow_Closed);
            _window.Show();
        }

        #region Model event handlers

        private void Model_GameWon(object? sender, GameWonEventArgs e)
        {
            switch (e.Player)
            {
                case Player.PlayerOne:
                    MessageBox.Show("Az első játékos győzött!", "Játék vége!", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    break;
                case Player.PlayerTwo:
                    MessageBox.Show("A második játékos győzött!", "Játék vége!", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    break;
            }
            _model.NewGame();
        }

        private void Model_GameOver(object? sender, EventArgs e)
        {
            MessageBox.Show("Döntetlen játék!", "Játék vége!", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            _model.NewGame();
        }

        #endregion

        #region ViewModel event handlers

        private async void ViewModel_LoadGame(object? sender, EventArgs e)
        {
            if (_openFileDialog == null)
            {
                _openFileDialog = new OpenFileDialog();
                _openFileDialog.Title = "Aknakereső - Játék betöltése";
                _openFileDialog.Filter = "Játékmentések|*.sav";
            }

            if (_openFileDialog.ShowDialog() == true)
            {
                try
                {
                    await _model.LoadGameAsync(_openFileDialog.FileName);
                }
                catch (MineSweeperDataException)
                {
                    MessageBox.Show("Hiba keletkezett a betöltés során.", "Aknakereső", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ViewModel_SaveGame(object? sender, EventArgs e)
        {
            if (_saveFileDialog == null)
            {
                _saveFileDialog = new SaveFileDialog();
                _saveFileDialog.Title = "Aknakereső - Játék mentése";
                _saveFileDialog.Filter = "Játékmentések|*.sav";
            }

            if (_saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    await _model.SaveGameAsync(_saveFileDialog.FileName);
                }
                catch (MineSweeperDataException)
                {
                    MessageBox.Show("Hiba keletkezett a mentés során.", "Aknakereső", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ViewModel_NewGameWindowOpen(object? sender, EventArgs e)
        {
            if (_newGameWindow == null)
            {
                _newGameWindow = new NewGameWindow();
                _newGameWindow.DataContext = _viewModel;
            }
            _newGameWindow.ShowDialog();
        }

        private void ViewModel_NewGameWindowCloseExecuted(object? sender, EventArgs e)
        {
            _newGameWindow.Hide();
        }

        #endregion

        #region Window event handlers

        private void MineSweeperWindow_Closed(object? sender, EventArgs e)
        {
            Shutdown();
        }

        #endregion
    }
}
