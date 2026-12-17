using MiniBonk.Core;
using UnityEngine;

namespace MiniBonk.CameraSystem
{
    public class TopDownCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 16.5f, -11.5f);
        [SerializeField] private float smoothSpeed = 8.5f;
        [SerializeField] private float pitchAngle = 54f;

        private float _shakeIntensity;
        private Vector3 _baseEuler;

        public void SetTarget(Transform t)
        {
            target = t;
        }

        private void Awake()
        {
            _baseEuler = new Vector3(pitchAngle, 0f, 0f);
            transform.rotation = Quaternion.Euler(_baseEuler);
        }

        private void OnEnable()
        {
            GameEvents.OnCameraShakeRequested += HandleShake;
        }

        private void OnDisable()
        {
            GameEvents.OnCameraShakeRequested -= HandleShake;
        }

        private void HandleShake(float intensity)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desired = target.position + offset;
            Vector3 smoothed = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime));

            if (_shakeIntensity > 0.001f)
            {
                Vector3 shakeOffset = Random.insideUnitSphere * _shakeIntensity;
                shakeOffset.y *= 0.4f;
                smoothed += shakeOffset;
                _shakeIntensity = Mathf.Lerp(_shakeIntensity, 0f, 10f * Time.unscaledDeltaTime);
            }

            transform.position = smoothed;
            transform.rotation = Quaternion.Euler(_baseEuler);
        }
    }
}
