using MiniBonk.Core;
using UnityEngine;

namespace MiniBonk.Audio
{
    public class SimpleAudioManager : MonoBehaviour
    {
        public static SimpleAudioManager Instance { get; private set; }
        private const string PrefMuted = "MiniBonk_Muted";

        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.4f;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.08f;

        public bool IsMuted { get; private set; }

        private AudioSource _sfxSource;
        private AudioSource _musicSource;

        private AudioClip _slashClip;
        private AudioClip _hitClip;
        private AudioClip _xpClip;
        private AudioClip _coinClip;
        private AudioClip _healClip;
        private AudioClip _hurtClip;
        private AudioClip _levelUpClip;
        private AudioClip _bossSpawnClip;
        private AudioClip _bossSlamClip;
        private AudioClip _victoryClip;
        private AudioClip _gameOverClip;
        private AudioClip _musicLoop;

        private void Awake()
        {
            Instance = this;
            IsMuted = PlayerPrefs.GetInt(PrefMuted, 0) == 1;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.volume = sfxVolume;
            _sfxSource.mute = IsMuted;

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.volume = musicVolume;
            _musicSource.mute = IsMuted;

            GenerateClips();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public bool ToggleMute()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(PrefMuted, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            if (_sfxSource != null) _sfxSource.mute = IsMuted;
            if (_musicSource != null) _musicSource.mute = IsMuted;
            return IsMuted;
        }

        private void OnEnable()
        {
            GameEvents.OnSwordSlash += PlaySlash;
            GameEvents.OnEnemyHitVfx += HandleHit;
            GameEvents.OnPickupCollected += HandlePickup;
            GameEvents.OnPlayerDamaged += PlayHurt;
            GameEvents.OnLevelUpChoicesReady += HandleLevelUp;
            GameEvents.OnBossSpawned += HandleBossSpawn;
            GameEvents.OnBossAoESlam += HandleBossSlam;
            GameEvents.OnGameStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnSwordSlash -= PlaySlash;
            GameEvents.OnEnemyHitVfx -= HandleHit;
            GameEvents.OnPickupCollected -= HandlePickup;
            GameEvents.OnPlayerDamaged -= PlayHurt;
            GameEvents.OnLevelUpChoicesReady -= HandleLevelUp;
            GameEvents.OnBossSpawned -= HandleBossSpawn;
            GameEvents.OnBossAoESlam -= HandleBossSlam;
            GameEvents.OnGameStateChanged -= HandleStateChanged;
        }

        private void GenerateClips()
        {
            _slashClip = CreateSweepClip("Slash", 0.09f, 520f, 180f, 0.35f, false);
            _hitClip = CreateSweepClip("Hit", 0.06f, 240f, 95f, 0.45f, true);
            _xpClip = CreateToneClip("XP", 0.08f, 660f, 980f, 0.28f);
            _coinClip = CreateToneClip("Coin", 0.11f, 880f, 1320f, 0.32f);
            _healClip = CreateToneClip("Heal", 0.16f, 523f, 784f, 0.34f);
            _hurtClip = CreateSweepClip("Hurt", 0.14f, 190f, 70f, 0.5f, true);
            _levelUpClip = CreateChordArp("LevelUp", new[] { 523f, 659f, 784f, 1046f }, 0.075f, 0.35f);
            _bossSpawnClip = CreateSweepClip("BossSpawn", 0.45f, 150f, 55f, 0.55f, true);
            _bossSlamClip = CreateSweepClip("BossSlam", 0.28f, 120f, 40f, 0.65f, true);
            _victoryClip = CreateChordArp("Victory", new[] { 523f, 659f, 784f, 1046f, 1318f }, 0.10f, 0.40f);
            _gameOverClip = CreateChordArp("GameOver", new[] { 392f, 349f, 311f, 261f }, 0.14f, 0.38f);
            _musicLoop = CreateRhythmLoop("BgLoop", 1.6f);
        }

        private void PlayOneShot(AudioClip clip, float scale = 1f)
        {
            if (_sfxSource != null && clip != null && !IsMuted)
                _sfxSource.PlayOneShot(clip, sfxVolume * scale);
        }

        private void PlaySlash() => PlayOneShot(_slashClip, 0.7f);
        private void HandleHit(Vector3 _, Color __) => PlayOneShot(_hitClip, 0.65f);
        private void PlayHurt() => PlayOneShot(_hurtClip, 0.95f);
        private void HandleLevelUp(System.Collections.Generic.IReadOnlyList<UpgradeOption> _) => PlayOneShot(_levelUpClip, 0.9f);
        private void HandleBossSpawn(string _, float __, float ___) => PlayOneShot(_bossSpawnClip, 1f);
        private void HandleBossSlam(Vector3 _, float __) => PlayOneShot(_bossSlamClip, 1f);

        private void HandlePickup(Vector3 _, Color __, int typeIndex)
        {
            switch (typeIndex)
            {
                case 0: PlayOneShot(_xpClip, 0.7f); break;
                case 1: PlayOneShot(_coinClip, 0.75f); break;
                case 2: PlayOneShot(_healClip, 0.85f); break;
            }
        }

        private void HandleStateChanged(GameFlowStateId state)
        {
            if (state == GameFlowStateId.Playing)
            {
                if (_musicSource != null && _musicLoop != null && !_musicSource.isPlaying)
                {
                    _musicSource.clip = _musicLoop;
                    _musicSource.volume = musicVolume;
                    _musicSource.Play();
                }
            }
            else
            {
                if (_musicSource != null && (state == GameFlowStateId.MainMenu || state == GameFlowStateId.Victory || state == GameFlowStateId.GameOver))
                    _musicSource.Stop();

                if (state == GameFlowStateId.Victory) PlayOneShot(_victoryClip, 1f);
                else if (state == GameFlowStateId.GameOver) PlayOneShot(_gameOverClip, 0.95f);
            }
        }

        private static AudioClip CreateSweepClip(string name, float duration, float startHz, float endHz, float amp, bool addNoise)
        {
            int sr = 22050;
            int len = Mathf.Max(1, Mathf.FloorToInt(sr * duration));
            float[] data = new float[len];
            float phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = 1f - t;
                float freq = Mathf.Lerp(startHz, endHz, t);
                phase += (2f * Mathf.PI * freq) / sr;
                float wave = Mathf.Sin(phase);
                if (addNoise) wave = wave * 0.65f + (Random.value * 2f - 1f) * 0.35f;
                data[i] = wave * env * amp;
            }
            AudioClip clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateToneClip(string name, float duration, float f1, float f2, float amp)
        {
            int sr = 22050;
            int len = Mathf.Max(1, Mathf.FloorToInt(sr * duration));
            float[] data = new float[len];
            float phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Sin(t * Mathf.PI);
                float freq = t < 0.45f ? f1 : f2;
                phase += (2f * Mathf.PI * freq) / sr;
                data[i] = Mathf.Sin(phase) * env * amp;
            }
            AudioClip clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChordArp(string name, float[] freqs, float noteDur, float amp)
        {
            int sr = 22050;
            int noteLen = Mathf.Max(1, Mathf.FloorToInt(sr * noteDur));
            int total = noteLen * freqs.Length;
            float[] data = new float[total];
            float phase = 0f;
            for (int n = 0; n < freqs.Length; n++)
            {
                float f = freqs[n];
                for (int i = 0; i < noteLen; i++)
                {
                    float t = (float)i / noteLen;
                    float env = 1f - t * 0.7f;
                    phase += (2f * Mathf.PI * f) / sr;
                    data[n * noteLen + i] = Mathf.Sin(phase) * env * amp;
                }
            }
            AudioClip clip = AudioClip.Create(name, total, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateRhythmLoop(string name, float duration)
        {
            int sr = 22050;
            int len = Mathf.FloorToInt(sr * duration);
            float[] data = new float[len];
            float[] bassNotes = { 110f, 110f, 130.8f, 98f };
            float phase = 0f;
            int beatLen = len / 4;
            for (int i = 0; i < len; i++)
            {
                int beat = Mathf.Clamp(i / beatLen, 0, 3);
                float bt = (float)(i % beatLen) / beatLen;
                float env = Mathf.Exp(-bt * 4.5f);
                phase += (2f * Mathf.PI * bassNotes[beat]) / sr;
                data[i] = Mathf.Sin(phase) * env * 0.35f;
            }
            AudioClip clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
