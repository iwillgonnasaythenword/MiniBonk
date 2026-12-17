using System.Collections.Generic;
using MiniBonk.Core;
using MiniBonk.Pickups;
using MiniBonk.Player;
using UnityEngine;

namespace MiniBonk.World
{
    public class TreasureChest : MonoBehaviour
    {
        public static readonly List<TreasureChest> ActiveChests = new List<TreasureChest>();

        [SerializeField] private int coinCost = 5;
        [SerializeField] private int xpCrystalCount = 6;
        [SerializeField] private int xpPerCrystal = 3;
        [SerializeField] private float openRadius = 2.6f;
        [SerializeField] private GameObject xpCrystalPrefab;
        [SerializeField] private Transform lidTransform;

        public bool IsOpened { get; private set; }
        public int CoinCost => coinCost;

        private PlayerStats _playerStats;
        private TextMesh _costLabel;
        private Camera _mainCam;

        public void Configure(int cost, GameObject xpPrefab, int crystalCount = 6)
        {
            coinCost = cost;
            xpCrystalPrefab = xpPrefab;
            xpCrystalCount = crystalCount;
            if (_costLabel != null) _costLabel.text = $"{coinCost}G";
        }

        private void OnEnable()
        {
            if (!ActiveChests.Contains(this))
                ActiveChests.Add(this);
        }

        private void OnDisable()
        {
            ActiveChests.Remove(this);
        }

        private void Start()
        {
            _playerStats = FindFirstObjectByType<PlayerStats>();
            _mainCam = Camera.main;
            CreateCostLabel();
        }

        private void CreateCostLabel()
        {
            GameObject labelGo = new GameObject("CostLabel");
            labelGo.transform.SetParent(transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            _costLabel = labelGo.AddComponent<TextMesh>();
            _costLabel.text = $"{coinCost}G";
            _costLabel.fontSize = 40;
            _costLabel.characterSize = 0.11f;
            _costLabel.anchor = TextAnchor.MiddleCenter;
            _costLabel.alignment = TextAlignment.Center;
            _costLabel.fontStyle = FontStyle.Bold;
            _costLabel.color = new Color(1f, 0.82f, 0.2f);
        }

        private void Update()
        {
            if (_mainCam == null) _mainCam = Camera.main;
            if (_costLabel != null && !IsOpened)
            {
                if (_mainCam != null)
                    _costLabel.transform.rotation = _mainCam.transform.rotation;

                bool canAfford = _playerStats != null && _playerStats.Coins >= coinCost;
                _costLabel.color = canAfford ? new Color(0.25f, 1f, 0.45f) : new Color(1f, 0.82f, 0.2f);
                _costLabel.transform.localPosition = new Vector3(0f, 1.55f + Mathf.Sin(Time.time * 3.2f) * 0.08f, 0f);
            }

            if (IsOpened || Time.timeScale <= 0f || _playerStats == null || _playerStats.IsDead)
                return;

            Vector3 diff = _playerStats.transform.position - transform.position;
            float horizDist = new Vector2(diff.x, diff.z).magnitude;

            if (horizDist <= openRadius && _playerStats.Coins >= coinCost)
            {
                OpenChest();
            }
        }

        private void OpenChest()
        {
            if (IsOpened) return;
            IsOpened = true;

            if (!_playerStats.TrySpendCoins(coinCost))
            {
                IsOpened = false;
                return;
            }

            if (_costLabel != null)
                _costLabel.gameObject.SetActive(false);

            if (lidTransform != null)
                lidTransform.localRotation = Quaternion.Euler(-75f, 0f, 0f);

            GameEvents.RaisePickupCollected(transform.position + Vector3.up * 0.8f, new Color(1f, 0.78f, 0.17f), 1);

            if (xpCrystalPrefab != null)
            {
                for (int i = 0; i < xpCrystalCount; i++)
                {
                    float angle = (Mathf.PI * 2f / xpCrystalCount) * i + Random.Range(-0.25f, 0.25f);
                    float dist = Random.Range(1.0f, 2.2f);
                    Vector3 spawnPos = transform.position + new Vector3(Mathf.Cos(angle) * dist, 0f, Mathf.Sin(angle) * dist);
                    spawnPos.y = ArenaGenerator.GetHeightAt(spawnPos.x, spawnPos.z) + 0.5f;

                    var go = Instantiate(xpCrystalPrefab, spawnPos, Quaternion.identity);
                    var item = go.GetComponent<PickupItem>();
                    item?.Configure(PickupType.XpCrystal, xpPerCrystal);
                }
            }

            Destroy(gameObject, 1.8f);
        }
    }
}
