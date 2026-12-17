using MiniBonk.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MiniBonk.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 14f;
        [SerializeField] private Transform visualRoot;

        private CharacterController _cc;
        private PlayerStats _stats;
        private InputAction _moveAction;
        private InputAction _dashAction;

        private Vector3 _lastMoveDir = Vector3.forward;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private Vector3 _dashDir;
        private Vector3 _startPos;

        public Vector3 FacingDirection => _lastMoveDir;
        public bool IsDashing => _dashTimer > 0f;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _stats = GetComponent<PlayerStats>();
            _startPos = transform.position;
            SetupInputActions();
        }

        private void SetupInputActions()
        {
            _moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            _moveAction.AddBinding("<Gamepad>/leftStick");

            _dashAction = new InputAction("Dash", InputActionType.Button);
            _dashAction.AddBinding("<Keyboard>/leftShift");
            _dashAction.AddBinding("<Keyboard>/space");
            _dashAction.AddBinding("<Gamepad>/buttonSouth");
        }

        private void OnEnable()
        {
            _moveAction?.Enable();
            _dashAction?.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
            _dashAction?.Disable();
        }

        private void OnDestroy()
        {
            _moveAction?.Dispose();
            _dashAction?.Dispose();
        }

        public void ResetPositionAndMotion()
        {
            _cc.enabled = false;
            transform.position = _startPos;
            transform.rotation = Quaternion.identity;
            _cc.enabled = true;
            _dashTimer = 0f;
            _dashCooldownTimer = 0f;
            _lastMoveDir = Vector3.forward;
            _stats.IsDashInvulnerable = false;
            GameEvents.RaiseDashCooldownNormalized(1f);
        }

        private void Update()
        {
            if (_stats.IsDead || Time.timeScale <= 0f)
                return;

            PrototypeMetricsConfig m = _stats.Metrics;
            float baseSpeed = (m != null ? m.playerMoveSpeed : 6.5f) * _stats.MoveSpeedMultiplier;
            float dashSpeed = m != null ? m.dashSpeed : 16.5f;
            float dashDur = m != null ? m.dashDuration : 0.18f;
            float dashCd = m != null ? m.dashCooldown : 2.2f;
            float arenaHalf = m != null ? m.arenaHalfExtent : 20f;

            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y);
            if (inputDir.sqrMagnitude > 1f) inputDir.Normalize();
            if (inputDir.sqrMagnitude > 0.01f) _lastMoveDir = inputDir.normalized;

            if (_dashCooldownTimer > 0f)
                _dashCooldownTimer = Mathf.Max(0f, _dashCooldownTimer - Time.deltaTime);

            if (_dashAction.WasPressedThisFrame() && _dashCooldownTimer <= 0f && _dashTimer <= 0f)
            {
                _dashTimer = dashDur;
                _dashCooldownTimer = dashCd;
                _dashDir = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : _lastMoveDir;
                _stats.IsDashInvulnerable = true;
            }

            GameEvents.RaiseDashCooldownNormalized(dashCd > 0.01f ? Mathf.Clamp01(1f - _dashCooldownTimer / dashCd) : 1f);

            Vector3 horizVel = _dashTimer > 0f ? _dashDir * dashSpeed : inputDir * baseSpeed;
            if (_dashTimer > 0f)
            {
                _dashTimer -= Time.deltaTime;
                if (_dashTimer <= 0f) _stats.IsDashInvulnerable = false;
            }

            horizVel.y = _cc.isGrounded ? -1f : -12f;
            _cc.Move(horizVel * Time.deltaTime);

            Vector3 p = transform.position;
            float cx = Mathf.Clamp(p.x, -arenaHalf, arenaHalf);
            float cz = Mathf.Clamp(p.z, -arenaHalf, arenaHalf);
            if (!Mathf.Approximately(cx, p.x) || !Mathf.Approximately(cz, p.z))
            {
                _cc.enabled = false;
                transform.position = new Vector3(cx, p.y, cz);
                _cc.enabled = true;
            }

            if (_lastMoveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(_lastMoveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }

            if (visualRoot != null)
            {
                Vector3 lp = visualRoot.localPosition;
                lp.y = inputDir.sqrMagnitude > 0.05f && !IsDashing ? Mathf.Sin(Time.time * 14f) * 0.06f : 0f;
                visualRoot.localPosition = lp;
            }
        }
    }
}
