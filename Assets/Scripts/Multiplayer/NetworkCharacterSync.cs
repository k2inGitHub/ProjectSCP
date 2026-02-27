using UnityEngine;
using Fusion;
using NeoFPS;
using NeoCC;

namespace NeoFPS.Multiplayer
{
    /// <summary>
    /// Attach to the networked player prefab alongside the NeoFPS character components.
    /// Handles local/remote component toggling and position/rotation synchronization.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkCharacterSync : NetworkBehaviour
    {
        [Header("Interpolation")]
        [SerializeField, Tooltip("Smoothing speed for remote player position interpolation.")]
        private float _positionLerpSpeed = 16f;

        [SerializeField, Tooltip("Smoothing speed for remote player rotation interpolation.")]
        private float _rotationLerpSpeed = 16f;

        [Networked] public Vector3 NetPosition { get; set; }
        [Networked] public Quaternion NetRotation { get; set; }
        [Networked] public float NetAimPitch { get; set; }

        private ICharacter _character;
        private IAimController _aimController;
        private Transform _cachedTransform;
        private bool _isLocal;

        public override void Spawned()
        {
            _cachedTransform = transform;
            _character = GetComponent<ICharacter>();
            _aimController = GetComponent<IAimController>();
            _isLocal = HasStateAuthority;

            if (_isLocal)
                SetupLocalPlayer();
            else
                SetupRemotePlayer();
        }

        private void SetupLocalPlayer()
        {
            EnableNeoFPSInput(true);

            if (_character != null && _character.fpCamera != null)
                _character.fpCamera.LookThrough(true);

            NetPosition = _cachedTransform.position;
            NetRotation = _cachedTransform.rotation;
        }

        private void SetupRemotePlayer()
        {
            EnableNeoFPSInput(false);

            if (_character != null && _character.fpCamera != null)
                _character.fpCamera.LookThrough(false);

            DisableLocalOnlySystems();
        }

        private void EnableNeoFPSInput(bool enable)
        {
            foreach (var input in GetComponents<FpsInput>())
                input.enabled = enable;

            var motionController = GetComponent<NeoFPS.CharacterMotion.MotionController>();
            if (motionController != null)
                motionController.enabled = enable;

            var neoCC = GetComponent<NeoCharacterController>();
            if (neoCC != null)
                neoCC.enabled = enable;

            var aimCtrl = GetComponent<AimController>();
            if (aimCtrl != null)
                aimCtrl.enabled = enable;
        }

        private void DisableLocalOnlySystems()
        {
            var audioListener = GetComponentInChildren<AudioListener>(true);
            if (audioListener != null)
                audioListener.enabled = false;

            foreach (var cam in GetComponentsInChildren<Camera>(true))
                cam.enabled = false;
        }

        public override void FixedUpdateNetwork()
        {
            if (_isLocal)
            {
                NetPosition = _cachedTransform.position;
                NetRotation = _cachedTransform.rotation;
                if (_aimController != null)
                    NetAimPitch = _aimController.pitch;
            }
        }

        private void Update()
        {
            if (_isLocal)
                return;

            float dt = Time.deltaTime;
            _cachedTransform.position = Vector3.Lerp(
                _cachedTransform.position, NetPosition, dt * _positionLerpSpeed);
            _cachedTransform.rotation = Quaternion.Slerp(
                _cachedTransform.rotation, NetRotation, dt * _rotationLerpSpeed);
        }
    }
}
