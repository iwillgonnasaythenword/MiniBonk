using System.Collections.Generic;
using MiniBonk.Core;
using MiniBonk.Player;
using MiniBonk.World;
using UnityEngine;

namespace MiniBonk.Pickups
{
    public enum PickupType
    {
        XpCrystal,
        GoldCoin,
        HealPotion
    }

    public class PickupItem : MonoBehaviour
    {
        public static readonly List<PickupItem> ActivePickups = new List<PickupItem>();

        [SerializeField] private PickupType pickupType = PickupType.XpCrystal;
        [SerializeField] private int value = 2;
        [SerializeField] private float pullSpeed = 14f;

        public PickupType Type => pickupType;

        private PlayerStats _playerStats;
        private bool _isBeingPulled;
        private float _baseY;
        private float _phase;

        public void Configure(PickupType type, int amount)
        {
            pickupType = type;
            value = amount;
        }

        private void OnEnable()
        {
            if (!ActivePickups.Contains(this))
                ActivePickups.Add(this);
        }

        private void OnDisable()
        {
            ActivePickups.Remove(this);
        }

        private void Start()
        {
            _baseY = ArenaGenerator.GetHeightAt(transform.position.x, transform.position.z) + 0.45f;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _playerStats = FindFirstObjectByType<PlayerStats>();
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
                return;

            transform.Rotate(Vector3.up, 110f * Time.deltaTime, Space.World);

            if (_playerStats == null || _playerStats.IsDead)
                return;

            Vector3 targetPos = _playerStats.transform.position + Vector3.up * 0.6f;
            Vector3 diff = targetPos - transform.position;
            float dist = new Vector2(diff.x, diff.z).magnitude;

            if (!_isBeingPulled && dist <= _playerStats.PickupMagnetRadius)
                _isBeingPulled = true;

            if (_isBeingPulled)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, pullSpeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, targetPos) <= 0.65f)
                    Collect();
            }
            else
            {
                Vector3 p = transform.position;
                p.y = _baseY + Mathf.Sin(Time.time * 3.5f + _phase) * 0.1f;
                transform.position = p;
            }
        }

        private void Collect()
        {
            Color vfxColor = new Color(0.08f, 0.88f, 1f);
            int typeIndex = 0;

            switch (pickupType)
            {
                case PickupType.XpCrystal:
                    _playerStats.AddExperience(value);
                    vfxColor = new Color(0.08f, 0.88f, 1f);
                    typeIndex = 0;
                    break;
                case PickupType.GoldCoin:
                    _playerStats.AddCoins(value);
                    vfxColor = new Color(1f, 0.78f, 0.17f);
                    typeIndex = 1;
                    break;
                case PickupType.HealPotion:
                    _playerStats.Heal(value);
                    vfxColor = new Color(0.22f, 0.9f, 0.45f);
                    typeIndex = 2;
                    break;
            }

            GameEvents.RaisePickupCollected(transform.position, vfxColor, typeIndex);
            Destroy(gameObject);
        }
    }
}
