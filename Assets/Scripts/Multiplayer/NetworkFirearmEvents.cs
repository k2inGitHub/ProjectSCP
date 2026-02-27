using UnityEngine;
using Fusion;
using NeoFPS.ModularFirearms;

namespace NeoFPS.Multiplayer
{
    /// <summary>
    /// Synchronizes firearm shooting events so remote players can see/hear shots.
    /// Attach to the same GameObject as the NeoFPS character.
    /// Subscribes to the currently wielded ModularFirearm's onShoot event.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkFirearmEvents : NetworkBehaviour
    {
        [SerializeField, Tooltip("Audio clip for remote gunfire. If null, will try to use the firearm's AudioSource.")]
        private AudioClip _remoteShotSound;

        [SerializeField, Tooltip("Volume for remote gunfire sound.")]
        private float _remoteShotVolume = 0.8f;

        [Networked, OnChangedRender(nameof(OnFireCountChanged))]
        public int FireCount { get; set; }

        private ICharacter _character;
        private IModularFirearm _currentFirearm;
        private AudioSource _audioSource;
        private bool _isLocal;

        public override void Spawned()
        {
            _isLocal = HasStateAuthority;
            _character = GetComponent<ICharacter>();
            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null)
                _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.spatialBlend = 1f;

            if (_isLocal && _character != null && _character.quickSlots != null)
                _character.quickSlots.onSelectionChanged += OnWeaponSelectionChanged;
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            UnsubscribeFromFirearm();
            if (_character != null && _character.quickSlots != null)
                _character.quickSlots.onSelectionChanged -= OnWeaponSelectionChanged;
        }

        private void OnWeaponSelectionChanged(int index, IQuickSlotItem item)
        {
            UnsubscribeFromFirearm();

            if (item != null)
            {
                _currentFirearm = item.GetComponent<IModularFirearm>();
                if (_currentFirearm != null && _currentFirearm.shooter != null)
                    _currentFirearm.shooter.onShoot += OnLocalShoot;
            }
        }

        private void OnLocalShoot(IModularFirearm firearm)
        {
            if (_isLocal)
                FireCount++;
        }

        private void UnsubscribeFromFirearm()
        {
            if (_currentFirearm != null && _currentFirearm.shooter != null)
                _currentFirearm.shooter.onShoot -= OnLocalShoot;
            _currentFirearm = null;
        }

        private void OnFireCountChanged()
        {
            if (_isLocal)
                return;

            if (_audioSource != null && _remoteShotSound != null)
                _audioSource.PlayOneShot(_remoteShotSound, _remoteShotVolume);
        }
    }
}
