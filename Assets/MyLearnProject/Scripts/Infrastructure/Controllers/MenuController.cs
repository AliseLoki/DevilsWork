using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.UI;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Controllers
{
    public class MenuController
    {
        private readonly SaveService _saveService;
        private readonly GameSession _gameSession;
        private readonly MenuUI _menuUI;
        private readonly MenuAudio _audio;
        private readonly CancellationTokenSource _cts = new();
        private readonly float _sceneLoadDelay = 0.5f;
        private Difficulty _difficulty;

        public MenuController(MenuAudio audio, MenuUI menuUI, SaveService saveService, GameSession gameSession)
        {
            _audio = audio;
            _menuUI = menuUI;
            _saveService = saveService;
            _gameSession = gameSession;

            _menuUI.DifficultySelected += OnDifficultySelected;
            _menuUI.NewGameStarted += OnNewGameStarted;
            _menuUI.GameContinued += OnGameContinued;
        }

        public void Dispose()
        {
            _menuUI.DifficultySelected -= OnDifficultySelected;
            _menuUI.NewGameStarted -= OnNewGameStarted;
            _menuUI.GameContinued -= OnGameContinued;

            _cts.Cancel();
            _cts.Dispose();
        }

        private void OnDifficultySelected(Difficulty difficulty)
        {
            _audio.StopSounds();
            _audio.PlayPressSound();

            if (_saveService.HasSave(difficulty))
            {
                _difficulty = difficulty;
                _menuUI.ShowSaveLoadPanel();
            }
            else
            {
                _gameSession.StartNewGame(difficulty);
                LoadGameScene();
            }
        }

        private void OnNewGameStarted()
        {
            if (!_saveService.DeleteSave(_difficulty))
            {
                _menuUI.ShowErrorMessage("Unable to delete save. Please try again.");
                return;
            }

            _gameSession.StartNewGame(_difficulty);
            LoadGame();
        }

        private void OnGameContinued()
        {
            SaveData data = _saveService.Load(_difficulty);

            if (data == null)
            {
                _menuUI.ShowErrorMessage("Unable to load saved game.");
                return;
            }

            _gameSession.ContinueGame(data);
            LoadGame();
        }

        private void LoadGame()
        {
            _audio.PlayNewLoadSound();
            _menuUI.SetNewLoadInteractable(false);
            LoadGameScene();
        }

        private async void LoadGameScene()
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(_sceneLoadDelay, _cts.Token);
                SceneManager.LoadScene((int)SceneID.MyGame);
            }
            catch (OperationCanceledException)
            {
                // Expected cancellation when the controller is disposed.
            }
        }
    }
}
