using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DontOpen
{
    public enum GameState { Title, Playing, Paused, Dead, Won }

    /// <summary>
    /// Entry point. Builds camera, mood lighting, post-processing and HUD, then runs the
    /// title → play → death/win → restart loop. Drop this on one GameObject in an empty scene.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        static GameManager instance;
        // Lazy lookup: survives Enter Play Mode Options that reset statics after Awake.
        public static GameManager I => instance != null ? instance : (instance = FindAnyObjectByType<GameManager>());

        public GameState State { get; private set; } = GameState.Title;
        public Player Player { get; private set; }
        public Hud Hud { get; private set; }
        public Transform RunRoot { get; private set; }
        public Dictionary<Vector2Int, Room> Rooms { get; private set; }
        public Room Current { get; private set; }
        public float RunTime { get; private set; }
        public int Kills;
        /// <summary>지금 스테이지 번호 (1부터)</summary>
        public int Stage { get; private set; } = 1;
        public StageDef StageDef => Stages.All[Mathf.Clamp(Stage - 1, 0, Stages.Count - 1)];
        Transform level; // 지금 스테이지의 방들 (다음 스테이지로 갈 때 통째로 지움)

        [Tooltip("게임이 생성하는 프리팹·그림 목록 (Assets/Prefabs/GameAssets)")]
        public GameAssets assets;

        void Awake()
        {
            instance = this;
            Application.targetFrameRate = 120;
            SetupCamera();
            SetupMood();
            Hud = new GameObject("HUD").AddComponent<Hud>();
            Hud.transform.SetParent(transform);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            gameObject.AddComponent<DebugCheats>(); // 테스트용 치트 키 (정식 빌드에는 빠짐)
#endif
        }

        void Start() => ShowTitle();

        void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                cam = new GameObject("Main Camera").AddComponent<Camera>();
                cam.tag = "MainCamera";
            }
            cam.orthographic = true;
            cam.orthographicSize = 5.9f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.015f, 0.03f);
            cam.transform.position = new Vector3(0, 0, -10);
            var data = cam.GetUniversalAdditionalCameraData();
            if (data != null) data.renderPostProcessing = true;
            if (cam.GetComponent<CameraRig>() == null) cam.gameObject.AddComponent<CameraRig>();
        }

        /// <summary>Dim blue moonlight + vignette/grain/bloom: the "horror" half of cartoon-horror.</summary>
        void SetupMood()
        {
            foreach (var l in FindObjectsByType<Light2D>(FindObjectsInactive.Exclude))
                if (l.lightType == Light2D.LightType.Global) Destroy(l.gameObject);

            var global = new GameObject("Moonlight").AddComponent<Light2D>();
            global.transform.SetParent(transform);
            global.lightType = Light2D.LightType.Global;
            global.color = new Color(0.55f, 0.6f, 0.9f);
            global.intensity = 0.62f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.42f);
            vignette.smoothness.Override(0.5f);
            vignette.color.Override(new Color(0.05f, 0f, 0.05f));
            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(1.1f);
            bloom.threshold.Override(0.85f);
            var grain = profile.Add<FilmGrain>(true);
            grain.intensity.Override(0.3f);
            grain.type.Override(FilmGrainLookup.Medium1);
            var color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(-15f);
            color.contrast.Override(12f);
            var ca = profile.Add<ChromaticAberration>(true);
            ca.intensity.Override(0.15f);

            var vol = new GameObject("PostFX").AddComponent<Volume>();
            vol.transform.SetParent(transform);
            vol.isGlobal = true;
            vol.priority = 10;
            vol.sharedProfile = profile;
        }

        void Update()
        {
            if (State == GameState.Playing)
            {
                RunTime += Time.deltaTime;
                TrackRoom();
            }

            var kb = Keyboard.current;
            var pad = Gamepad.current;
            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) || (pad != null && pad.startButton.wasPressedThisFrame);
            bool pause = (kb != null && kb.escapeKey.wasPressedThisFrame) || (pad != null && pad.startButton.wasPressedThisFrame);
            bool restart = (kb != null && kb.rKey.wasPressedThisFrame) || (pad != null && pad.selectButton.wasPressedThisFrame);

            switch (State)
            {
                case GameState.Title:
                    if (confirm) StartRun();
                    break;
                case GameState.Playing:
                    if (pause) SetPaused(true);
                    break;
                case GameState.Paused:
                    if (pause) SetPaused(false);
                    else if (restart) StartRun();
                    break;
                case GameState.Dead:
                case GameState.Won:
                    if (restart || confirm) StartRun();
                    break;
            }
        }

        public void StartRun()
        {
            Time.timeScale = 1;
            if (RunRoot != null) Destroy(RunRoot.gameObject);
            RunRoot = new GameObject("Run").transform;
            Items.ResetPool();
            Hud.ClearMap();
            Kills = 0;
            RunTime = 0;
            jarHintShown = false;

            Player = Player.Create(Vector2.zero, RunRoot);
            State = GameState.Playing;
            if (title != null) title.Show(false);
            Hud.ShowPanel(null, null);
            BuildStage(1);
            Hud.Banner("금은보화를 노리고 흉가에 숨어들었다", $"제1막 {StageDef.name} · WASD 이동 · 방향키 부적 · ESC 일시정지");
        }

        /// <summary>스테이지의 방들을 새로 만들고 플레이어를 시작방 가운데로 옮긴다. 아이템·엽전·체력은 그대로.</summary>
        void BuildStage(int stage)
        {
            Stage = stage;
            if (level != null) Destroy(level.gameObject);
            foreach (var shot in RunRoot.GetComponentsInChildren<Projectile>()) Destroy(shot.gameObject);
            level = new GameObject($"Stage {stage} - {StageDef.name}").transform;
            level.SetParent(RunRoot, false);

            Hud.ClearMap();
            Hud.SetBoss(null);
            Rooms = Dungeon.Generate(level, StageDef.minRooms, StageDef.maxRooms);
            Current = null;
            var rb = Player.GetComponent<Rigidbody2D>();
            rb.position = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            Player.transform.position = Vector3.zero;
            CameraRig.I.Snap(Vector2.zero);
            TrackRoom();
            Hud.Refresh();
        }

        /// <summary>저승 문에 들어갔을 때: 다음 스테이지로, 마지막 스테이지면 클리어.</summary>
        public void ExitReached()
        {
            if (State != GameState.Playing) return;
            if (Stage >= Stages.Count) { Win(); return; }
            GoToStage(Stage + 1);
        }

        /// <summary>다음 스테이지로 이동 (디버그 키에서도 사용).</summary>
        public void GoToStage(int stage)
        {
            if (State != GameState.Playing || stage < 1 || stage > Stages.Count) return;
            BuildStage(stage);
            Fx.Shake(0.3f);
            Hud.Banner($"제{stage}막 {StageDef.name}", StageDef.desc);
        }

        /// <summary>"항아리를 깰 수 있다" 안내를 이번 판에 이미 보여줬는지.</summary>
        [System.NonSerialized] public bool jarHintShown;

        void TrackRoom()
        {
            if (Player == null) return;
            var cell = Room.WorldToCell(Player.transform.position);
            if (!Rooms.TryGetValue(cell, out var room) || room == Current) return;
            Current = room;
            CameraRig.I.target = new Vector3(room.Center.x, room.Center.y, -10);
            room.OnEnter(Player);
            Hud.RefreshMap();
        }

        public Enemy NearestEnemy(Vector2 from, float maxDist)
        {
            if (Current == null) return null;
            Enemy best = null;
            float bestD = maxDist * maxDist;
            foreach (var e in Current.GetComponentsInChildren<Enemy>())
            {
                float d = ((Vector2)e.transform.position - from).sqrMagnitude;
                if (d < bestD) { bestD = d; best = e; }
            }
            return best;
        }

        void SetPaused(bool paused)
        {
            State = paused ? GameState.Paused : GameState.Playing;
            Time.timeScale = paused ? 0 : 1;
            if (paused) Hud.ShowPanel("일시정지", "ESC 계속하기 · R 처음부터");
            else Hud.ShowPanel(null, null);
        }

        public void PlayerDied()
        {
            State = GameState.Dead;
            Fx.Burst(Player.transform.position, new Color(1f, 0.6f, 0.3f), 30, 0.4f, 6f);
            Player.gameObject.SetActive(false);
            Hud.SetBoss(null);
            Hud.ShowPanel("혼불이 꺼졌다…", $"{Stats()}\n\nR 다시 도전");
        }

        public void Win()
        {
            if (State != GameState.Playing) return;
            State = GameState.Won;
            Player.gameObject.SetActive(false);
            Hud.ShowPanel("흉가를 털었다!", $"{Stats()}\n\nR 다시 도전");
        }

        string Stats()
        {
            int visited = 0;
            foreach (var r in Rooms.Values) if (r.visited) visited++;
            int t = Mathf.FloorToInt(RunTime);
            return $"제{Stage}막 {StageDef.name}   ·   시간 {t / 60:00}:{t % 60:00}   ·   방 {visited}/{Rooms.Count}   ·   아이템 {Player.items.Count}개   ·   엽전 {Player.coins}냥";
        }

        TitleScreen title;

        void ShowTitle()
        {
            State = GameState.Title;
            var prefab = assets != null ? assets.titleScreen : null;
            if (title == null && prefab != null) title = Instantiate(prefab);
            if (title != null)
            {
                title.Show(true);
                Hud.ShowPanel(null, null);
            }
            else // 프리팹이 없으면 예전 글자 타이틀
                Hud.ShowPanel("열지 마!", "D O   N O T   O P E N\n\n귀신 들린 흉가의 금은보화를 털어라\n\nENTER 또는 SPACE 로 시작", true);
        }

        /// <summary>Auto-bootstrap: pressing Play in any scene without a GameManager still runs the game.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoCreate()
        {
            if (FindAnyObjectByType<GameManager>() == null) new GameObject("GameManager").AddComponent<GameManager>();
        }
    }
}
