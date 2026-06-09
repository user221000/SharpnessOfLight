using UnityEngine;

namespace SharpnessOfLight.Client.Config
{
    [CreateAssetMenu(
        fileName = "VerticalSliceConfig",
        menuName = "Sharpness of Light/Vertical Slice Config")]
    public class VerticalSliceConfig : ScriptableObject
    {
        [Header("API")]
        [SerializeField] private string apiBaseUrl = "http://localhost:5119";
        [SerializeField] private int requestTimeoutSeconds = 10;
        [SerializeField] private bool useBackendCombat = true;
        [SerializeField] private bool resetOnPlay = true;
        [SerializeField] private bool pollStateOnStart = true;

        [Header("Combat IDs")]
        [SerializeField] private int playerChampionId = 1;
        [SerializeField] private int targetChampionId = 2;
        [SerializeField] private int primaryAbilityId = 1;

        [Header("Arena")]
        [SerializeField] private string groundLayerName = "Ground";
        [SerializeField] private Vector2 arenaSize = new(28f, 18f);
        [SerializeField] private Vector3 playerSpawn = new(-4f, 0.75f, 0f);
        [SerializeField] private Vector3 targetSpawn = new(4f, 0.75f, 0f);
        [SerializeField] private float localMoveSpeed = 6f;

        [Header("Camera")]
        [SerializeField] private Vector3 cameraOffset = new(0f, 14f, -12f);
        [SerializeField] private Vector3 cameraRotation = new(50f, 0f, 0f);
        [SerializeField] private float minZoom = 8f;
        [SerializeField] private float maxZoom = 18f;
        [SerializeField] private float defaultZoom = 12f;
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float followSharpness = 12f;

        [Header("Presentation")]
        [SerializeField] private Color playerColor = new(0.2f, 0.55f, 1f);
        [SerializeField] private Color targetColor = new(1f, 0.25f, 0.2f);
        [SerializeField] private Color groundColor = new(0.18f, 0.28f, 0.22f);
        [SerializeField] private Color healthColor = new(0.15f, 0.85f, 0.25f);
        [SerializeField] private Color cooldownColor = new(0.2f, 0.45f, 1f);

        public string ApiBaseUrl => apiBaseUrl.TrimEnd('/');
        public int RequestTimeoutSeconds => Mathf.Max(1, requestTimeoutSeconds);
        public bool UseBackendCombat => useBackendCombat;
        public bool ResetOnPlay => resetOnPlay;
        public bool PollStateOnStart => pollStateOnStart;
        public int PlayerChampionId => playerChampionId;
        public int TargetChampionId => targetChampionId;
        public int PrimaryAbilityId => primaryAbilityId;
        public string GroundLayerName => string.IsNullOrWhiteSpace(groundLayerName) ? "Ground" : groundLayerName;
        public Vector2 ArenaSize => new(Mathf.Max(1f, arenaSize.x), Mathf.Max(1f, arenaSize.y));
        public Vector3 PlayerSpawn => playerSpawn;
        public Vector3 TargetSpawn => targetSpawn;
        public float LocalMoveSpeed => Mathf.Max(0f, localMoveSpeed);
        public Vector3 CameraOffset => cameraOffset;
        public Quaternion CameraRotation => Quaternion.Euler(cameraRotation);
        public float MinZoom => Mathf.Max(1f, minZoom);
        public float MaxZoom => Mathf.Max(MinZoom, maxZoom);
        public float DefaultZoom => Mathf.Clamp(defaultZoom, MinZoom, MaxZoom);
        public float ZoomSpeed => Mathf.Max(0f, zoomSpeed);
        public float FollowSharpness => Mathf.Max(0f, followSharpness);
        public Color PlayerColor => playerColor;
        public Color TargetColor => targetColor;
        public Color GroundColor => groundColor;
        public Color HealthColor => healthColor;
        public Color CooldownColor => cooldownColor;
    }
}
