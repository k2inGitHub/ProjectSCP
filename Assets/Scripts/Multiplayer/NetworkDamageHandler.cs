using UnityEngine;
using Fusion;

namespace NeoFPS.Multiplayer
{
    /// <summary>
    /// Replaces BasicDamageHandler on networked characters.
    /// When a remote player's raycast hits this collider, damage is routed via RPC
    /// to the StateAuthority instead of being applied locally.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class NetworkDamageHandler : MonoBehaviour, IDamageHandler, IHasHealthManager
    {
        [SerializeField, Tooltip("Damage multiplier (e.g. 2x for headshots).")]
        private float _multiplier = 1f;

        [SerializeField, Tooltip("Does damage count as critical hit.")]
        private bool _critical;

        private NetworkHealthSync _networkHealth;
        private IHealthManager _healthManager;

        public IHealthManager healthManager => _healthManager;

        public Transform healthTransform { get; private set; }

        private DamageFilter _inDamageFilter = DamageFilter.AllDamageAllTeams;
        public DamageFilter inDamageFilter
        {
            get => _inDamageFilter;
            set => _inDamageFilter = value;
        }

        private void Awake()
        {
            _networkHealth = GetComponentInParent<NetworkHealthSync>();
            _healthManager = GetComponentInParent<IHealthManager>();
            healthTransform = _healthManager != null ? _healthManager.transform : transform;
        }

        private DamageResult ApplyNetworkDamage(float rawDamage, IDamageSource source)
        {
            if (source != null && !source.outDamageFilter.CollidesWith(_inDamageFilter, FpsGameMode.friendlyFire))
                return DamageResult.Blocked;

            float damage = rawDamage * _multiplier;
            if (damage <= 0f)
                return DamageResult.Ignored;

            if (_networkHealth != null)
            {
                if (_networkHealth.HasStateAuthority)
                {
                    _healthManager?.AddDamage(damage, _critical, source);
                }
                else
                {
                    if (_critical)
                        _networkHealth.RPC_TakeDamageCritical(damage, true);
                    else
                        _networkHealth.RPC_TakeDamage(damage);
                }

                if (source != null && source.controller != null && source.controller.currentCharacter != null)
                    source.controller.currentCharacter.ReportTargetHit(_critical);

                return _critical ? DamageResult.Critical : DamageResult.Standard;
            }

            if (_healthManager != null)
            {
                _healthManager.AddDamage(damage, _critical, source);
                return _critical ? DamageResult.Critical : DamageResult.Standard;
            }

            return DamageResult.Ignored;
        }

        public DamageResult AddDamage(float damage)
        {
            return ApplyNetworkDamage(damage, null);
        }

        public DamageResult AddDamage(float damage, IDamageSource source)
        {
            return ApplyNetworkDamage(damage, source);
        }

        public DamageResult AddDamage(float damage, RaycastHit hit)
        {
            return ApplyNetworkDamage(damage, null);
        }

        public DamageResult AddDamage(float damage, RaycastHit hit, IDamageSource source)
        {
            return ApplyNetworkDamage(damage, source);
        }
    }
}
