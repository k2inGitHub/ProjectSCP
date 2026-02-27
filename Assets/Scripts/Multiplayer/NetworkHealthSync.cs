using UnityEngine;
using Fusion;
using NeoCC;

namespace NeoFPS.Multiplayer
{
    /// <summary>
    /// Synchronizes NeoFPS BasicHealthManager state over the network.
    /// Also handles death detection and automatic respawn after a delay.
    /// Place on the same GameObject as the character's IHealthManager.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkHealthSync : NetworkBehaviour
    {
        [Header("Respawn")]
        [SerializeField, Tooltip("Seconds to wait after death before respawning.")]
        private float _respawnDelay = 3f;

        [Networked, OnChangedRender(nameof(OnNetHealthChanged))]
        public float NetHealth { get; set; }

        [Networked, OnChangedRender(nameof(OnNetIsAliveChanged))]
        public NetworkBool NetIsAlive { get; set; }

        private IHealthManager _healthManager;
        private INeoCharacterController _characterController;
        private bool _isLocal;
        private float _respawnTimer;
        private bool _waitingToRespawn;

        public override void Spawned()
        {
            _healthManager = GetComponent<IHealthManager>();
            _characterController = GetComponent<INeoCharacterController>();
            _isLocal = HasStateAuthority;

            if (_isLocal && _healthManager != null)
            {
                NetHealth = _healthManager.health;
                NetIsAlive = _healthManager.isAlive;
                _healthManager.onHealthChanged += OnLocalHealthChanged;
                _healthManager.onIsAliveChanged += OnLocalIsAliveChanged;
            }
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            if (_healthManager != null)
            {
                _healthManager.onHealthChanged -= OnLocalHealthChanged;
                _healthManager.onIsAliveChanged -= OnLocalIsAliveChanged;
            }
        }

        private void Update()
        {
            if (!_isLocal || !_waitingToRespawn)
                return;

            _respawnTimer -= Time.deltaTime;
            if (_respawnTimer <= 0f)
            {
                _waitingToRespawn = false;
                Respawn();
            }
        }

        private void OnLocalHealthChanged(float from, float to, bool critical, IDamageSource source)
        {
            if (_isLocal)
                NetHealth = to;
        }

        private void OnLocalIsAliveChanged(bool alive)
        {
            if (!_isLocal)
                return;

            NetIsAlive = alive;

            if (!alive)
            {
                _waitingToRespawn = true;
                _respawnTimer = _respawnDelay;
            }
        }

        private void OnNetHealthChanged()
        {
            if (!_isLocal && _healthManager != null)
                _healthManager.health = NetHealth;
        }

        private void OnNetIsAliveChanged()
        {
            if (_isLocal)
                return;

            if (_healthManager == null)
                return;

            if (!NetIsAlive && _healthManager.isAlive)
                _healthManager.health = 0f;
            else if (NetIsAlive && !_healthManager.isAlive)
                _healthManager.health = _healthManager.healthMax;
        }

        private void Respawn()
        {
            if (_healthManager == null)
                return;

            _healthManager.health = _healthManager.healthMax;

            var sp = SpawnManager.GetNextSpawnPoint(true);
            if (sp != null && _characterController != null)
            {
                _characterController.Teleport(
                    sp.spawnTransform.position,
                    sp.spawnTransform.rotation,
                    false
                );
            }
            else if (sp != null)
            {
                transform.position = sp.spawnTransform.position;
                transform.rotation = sp.spawnTransform.rotation;
            }
        }

        /// <summary>
        /// Called by NetworkDamageHandler when a remote player shoots this character.
        /// Only the StateAuthority actually applies the damage.
        /// </summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_TakeDamage(float damage, RpcInfo info = default)
        {
            if (!HasStateAuthority || _healthManager == null)
                return;

            _healthManager.AddDamage(damage);
        }

        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_TakeDamageCritical(float damage, NetworkBool critical, RpcInfo info = default)
        {
            if (!HasStateAuthority || _healthManager == null)
                return;

            _healthManager.AddDamage(damage, critical);
        }
    }
}
