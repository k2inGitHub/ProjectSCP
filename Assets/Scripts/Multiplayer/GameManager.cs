using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Fusion;
using Fusion.Sockets;

namespace NeoFPS.Multiplayer
{
    public class GameManager : MonoBehaviour, INetworkRunnerCallbacks
    {
        [Header("Network")]
        [SerializeField, Tooltip("The NetworkRunner prefab to instantiate. If null, one will be created at runtime.")]
        private NetworkRunner _runnerPrefab;

        [SerializeField, Tooltip("The networked player character prefab to spawn for each player.")]
        private NetworkPrefabRef _playerPrefab;

        [SerializeField, Tooltip("Scene build index to load as the game scene.")]
        private int _gameSceneIndex = 1;

        private NetworkRunner _runner;
        private string _roomName = "TestRoom";
        private bool _connecting;
        private string _statusMessage = "";
        private readonly Dictionary<PlayerRef, NetworkObject> _spawnedPlayers = new();

        public static GameManager Instance { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public async void StartSharedSession()
        {
            if (_connecting || (_runner != null && _runner.IsRunning))
                return;

            _connecting = true;
            _statusMessage = "Connecting...";

            if (_runner == null)
            {
                var go = _runnerPrefab != null
                    ? Instantiate(_runnerPrefab.gameObject)
                    : new GameObject("NetworkRunner");

                _runner = go.GetComponent<NetworkRunner>();
                if (_runner == null)
                    _runner = go.AddComponent<NetworkRunner>();

                DontDestroyOnLoad(go);
            }

            _runner.ProvideInput = true;
            _runner.AddCallbacks(this);

            var sceneManager = _runner.GetComponent<NetworkSceneManagerDefault>();
            if (sceneManager == null)
                sceneManager = _runner.gameObject.AddComponent<NetworkSceneManagerDefault>();

            var result = await _runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Shared,
                SessionName = _roomName,
                Scene = SceneRef.FromIndex(_gameSceneIndex),
                SceneManager = sceneManager
            });

            if (result.Ok)
            {
                _statusMessage = $"Connected to room: {_roomName}";
            }
            else
            {
                _statusMessage = $"Failed: {result.ShutdownReason}";
                Debug.LogError($"Fusion StartGame failed: {result.ShutdownReason}");
            }

            _connecting = false;
        }

        public void Disconnect()
        {
            if (_runner != null && _runner.IsRunning)
            {
                _runner.Shutdown();
                _statusMessage = "Disconnected";
            }
        }

        #region INetworkRunnerCallbacks

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            if (runner.LocalPlayer == player)
            {
                var spawnPoint = GetSpawnPosition();
                var no = runner.Spawn(_playerPrefab, spawnPoint.position, spawnPoint.rotation, player);
                if (no != null)
                    _spawnedPlayers[player] = no;
            }
        }

        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            if (_spawnedPlayers.TryGetValue(player, out var no))
            {
                runner.Despawn(no);
                _spawnedPlayers.Remove(player);
            }
        }

        private (Vector3 position, Quaternion rotation) GetSpawnPosition()
        {
            var sp = SpawnManager.GetNextSpawnPoint(true);
            if (sp != null)
                return (sp.spawnTransform.position, sp.spawnTransform.rotation);

            return (Vector3.up * 2f, Quaternion.identity);
        }

        public void OnInput(NetworkRunner runner, NetworkInput input) { }
        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            _spawnedPlayers.Clear();
            _statusMessage = $"Shutdown: {shutdownReason}";
        }
        public void OnConnectedToServer(NetworkRunner runner) { }
        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
        public void OnSceneLoadDone(NetworkRunner runner) { }
        public void OnSceneLoadStart(NetworkRunner runner) { }
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

        #endregion

        #region IMGUI

        private void OnGUI()
        {
            if (_runner != null && _runner.IsRunning)
            {
                GUILayout.BeginArea(new Rect(10, 10, 300, 130));
                GUILayout.Label($"Room: {_roomName}  |  Players: {_runner.ActivePlayers.Count()}");
                GUILayout.Label(_statusMessage);
                if (GUILayout.Button("Disconnect"))
                    Disconnect();
                GUILayout.EndArea();
                return;
            }

            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label("NeoFPS + Fusion 2 MVP");
            GUILayout.Label(_statusMessage);
            GUILayout.Space(10);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Room:", GUILayout.Width(50));
            _roomName = GUILayout.TextField(_roomName, GUILayout.Width(200));
            GUILayout.EndHorizontal();

            GUI.enabled = !_connecting;
            if (GUILayout.Button("Join / Create Room"))
                StartSharedSession();
            GUI.enabled = true;

            GUILayout.EndArea();
        }

        #endregion
    }
}
