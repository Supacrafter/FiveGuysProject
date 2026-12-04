using System;
using System.Collections.Generic;
using FiveGuysProject.Audio;
using FiveGuysProject.GameState.Manager;
using FiveGuysProject.MapComponents.Switch;
using FiveGuysProject.MapComponents.ToggleWall;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FiveGuysProject.MapComponents
{
    public enum RGBColor
    {
        Red,
        Blue,
        Green,
    }

    [DefaultExecutionOrder(-100)]
    public sealed class RGBSwitchManager : MonoBehaviour
    {
        [Serializable]
        private struct SceneStartingColor
        {
            public int buildIndex;
            public RGBColor color;
        }

        public static RGBSwitchManager Instance { get; private set; }

        private readonly Dictionary<RGBColor, List<RGBSwitch>> _switchesByColor = new();
        private readonly Dictionary<RGBColor, List<RGBWall>> _wallsByColor = new();

        [SerializeField]
        private RGBColor _startingColor = RGBColor.Red;

        [SerializeField]
        private List<SceneStartingColor> _sceneStartingColors = new();

        private RGBColor _currentStartingColor;
        private RGBColor? _activeColor;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _currentStartingColor = _startingColor;
            _activeColor = null;

            foreach (RGBColor color in Enum.GetValues(typeof(RGBColor)))
            {
                _switchesByColor[color] = new List<RGBSwitch>();
                _wallsByColor[color] = new List<RGBWall>();
            }

        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLevelReset += ResetSwitchSystem;
                GameManager.Instance.OnSceneExit += ResetForScene;
                GameManager.Instance.OnSceneEnter += HandleSceneEntered;
            }

            HandleSceneEntered();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnLevelReset -= ResetSwitchSystem;
                    GameManager.Instance.OnSceneExit -= ResetForScene;
                    GameManager.Instance.OnSceneEnter -= HandleSceneEntered;
                }

                Instance = null;
            }
        }

        private void ResetSwitchSystem()
        {
            foreach (RGBColor color in Enum.GetValues(typeof(RGBColor)))
            {
                List<RGBSwitch> switches = _switchesByColor[color];

                for (int i = 0; i < switches.Count; i++)
                {
                    switches[i].SetPowered(false);
                }
            }

            _activeColor = null;
            ApplyVisibility();

            foreach (RGBColor color in Enum.GetValues(typeof(RGBColor)))
            {
                RefreshWalls(color);
            }
        }

        private void ResetForScene(int buildIndex)
        {
            _currentStartingColor = _startingColor;

            for (int i = 0; i < _sceneStartingColors.Count; i++)
            {
                if (_sceneStartingColors[i].buildIndex == buildIndex)
                {
                    _currentStartingColor = _sceneStartingColors[i].color;
                    break;
                }
            }

            ResetSwitchSystem();
        }

        private void HandleSceneEntered()
        {
            ResetForScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void RegisterSwitch(RGBSwitch rgbSwitch)
        {
            List<RGBSwitch> switches = _switchesByColor[rgbSwitch.Color];

            if (!switches.Contains(rgbSwitch))
            {
                switches.Add(rgbSwitch);
                rgbSwitch.OnSwitchHit += HandleSwitchHit;
            }

            ApplyVisibility();
            RefreshWalls(rgbSwitch.Color);
        }

        public void UnregisterSwitch(RGBSwitch rgbSwitch)
        {
            if (!_switchesByColor.TryGetValue(rgbSwitch.Color, out List<RGBSwitch> switches))
            {
                return;
            }

            rgbSwitch.OnSwitchHit -= HandleSwitchHit;
            switches.Remove(rgbSwitch);

            RefreshWalls(rgbSwitch.Color);
        }

        public void RegisterWall(RGBWall wall)
        {
            List<RGBWall> walls = _wallsByColor[wall.Color];

            if (!walls.Contains(wall))
            {
                walls.Add(wall);
            }

            wall.SetColorActive(_activeColor.HasValue && _activeColor.Value == wall.Color);
            RefreshWalls(wall.Color);
        }

        public void UnregisterWall(RGBWall wall)
        {
            if (_wallsByColor.TryGetValue(wall.Color, out List<RGBWall> walls))
            {
                walls.Remove(wall);
            }
        }

        private void HandleSwitchHit(RGBSwitch activatedSwitch, bool isPowered)
        {
            if (!isPowered)
            {
                RefreshWalls(activatedSwitch.Color);
                return;
            }

            AudioEvents.RequestSound(AudioCue.SwitchActivated);

            List<RGBSwitch> switches = _switchesByColor[activatedSwitch.Color];

            // Only one switch of a color may remain powered.
            for (int i = 0; i < switches.Count; i++)
            {
                RGBSwitch otherSwitch = switches[i];

                if (otherSwitch != activatedSwitch && otherSwitch.SwitchPowered)
                {
                    otherSwitch.SetPowered(false);
                }
            }

            if (_activeColor.HasValue && _activeColor.Value != activatedSwitch.Color)
            {
                List<RGBSwitch> previousColorSwitches = _switchesByColor[_activeColor.Value];

                for (int i = 0; i < previousColorSwitches.Count; i++)
                {
                    if (previousColorSwitches[i].SwitchPowered)
                    {
                        previousColorSwitches[i].SetPowered(false);
                    }
                }
            }

            _activeColor = activatedSwitch.Color;
            ApplyVisibility();
            RefreshWalls(activatedSwitch.Color);
        }

        public IReadOnlyList<RGBSwitch> GetSwitchesForColor(RGBColor color)
        {
            return _switchesByColor[color];
        }

        private void ApplyVisibility()
        {
            foreach (RGBColor color in Enum.GetValues(typeof(RGBColor)))
            {
                bool colorIsActive = _activeColor.HasValue && _activeColor.Value == color;

                List<RGBSwitch> switches = _switchesByColor[color];
                for (int i = 0; i < switches.Count; i++)
                {
                    bool switchIsVisible = !colorIsActive;
                    switches[i].SetVisible(switchIsVisible);
                }

                List<RGBWall> walls = _wallsByColor[color];
                for (int i = 0; i < walls.Count; i++)
                {
                    walls[i].SetColorActive(colorIsActive);
                }
            }
        }

        private void RefreshWalls(RGBColor color)
        {
            List<RGBSwitch> switches = _switchesByColor[color];

            for (int i = 0; i < _wallsByColor[color].Count; i++)
            {
                _wallsByColor[color][i].Refresh(switches);
            }
        }

    }
}
