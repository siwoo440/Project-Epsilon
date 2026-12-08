using System; // 직렬화 형식
using System.Collections.Generic; // 생존 적 목록
using ProjectEpsilon.Combat; // 전투 대상
using ProjectEpsilon.Core; // 게임 상태
using ProjectEpsilon.Player; // 플레이어 구성
using ProjectEpsilon.Progression; // 적 보상
using UnityEngine; // Unity 기능

namespace ProjectEpsilon.Enemies // 적 영역
{ // 이름 공간 시작
    public enum EarlyEnemyKind // 적 행동 종류
    { // 형식 시작
        Chaser, // 추적자
        Predator, // 측면 포식자
        Shooter, // 원거리 사수
        Elite, // 돌진 엘리트
        Charger, // 일반 예고 돌진 적
        Disruptor, // 감속 지대 생성 적
        Flyer, // 몸통 통과 비행 적
        Turret, // 부채꼴 사격 적
        Armored, // 넉백 저항 적
        Sprinter // 빠른 머리 추적 적
    } // 형식 종료
    public enum ElitePattern // 전용 엘리트 행동 종류
    { // 열거형 시작
        Charge, // 기존 돌진 절단형
        Ranged, // 원거리 봉쇄형
        Summoner, // 일반 적 소환형
        BodyPressure // 최근접 몸통 압박형
    } // 열거형 종료
    [Serializable] // 편집기 설정 허용
    public sealed class EarlyEnemySettings // 조정 가능한 적 설정
    { // 형식 시작
        public EarlyEnemyKind kind; // 행동 종류
        public float health; // 체력
        public int damage; // 공격 피해
        public float speedRatio; // 기본 이동 속도 배율
        public float attackInterval; // 공격 간격
        public int projectileCount = 1; // 사격 투사체 수 임시값
        public float projectileWarningDuration = 0.35f; // 사격 방향 예고 시간 임시값
        public float projectileSpreadDegrees; // 사격 전체 부채각 임시값
        public bool opposedProjectileFan; // 반대 방향 부채꼴 추가 여부
        public float chargeWarningDuration = 0.6f; // 일반 돌진 예고 시간
        public float chargeDuration = 0.6f; // 일반 돌진 지속 시험값
        public float chargeSpeedMultiplier = 3f; // 일반 돌진 속도 시험 배율
        public float slowZoneRadius = 1.3f; // 적 감속 지대 반경 시험값
        public float slowZoneMultiplier = 0.8f; // 적 감속 지대 이동 배율 시험값
        public float slowZoneDuration = 3f; // 적 감속 지대 지속 시간
        [Range(0f, 1f)] public float knockbackDistanceMultiplier = 1f; // 넉백 거리 배율 시험값
        public ElitePattern elitePattern; // 전용 엘리트 행동 종류
        public bool isEnhancedElite; // 일반 적 강화형 엘리트 여부
        public float eliteSummonInterval = 6f; // 소환 간격 시험값
        public int eliteSummonMaximum = 3; // 동시 소환 상한 시험값
        public float eliteSummonRadius = 2f; // 소환 거리 시험값
        public int experience; // 경험치
        public float firstAppearance; // 최초 출현 시간
        public Color color = Color.white; // 구분 색상
        public Sprite enemySprite; // 적 종류별 외형 이미지
    } // 형식 종료
    [DefaultExecutionOrder(100)] // 카메라 이동 이후 실행
    public sealed class EarlyEnemyWaveSpawner : MonoBehaviour // 초반 적 출현기
    { // 형식 시작
        private const int MaximumConcurrentEnemies = 2000; // 전체 적 동시 상한
        private const int MaximumNormalSpawnsPerFrame = 4; // 한 프레임의 일반 적 생성 상한
        internal const string EnemyContactLayerName = "EnemyContact"; // 적 접촉 계층 이름
        [SerializeField] private float spawnInterval = 0.375f; // 웨이브 설정이 없을 때의 출현 간격
        [SerializeField] private int maximumEnemies = 160; // 웨이브 설정이 없을 때의 일반 적 상한
        [SerializeField] private float spawnDistance = 9f; // 출현 거리
        [SerializeField] private float spawnViewportMargin = 0.5f; // 화면 밖 출현 여유 임시값
        [SerializeField] private float despawnDistance = 22f; // 일반 적 정리 거리 임시값
        [SerializeField] private float shooterDistance = 4f; // 사수 유지 거리 임시값
        [SerializeField] private float projectileSpeed = 5f; // 투사체 속도 임시값
        [SerializeField] private float projectileLifetime = 3f; // 투사체 수명 임시값
        [SerializeField] private float eliteWarningDuration = 1f; // 엘리트 예고 시간 가정값
        [SerializeField] private float eliteChargeDuration = 0.6f; // 엘리트 돌진 시간 가정값
        [SerializeField] private float eliteChargeMultiplier = 3f; // 엘리트 돌진 속도 가정값
        [SerializeField] private float[] laterEliteAppearanceTimes = { 480f, 720f, 960f }; // 후속 엘리트 출현 시각
        [SerializeField] private float secondEliteConcurrentTime = 720f; // 엘리트 동시 두 마리 허용 시각
        [SerializeField] private int healAmount = 15; // 회복량 임시값
        [SerializeField] private float healDropChance = 0.25f; // 회복 보상 확률 임시값
        [SerializeField] private float bodyRepairDropChance = 0.1f; // 몸통 복구 확률 임시값
        [SerializeField] private float elapsed; // 전투 경과 시간
        [SerializeField] private float bossTransitionTime = 1200f; // 최종 보스 전환 시각
        [SerializeField] private Sprite visual; // 적과 보석 시각 자료
        [SerializeField] private EliteRewardController eliteRewards; // 엘리트 보상 대기열
        [SerializeField] private EarlyEnemySettings[] enemies = // 시험용 적 설정
        { // 자료 묶음 시작
            new EarlyEnemySettings // 추적자 임시값
            { // 자료 묶음 시작
                kind = EarlyEnemyKind.Chaser, // 추적 행동
                health = 25f, // 체력
                damage = 10, // 피해량
                speedRatio = 0.8f, // 속도 배율
                attackInterval = 1.2f, // 공격 간격
                experience = 1, // 경험치
                firstAppearance = 0f, // 출현 시점
                color = new Color(1f, 0.35f, 0.35f) // 표시 색상
            }, // 자료 묶음 종료
            new EarlyEnemySettings // 포식자 임시값
            { // 자료 묶음 시작
                kind = EarlyEnemyKind.Predator, // 몸통 추적 행동
                health = 35f, // 체력
                damage = 12, // 피해량
                speedRatio = 0.9f, // 속도 배율
                attackInterval = 1.5f, // 공격 간격
                experience = 2, // 경험치
                firstAppearance = 60f, // 출현 시점
                color = new Color(1f, 0.65f, 0.25f) // 표시 색상
            }, // 자료 묶음 종료
            new EarlyEnemySettings // 사수 임시값
            { // 자료 묶음 시작
                kind = EarlyEnemyKind.Shooter, // 원거리 행동
                health = 20f, // 체력
                damage = 8, // 피해량
                speedRatio = 0.7f, // 속도 배율
                attackInterval = 2f, // 공격 간격
                experience = 2, // 경험치
                firstAppearance = 120f, // 출현 시점
                color = new Color(0.75f, 0.4f, 1f) // 표시 색상
            }, // 자료 묶음 종료
            new EarlyEnemySettings // 엘리트 가정값
            { // 자료 묶음 시작
                kind = EarlyEnemyKind.Elite, // 예고 돌진 행동
                health = 160f, // 체력
                damage = 15, // 피해량
                speedRatio = 0.9f, // 속도 배율
                attackInterval = 5f, // 공격 간격
                experience = 20, // 경험치
                firstAppearance = 240f, // 출현 시점
                color = new Color(1f, 0.1f, 0.75f) // 표시 색상
            } // 자료 묶음 종료
        }; // 자료 묶음 종료
        private SnakeMovement player; // 플레이어 이동 참조
        private SnakeBodyManager body; // 플레이어 몸통 참조
        private SnakeHealth health; // 공용 체력 참조
        private EnemyWaveSettings waveSettings; // 시간별 출현 데이터
        private int sampledMinute = -1; // 마지막 보간 분
        private EnemyWavePacing? minutePacing; // 현재 분 보간 결과
        private float nextSpawn; // 다음 출현 시각
        private readonly int[] normalSpawnSides = { 0, 0, 1, 2, 3 }; // 정면 두 자리와 좌측·후방·우측 각 한 자리
        private int nextNormalSpawnSide = 5; // 다음 방향 추첨 위치
        private int activeEnemies; // 생존 적 수
        private sealed class EnemyScaleRecord // 개별 적의 원본과 실행 설정
        { // 형식 시작
            public EarlyEnemySettings source; // 원본 적 능력치
            public EarlyEnemySettings runtime; // 개별 적 실행 능력치
        } // 형식 종료
        private readonly Dictionary<WeaponTarget, EnemyScaleRecord> enemyScales = new Dictionary<WeaponTarget, EnemyScaleRecord>(); // 생존 적 능력치 추적
        private int lastScalingMinute = -1; // 마지막 갱신 분
        private readonly List<WeaponTarget> targets = new List<WeaponTarget>(); // 생존 적 추적
        private readonly HashSet<WeaponTarget> eliteTargets = new HashSet<WeaponTarget>(); // 생존 엘리트 집합
        private readonly HashSet<WeaponTarget> bossSummonTargets = new HashSet<WeaponTarget>(); // 무보상 보스 소환 적 집합
        private readonly HashSet<WeaponTarget> eliteSummonTargets = new HashSet<WeaponTarget>(); // 일반 상한에 포함되는 엘리트 소환 적
        private readonly Queue<int> pendingEliteRounds = new Queue<int>(); // 출현 대기 회차
        private int nextEliteRound; // 다음 일정 회차
        private double previousClockTime; // 이전 게임 시간 표본
        private bool hasEnteredBossTransition; // 최종 보스 전환 여부
        public event Action BossTransitionStarted; // 최종 보스 전환 알림
        public event Action EliteSpawned; // 실제 엘리트 출현 알림
        public event Action<bool> RewardableEnemyDied; // 실제 보상 대상 처치 알림
        public event Action<bool, bool> EnemyDied; // 실제 엘리트와 소환 적 처치 알림
        public float RecordingSpawnInterval => CurrentSpawnInterval; // 기록 시점 일반 적 출현 간격
        public int RecordingEnemyLimit => CurrentNormalEnemyLimit; // 기록 시점 일반 적 상한
        public float RecordingBossTime => Mathf.Max(0f, bossTransitionTime); // 실제 보스 전환 시각
        public IReadOnlyList<EarlyEnemySettings> RecordingEnemies // 실제 런 기록용 적 설정 목록
        { // 속성 시작
            get // 전체 설정 조회
            { // 조회 시작
                List<EarlyEnemySettings> result = new List<EarlyEnemySettings>(); // 기존 적과 추가 적 목록
                if (enemies != null) // 기존 적 설정 확인
                { // 조건 시작
                    result.AddRange(enemies); // 기존 적 설정 보존
                } // 조건 종료
                if (waveSettings != null && waveSettings.AdditionalEnemies != null) // 추가 적 설정 확인
                { // 조건 시작
                    result.AddRange(waveSettings.AdditionalEnemies); // 추가 적 설정 포함
                } // 조건 종료
                if (waveSettings != null && waveSettings.AdditionalEliteRounds != null) // 후속 엘리트 설정 확인
                { // 조건 시작
                    result.AddRange(waveSettings.AdditionalEliteRounds); // 후속 엘리트 설정 포함
                } // 조건 종료
                return result; // 실제 전체 기록 대상 반환
            } // 조회 종료
        } // 속성 종료
        public int ActiveEnemies => activeEnemies; // 생존 적 수 조회
        public int CurrentNormalEnemyCount => Mathf.Max(0, activeEnemies - eliteTargets.Count - bossSummonTargets.Count + eliteSummonTargets.Count); // 엘리트 소환 적을 포함한 일반 적 수
        private EnemyWavePacing? CurrentPacing // 현재 분의 출현 설정
        { // 속성 시작
            get // 현재 설정 조회
            { // 조회 시작
                int minute = Mathf.FloorToInt(Mathf.Max(0f, elapsed) / 60f); // 경과한 분 계산
                if (minute != sampledMinute) // 새 분 진입 확인
                { // 조건 시작
                    minutePacing = waveSettings?.SampleMinute(minute); // 새 분의 설정 계산
                    sampledMinute = minute; // 계산한 분 보관
                } // 조건 종료
                return minutePacing; // 현재 출현 설정 반환
            } // 조회 종료
        } // 속성 종료
        private bool HasSpawnCapacity => activeEnemies < MaximumConcurrentEnemies - (hasEnteredBossTransition ? 1 : 0); // 보스 포함 전체 빈자리 확인
        public float CurrentSpawnInterval => Mathf.Max(0.01f, CurrentPacing?.SpawnInterval ?? spawnInterval); // 현재 적 출현 간격
        public int CurrentNormalEnemyLimit => Mathf.Clamp(CurrentPacing?.NormalEnemyLimit ?? maximumEnemies, 1, MaximumConcurrentEnemies); // 현재 일반 적 상한
        public float CurrentNormalHealthMultiplier => CurrentPacing?.HealthMultiplier ?? 1f; // 현재 적 체력 배율
        public float CurrentNormalDamageMultiplier => CurrentPacing?.DamageMultiplier ?? 1f; // 현재 적 공격력 배율
        public float CurrentNormalRangedAttackIntervalMultiplier => CurrentPacing?.NormalRangedAttackIntervalMultiplier ?? 1f; // 현재 일반 원거리 발사 간격 배율
        private EnemyWaveStage CurrentStage => waveSettings == null ? null : waveSettings.Resolve(elapsed); // 현재 시간의 출현 구간
        public float ElapsedSeconds => elapsed; // 실제 전투 경과 시간 조회
        public double CurrentRunSeconds => elapsed + (GameManager.Instance != null && (GameManager.Instance.IsPlaying || GameManager.Instance.IsPaused) ? Math.Max(0d, Time.timeAsDouble - previousClockTime) : 0d); // 종료 프레임을 포함한 전투 시간
        public bool HasEnteredBossTransition => hasEnteredBossTransition; // 최종 보스 전환 상태 조회
        private void OnEnable() // 출현기 활성 시간 초기화
        { // 함수 시작
            sampledMinute = -1; // 기존 보간 결과 초기화
            waveSettings = Resources.Load<EnemyWaveSettings>("EnemyWaveSettings"); // 공용 출현 데이터 불러오기
            previousClockTime = Time.timeAsDouble; // 비활성 구간 제외 기준
        } // 함수 종료
        private void Start() // 플레이 시작 처리
        { // 함수 시작
            player = FindFirstObjectByType<SnakeMovement>(); // 플레이어 이동 조회
            body = FindFirstObjectByType<SnakeBodyManager>(); // 몸통 관리자 조회
            health = FindFirstObjectByType<SnakeHealth>(); // 체력 관리자 조회
            if (visual == null && player != null) // 시각 자료 부재 확인
            { // 조건 시작
                SpriteRenderer renderer = player.GetComponentInChildren<SpriteRenderer>(); // 플레이어 렌더러 조회
                visual = renderer == null ? null : renderer.sprite; // 대체 스프라이트 저장
            } // 조건 종료
        } // 함수 종료
        private void LateUpdate() // 카메라 이동 후 출현 시간 갱신
        { // 함수 시작
            double now = Time.timeAsDouble; // 이번 프레임 게임 시간
            float elapsedDelta = (float)Math.Max(0d, now - previousClockTime); // 지난 게임 시간 차이
            previousClockTime = now; // 다음 프레임 기준 저장
            GameManager manager = GameManager.Instance; // 현재 게임 관리자
            if (player == null || manager == null) // 시간 기준과 플레이어 확인
            { // 조건 시작
                return; // 출현 중지
            } // 조건 종료
            if (manager.CurrentState == GameState.Playing || manager.CurrentState == GameState.Paused) // 전투와 일시정지 상태 확인
            { // 조건 시작
                elapsed += elapsedDelta; // 직전 프레임 게임 시간 누적
            } // 조건 종료
            if (!manager.IsPlaying) // 일시정지 또는 종료 확인
            { // 조건 시작
                return; // 출현과 전환 대기
            } // 조건 종료
            RefreshEnemyScaling(); // 생존 적의 분 단위 능력치 갱신
            if (!hasEnteredBossTransition && elapsed >= Mathf.Max(0f, bossTransitionTime)) // 보스 전환 시각 확인
            { // 조건 시작
                EnterBossTransition(); // 기존 전투 정리와 전환 알림
            } // 조건 종료
            if (hasEnteredBossTransition) // 보스 전환 이후 확인
            { // 조건 시작
                return; // 일반 적과 엘리트 출현 중지
            } // 조건 종료
            CleanupDistantEnemies(); // 먼 일반 적 정리
            ProcessEliteSchedule(); // 엘리트 일정과 대기 출현 처리
            SpawnNormalWave(); // 현재 간격에 맞춘 일반 적 출현
        } // 함수 종료

        private void SpawnNormalWave() // 초당 프레임 수와 독립된 일반 출현 예약
        { // 함수 시작
            if (elapsed < nextSpawn) // 다음 출현 예정 시각 확인
            { // 조건 시작
                return; // 다음 프레임까지 대기
            } // 조건 종료
            float interval = CurrentSpawnInterval; // 현재 분의 출현 간격
            int normalLimit = CurrentNormalEnemyLimit; // 현재 분의 일반 적 상한
            float spawnChance = waveSettings?.NormalSpawnAttemptChance ?? 1f; // 일반 적 출현 시도의 성공 확률
            if (elapsed - nextSpawn >= interval * MaximumNormalSpawnsPerFrame) // 긴 정지 이후 누적 출현 확인
            { // 조건 시작
                nextSpawn = elapsed; // 오래 밀린 출현 취소
            } // 조건 종료
            for (int index = 0; index < MaximumNormalSpawnsPerFrame && elapsed >= nextSpawn; index++) // 한 프레임의 예정 출현 처리
            { // 반복 시작
                if (!HasSpawnCapacity || CurrentNormalEnemyCount >= normalLimit) // 전체와 일반 적 상한 확인
                { // 조건 시작
                    nextSpawn = elapsed + interval; // 상한에서 쌓이는 출현 방지
                    return; // 빈자리 대기
                } // 조건 종료
                nextSpawn += interval; // 남은 프레임 시간의 다음 출현 이월
                if (spawnChance < 1f && UnityEngine.Random.value >= spawnChance) // 이번 예약의 적 생성 건너뛰기 판정
                { // 조건 시작
                    continue; // 예약 간격을 소비하고 다음 시도로 진행
                } // 조건 종료
                EarlyEnemySettings selected = SelectNormalEnemy(); // 현재 구간의 일반 적 추첨
                if (selected == null) // 출현 가능한 적 부재 확인
                { // 조건 시작
                    return; // 이번 프레임 출현 중단
                } // 조건 종료
                SpawnFrom(selected, TakeNormalSpawnDirection()); // 진행 방향을 기준으로 일반 적 생성
            } // 반복 종료
        } // 함수 종료

        private Vector2 TakeNormalSpawnDirection() // 플레이어 기준 사방의 출현 방향 추첨
        { // 함수 시작
            if (nextNormalSpawnSide >= normalSpawnSides.Length) // 한 묶음의 방향 소진 확인
            { // 조건 시작
                for (int index = normalSpawnSides.Length - 1; index > 0; index--) // 다섯 출현 방향 순서 섞기
                { // 반복 시작
                    int swapIndex = UnityEngine.Random.Range(0, index + 1); // 교환할 방향 순서
                    (normalSpawnSides[index], normalSpawnSides[swapIndex]) = (normalSpawnSides[swapIndex], normalSpawnSides[index]); // 두 방향의 순서 교환
                } // 반복 종료
                nextNormalSpawnSide = 0; // 섞은 묶음의 첫 위치
            } // 조건 종료
            float angle = normalSpawnSides[nextNormalSpawnSide++] * 90f + UnityEngine.Random.Range(-44f, 44f); // 각 방향 내부의 출현 각도
            return Quaternion.Euler(0f, 0f, angle) * player.transform.up; // 현재 진행 방향에 맞춘 세계 방향
        } // 함수 종료

        private EarlyEnemySettings SelectNormalEnemy() // 해금된 일반 적의 가중 추첨
        { // 함수 시작
            EarlyEnemySettings[] additional = waveSettings == null ? null : waveSettings.AdditionalEnemies; // 추가 일반 적 목록
            float total = 0f; // 전체 유효 가중치
            if (enemies != null) // 기존 적 목록 확인
            { // 조건 시작
                foreach (EarlyEnemySettings setting in enemies) // 기존 적 순회
                { // 반복 시작
                    total += NormalSpawnWeight(setting); // 기존 적 가중치 합산
                } // 반복 종료
            } // 조건 종료
            if (additional != null) // 추가 적 목록 확인
            { // 조건 시작
                foreach (EarlyEnemySettings setting in additional) // 추가 적 순회
                { // 반복 시작
                    total += NormalSpawnWeight(setting); // 추가 적 가중치 합산
                } // 반복 종료
            } // 조건 종료
            if (total <= 0f) // 유효한 출현 후보 부재 확인
            { // 조건 시작
                return null; // 출현 생략
            } // 조건 종료
            float choice = UnityEngine.Random.value * total; // 전체 가중치에서 난수 선택
            EarlyEnemySettings last = null; // 부동소수 경계의 마지막 후보
            if (enemies != null) // 기존 적 목록 확인
            { // 조건 시작
                foreach (EarlyEnemySettings setting in enemies) // 기존 적 순회
                { // 반복 시작
                    float weight = NormalSpawnWeight(setting); // 현재 적의 유효 가중치
                    if (weight <= 0f) // 출현 불가능한 적 확인
                    { // 조건 시작
                        continue; // 다음 후보 검사
                    } // 조건 종료
                    last = setting; // 마지막 유효 후보 보관
                    if (choice <= weight) // 선택한 가중치 범위 확인
                    { // 조건 시작
                        return setting; // 실제 선택 적 반환
                    } // 조건 종료
                    choice -= weight; // 다음 후보의 난수 범위
                } // 반복 종료
            } // 조건 종료
            if (additional != null) // 추가 적 목록 확인
            { // 조건 시작
                foreach (EarlyEnemySettings setting in additional) // 추가 적 순회
                { // 반복 시작
                    float weight = NormalSpawnWeight(setting); // 현재 적의 유효 가중치
                    if (weight <= 0f) // 출현 불가능한 적 확인
                    { // 조건 시작
                        continue; // 다음 후보 검사
                    } // 조건 종료
                    last = setting; // 마지막 유효 후보 보관
                    if (choice <= weight) // 선택한 가중치 범위 확인
                    { // 조건 시작
                        return setting; // 실제 선택 적 반환
                    } // 조건 종료
                    choice -= weight; // 다음 후보의 난수 범위
                } // 반복 종료
            } // 조건 종료
            return last; // 난수 경계에서 마지막 후보 사용
        } // 함수 종료
        private float NormalSpawnWeight(EarlyEnemySettings setting) // 현재 시점의 유효 출현 가중치
        { // 함수 시작
            if (setting == null || setting.kind == EarlyEnemyKind.Elite || setting.isEnhancedElite || elapsed < setting.firstAppearance) // 미해금 적과 엘리트 확인
            { // 조건 시작
                return 0f; // 일반 적 추첨 제외
            } // 조건 종료
            EnemyWaveStage stage = CurrentStage; // 현재 웨이브 구간
            return stage == null ? 1f : stage.GetSpawnWeight(setting.kind); // 구간 가중치 또는 기존 균등 추첨
        } // 함수 종료
        private void EnterBossTransition() // 기존 전투 무보상 정리
        { // 함수 시작
            hasEnteredBossTransition = true; // 중복 전환 방지
            SnakeWeaponMergeController merge = FindFirstObjectByType<SnakeWeaponMergeController>(); // 진행 중 합성 조회
            if (merge != null && merge.IsMergeOpen) // 미확정 합성 확인
            { // 조건 시작
                merge.CloseMergePanel(); // 기존 재료를 보존한 합성 보류
            } // 조건 종료
            pendingEliteRounds.Clear(); // 미출현 엘리트 회차 폐기
            EnemySlowZone.ClearAll(); // 보스 전환 시 적 감속 지대 정리
            foreach (WeaponTarget target in targets) // 관리 중인 실제 적 순회
            { // 반복 시작
                if (target == null) // 이미 제거된 적 확인
                { // 조건 시작
                    continue; // 빈 대상 무시
                } // 조건 종료
                target.Died -= HandleEnemyDied; // 처치와 보상 연결 해제
                target.gameObject.SetActive(false); // 지연 파괴 전 공격과 보상 차단
                Destroy(target.gameObject); // 사망 이벤트 없는 제거
            } // 반복 종료
            targets.Clear(); // 일반 적과 엘리트 목록 비우기
            enemyScales.Clear(); // 기존 적 능력치 추적 해제
            eliteTargets.Clear(); // 생존 엘리트 목록 비우기
            bossSummonTargets.Clear(); // 이전 소환 적 목록 제거
            eliteSummonTargets.Clear(); // 이전 엘리트 소환 적 목록 제거
            activeEnemies = 0; // 생존 적 수 초기화
            foreach (EnemyTestProjectile shot in FindObjectsByType<EnemyTestProjectile>(FindObjectsSortMode.None)) // 실제 적 투사체 순회
            { // 반복 시작
                shot.gameObject.SetActive(false); // 지연 파괴 전 접촉 차단
                Destroy(shot.gameObject); // 기존 적 투사체 제거
            } // 반복 종료
            foreach (RecoveryPickup pickup in FindObjectsByType<RecoveryPickup>(FindObjectsSortMode.None)) // 실제 회복 아이템 순회
            { // 반복 시작
                if (!pickup.IsBodyRepair) // 체력 회복 아이템 확인
                { // 조건 시작
                    continue; // 체력 회복 아이템 보존
                } // 조건 종료
                pickup.gameObject.SetActive(false); // 지연 파괴 전 획득 차단
                Destroy(pickup.gameObject); // 몸통 복구 아이템 제거
            } // 반복 종료
            BossTransitionStarted?.Invoke(); // 정리 완료 후 보스 전환 알림
        } // 함수 종료
        private void Spawn(EarlyEnemySettings setting) // 적 생성
        { // 함수 시작
            Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized; // 출현 방향 추첨
            if (direction.sqrMagnitude < 0.01f) // 방향 부재 확인
            { // 조건 시작
                direction = Vector2.right; // 대체 방향 설정
            } // 조건 종료
            SpawnFrom(setting, direction); // 무작위 방향에서 정예 출현
        } // 함수 종료

        private void SpawnFrom(EarlyEnemySettings setting, Vector2 direction) // 화면 밖의 적 생성 위치 적용
        { // 함수 시작
            SpawnAt(setting, player.transform.position + (Vector3)(direction * ResolveSpawnDistance(direction)), false); // 공용 생성 거리와 적 상한 적용
        } // 함수 종료
        public WeaponTarget SpawnBossSummon(Vector3 position) // 보스 패턴의 일반 적 소환
        { // 함수 시작
            if (player == null || body == null || health == null || enemies == null || enemies.Length == 0 || enemies[0] == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying || !GameManager.Instance.IsFinalBossPhase) // 실제 보스전과 적 설정 확인
            { // 조건 시작
                return null; // 무효 소환 방지
            } // 조건 종료
            return SpawnAt(enemies[0], position, true); // 기존 추적자 행동 재사용
        } // 함수 종료
        public WeaponTarget SpawnMapChaser(Vector3 position) // 맵 요소의 보상 가능 추적자 소환
        { // 함수 시작
            if (player == null || body == null || health == null || enemies == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying || hasEnteredBossTransition || GameManager.Instance.IsFinalBossPhase || CurrentNormalEnemyCount >= CurrentNormalEnemyLimit) // 기존 전투 상태와 일반 적 상한 확인
            { // 조건 시작
                return null; // 소환 불가 상태 유지
            } // 조건 종료
            foreach (EarlyEnemySettings setting in enemies) // 기존 적 설정 순회
            { // 반복 시작
                if (setting != null && setting.kind == EarlyEnemyKind.Chaser && elapsed >= setting.firstAppearance) // 해금된 추적자 설정 확인
                { // 조건 시작
                    return SpawnAt(setting, position, false); // 기존 경험치와 체력 배율을 가진 일반 적 생성
                } // 조건 종료
            } // 반복 종료
            return null; // 실제 추적자 설정 부재
        } // 함수 종료
        public WeaponTarget SpawnEliteSummon(Vector3 position) // 엘리트 패턴의 무보상 추적자 소환
        { // 함수 시작
            if (player == null || body == null || health == null || enemies == null || enemies.Length == 0 || enemies[0] == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying || hasEnteredBossTransition || GameManager.Instance.IsFinalBossPhase || CurrentNormalEnemyCount >= CurrentNormalEnemyLimit) // 실제 전투와 일반 적 상한 확인
            { // 조건 시작
                return null; // 무효 소환과 상한 초과 방지
            } // 조건 종료
            WeaponTarget target = SpawnAt(enemies[0], position, true); // 기존 무보상 추적자 생성
            if (target != null) // 실제 소환 성공 확인
            { // 조건 시작
                eliteSummonTargets.Add(target); // 일반 적 상한에 소환 적 포함
            } // 조건 종료
            return target; // 실제 소환 결과 반환
        } // 함수 종료
        public void RemoveBossSummon(WeaponTarget target) // 생존 소환 적 무보상 제거
        { // 함수 시작
            if (target == null || !targets.Remove(target)) // 관리 대상 확인
            { // 조건 시작
                return; // 이미 제거된 대상 무시
            } // 조건 종료
            target.Died -= HandleEnemyDied; // 처치 수량 연결 해제
            bossSummonTargets.Remove(target); // 무보상 소환 목록 제거
            eliteSummonTargets.Remove(target); // 엘리트 소환 적 상한 집계 해제
            enemyScales.Remove(target); // 소환 적 능력치 추적 해제
            activeEnemies = Mathf.Max(0, activeEnemies - 1); // 생존 적 수 감소
            target.gameObject.SetActive(false); // 지연 파괴 전 접촉 차단
            Destroy(target.gameObject); // 사망 이벤트 없는 제거
        } // 함수 종료
        internal static void AssignEnemyContactLayer(GameObject enemy) // 피해와 공격에 사용할 적 레이어 연결
        { // 함수 시작
            int layer = LayerMask.NameToLayer(EnemyContactLayerName); // 메인 스레드의 적 충돌 레이어 조회
            if (layer >= 0) // 프로젝트 레이어가 등록된 상태 확인
            { // 조건 시작
                enemy.layer = layer; // 적끼리만 충돌하지 않는 레이어 적용
            } // 조건 종료
        } // 함수 종료

        private WeaponTarget SpawnAt(EarlyEnemySettings setting, Vector3 position, bool bossSummon) // 기존 적 생성 구조 재사용
        { // 함수 시작
            if (!HasSpawnCapacity) // 전체 빈자리 확인
            { // 조건 시작
                return null; // 상한 초과 생성 차단
            } // 조건 종료
            EarlyEnemySettings source = setting; // 원본 적 능력치 보존
            setting = ScaleNormalEnemy(source); // 모든 일반 적과 엘리트의 능력치 복사
            bool elite = setting.kind == EarlyEnemyKind.Elite || setting.isEnhancedElite; // 전용 또는 일반 강화형 엘리트 확인
            GameObject enemy = new GameObject("EarlyEnemy_" + setting.kind); // 적 오브젝트 생성
            AssignEnemyContactLayer(enemy); // 일반 적·정예·소환 적의 충돌 설정
            enemy.transform.position = position; // 실제 출현 위치
            SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>(); // 적 렌더러 생성
            renderer.sprite = setting.enemySprite != null ? setting.enemySprite : visual; // 종류별 이미지 또는 기존 대체 이미지
            renderer.color = setting.enemySprite != null ? Color.white : setting.color; // 전용 이미지 원색 또는 기존 구분 색상
            renderer.sortingOrder = 8; // 적 표시 순서
            enemy.transform.localScale = Vector3.one * (elite ? 1.6f : 1f); // 실제 엘리트 표시 크기
            CircleCollider2D collider = enemy.AddComponent<CircleCollider2D>(); // 적 충돌체 생성
            collider.isTrigger = true; // 접촉 감지 설정
            Rigidbody2D rigidbody = enemy.AddComponent<Rigidbody2D>(); // 적 물리체 생성
            rigidbody.bodyType = RigidbodyType2D.Kinematic; // 물리체 이동 방식
            rigidbody.gravityScale = 0f; // 중력 제거
            rigidbody.useFullKinematicContacts = true; // 운동학 충돌 감지
            WeaponTarget target = enemy.AddComponent<WeaponTarget>(); // 공격 가능 대상 생성
            target.Configure(setting.health); // 적 체력 설정
            enemy.AddComponent<EnemyHitFlash>(); // 실제 피격 표시 연결
            enemy.AddComponent<EnemyVisualMotion>(); // 충돌체와 독립된 임시 시각 모션
            enemy.AddComponent<WeaponTargetStatusController>(); // 기존 상태 효과 적용
            WeaponTargetKnockbackController knockback = enemy.AddComponent<WeaponTargetKnockbackController>(); // 기존 넉백 적용
            knockback.ConfigureDistanceMultiplier(setting.knockbackDistanceMultiplier); // 적별 넉백 저항 연결
            if (!bossSummon) // 일반 적 보상 여부
            { // 조건 시작
                EnemyDropController drop = enemy.AddComponent<EnemyDropController>(); // 기존 보상 적용
                drop.Configure(setting.experience, healAmount, healDropChance, bodyRepairDropChance, visual, !elite && setting.experience == 2 ? 2 : 1); // 기존 일반 적과 엘리트 보상 유지
            } // 조건 종료
            SnakeContactHazard hazard = enemy.AddComponent<SnakeContactHazard>(); // 머리 직접 충돌 판정
            hazard.Configure(SnakeContactHazardType.EnemyDirect); // 적 직접 충돌 종류
            EarlyEnemyBehaviour behaviour = enemy.AddComponent<EarlyEnemyBehaviour>(); // 적 행동 생성
            behaviour.Configure(setting, player, body, health, visual, shooterDistance, projectileSpeed, projectileLifetime, eliteWarningDuration, eliteChargeDuration, eliteChargeMultiplier); // 적 행동 연결
            if (setting.kind == EarlyEnemyKind.Elite && setting.elitePattern == ElitePattern.Summoner) // 실제 소환형 엘리트 확인
            { // 조건 시작
                enemy.AddComponent<PrototypeBossSummoner>().ConfigureElite(this, target, setting.eliteSummonInterval, setting.eliteSummonMaximum, setting.eliteSummonRadius); // 기존 무보상 소환 행동 연결
            } // 조건 종료
            activeEnemies++; // 생존 적 증가
            targets.Add(target); // 생존 적 목록 추가
            enemyScales.Add(target, new EnemyScaleRecord { source = source, runtime = setting }); // 생존 적별 원본과 실행 설정 저장
            if (bossSummon) // 보스 소환 적 여부 확인
            { // 조건 시작
                bossSummonTargets.Add(target); // 무보상 소환 적 구분
            } // 조건 종료
            if (elite) // 전용 또는 강화형 엘리트 확인
            { // 조건 시작
                eliteTargets.Add(target); // 정리 제외 대상 등록
            } // 조건 종료
            target.Died += HandleEnemyDied; // 처치 시 수량 갱신 연결
            if (elite) // 전용 또는 강화형 엘리트 확인
            { // 조건 시작
                EliteSpawned?.Invoke(); // 실제 엘리트 출현 알림
            } // 조건 종료
            return target; // 실제 생성 대상 반환
        } // 함수 종료
        private void RefreshEnemyScaling() // 생존 적의 분 단위 능력치 갱신
        { // 함수 시작
            int minute = Mathf.FloorToInt(Mathf.Max(0f, elapsed) / 60f); // 완료된 전투 분
            if (minute == lastScalingMinute) // 동일한 분 확인
            { // 조건 시작
                return; // 중복 갱신 생략
            } // 조건 종료
            lastScalingMinute = minute; // 갱신 분 기록
            float healthMultiplier = CurrentNormalHealthMultiplier; // 현재 체력 배율 보관
            float healthScale = waveSettings?.EnemyHealthScale ?? 1f; // 올림 뒤의 최종 체력 배율
            float damageMultiplier = CurrentNormalDamageMultiplier; // 현재 공격력 배율 보관
            float rangedIntervalMultiplier = CurrentNormalRangedAttackIntervalMultiplier; // 현재 구간 사격 배율 보관
            foreach (WeaponTarget target in targets) // 관리 중인 생존 적 순회
            { // 반복 시작
                if (target == null || !target.IsAlive || !enemyScales.TryGetValue(target, out EnemyScaleRecord record)) // 유효한 생존 적 확인
                { // 조건 시작
                    continue; // 제거된 적 건너뛰기
                } // 조건 종료
                record.runtime.health = Mathf.Ceil(record.source.health * healthMultiplier) * healthScale; // 원본과 최종 배율로 체력 갱신
                record.runtime.damage = Mathf.CeilToInt(record.source.damage * damageMultiplier); // 원본 기준 공격력 갱신
                record.runtime.attackInterval = ResolveAttackInterval(record.source, rangedIntervalMultiplier); // 이후 시작할 다음 사격 주기에 적용
                target.SetMaximumHealthPreservingRatio(record.runtime.health); // 기존 체력 비율 유지
            } // 반복 종료
        } // 함수 종료
        private EarlyEnemySettings ScaleNormalEnemy(EarlyEnemySettings source) // 일반 적 능력치 복사와 구간 배율 적용
        { // 함수 시작
            EarlyEnemySettings runtime = CopyEnemySettings(source, CurrentNormalHealthMultiplier, CurrentNormalDamageMultiplier); // 실제 구간 배율을 적용한 설정
            runtime.health *= waveSettings?.EnemyHealthScale ?? 1f; // 신규 출현 적의 최종 체력 배율
            runtime.attackInterval = ResolveAttackInterval(source, CurrentNormalRangedAttackIntervalMultiplier); // 신규 일반 원거리 적의 사격 간격
            return runtime; // 원본과 분리한 출현 설정
        } // 함수 종료
        private static float ResolveAttackInterval(EarlyEnemySettings source, float rangedIntervalMultiplier) // 일반 원거리 적의 발사 간격 계산
        {
            bool normalRanged = !source.isEnhancedElite && (source.kind == EarlyEnemyKind.Shooter || source.kind == EarlyEnemyKind.Turret); // 일반 말벌과 개미귀신 판별
            return source.attackInterval * (normalRanged ? rangedIntervalMultiplier : 1f); // 전용 공격 주기와 조정된 사격 간격
        } // 함수 종료
        private static EarlyEnemySettings CopyEnemySettings(EarlyEnemySettings source, float healthMultiplier, float damageMultiplier) // 원본과 분리된 적 설정 복사
        { // 함수 시작
            return new EarlyEnemySettings // 원본과 분리된 출현 적 설정
            { // 설정 시작
                kind = source.kind, // 기존 행동 종류
                health = Mathf.Ceil(source.health * healthMultiplier), // 체력 배율과 올림
                damage = Mathf.CeilToInt(source.damage * damageMultiplier), // 피해 배율과 올림
                speedRatio = source.speedRatio, // 기존 이동 속도
                attackInterval = source.attackInterval, // 기존 공격 간격
                projectileCount = source.projectileCount, // 기존 투사체 수
                projectileWarningDuration = source.projectileWarningDuration, // 기존 사격 예고 시간
                projectileSpreadDegrees = source.projectileSpreadDegrees, // 기존 투사체 각도
                opposedProjectileFan = source.opposedProjectileFan, // 기존 양방향 사격 여부
                chargeWarningDuration = source.chargeWarningDuration, // 일반 돌진 예고 시간
                chargeDuration = source.chargeDuration, // 일반 돌진 지속 시간
                chargeSpeedMultiplier = source.chargeSpeedMultiplier, // 일반 돌진 속도 배율
                slowZoneRadius = source.slowZoneRadius, // 적 감속 지대 반경
                slowZoneMultiplier = source.slowZoneMultiplier, // 적 감속 지대 배율
                slowZoneDuration = source.slowZoneDuration, // 적 감속 지대 지속 시간
                knockbackDistanceMultiplier = source.knockbackDistanceMultiplier, // 적별 넉백 거리 배율
                elitePattern = source.elitePattern, // 전용 엘리트 행동 종류
                isEnhancedElite = source.isEnhancedElite, // 일반 적 강화형 엘리트 여부
                eliteSummonInterval = source.eliteSummonInterval, // 엘리트 소환 간격
                eliteSummonMaximum = source.eliteSummonMaximum, // 엘리트 소환 상한
                eliteSummonRadius = source.eliteSummonRadius, // 엘리트 소환 거리
                experience = source.experience, // 기존 경험치
                firstAppearance = source.firstAppearance, // 기존 최초 출현 시각
                color = source.color, // 기존 표시 색상
                enemySprite = source.enemySprite // 기존 적 이미지
            }; // 설정 종료
        } // 함수 종료
        private EarlyEnemySettings CreateEnhancedElite(EarlyEnemySettings source) // 기존 일반 적의 강화형 생성
        { // 함수 시작
            if (source == null || waveSettings == null) // 실제 일반 적과 강화 설정 확인
            { // 조건 시작
                return null; // 유효한 강화형 부재
            } // 조건 종료
            EarlyEnemySettings elite = CopyEnemySettings(source, waveSettings.EnhancedHealthMultiplier, waveSettings.EnhancedDamageMultiplier); // 기존 행동을 보존한 기본 강화
            elite.isEnhancedElite = true; // 실제 엘리트 처리
            elite.experience = enemies != null && enemies.Length > 3 && enemies[3] != null ? enemies[3].experience : 20; // 기존 엘리트 경험치
            Sprite sprite = waveSettings.GetEnhancedSprite(source.kind); // 실제 일반 적 종류의 강화형 이미지
            if (sprite != null) // 실제 강화형 이미지 확인
            { // 조건 시작
                elite.enemySprite = sprite; // 기획서 강화형 원본 이미지 적용
            } // 조건 종료
            return elite; // 실제 강화형 설정 반환
        } // 함수 종료
        private float ResolveSpawnDistance(Vector2 direction) // 화면 밖 출현 거리
        { // 함수 시작
            float minimum = Mathf.Max(2f, spawnDistance); // 기존 최소 출현 거리
            Camera camera = Camera.main; // 현재 주 카메라 조회
            if (camera == null || !camera.orthographic || camera.orthographicSize <= 0f || camera.aspect <= 0f) // 직교 카메라 유효성 확인
            { // 조건 시작
                return minimum; // 카메라 부재 시 기존 거리
            } // 조건 종료
            float margin = Mathf.Max(0f, spawnViewportMargin); // 화면 밖 여유 거리
            float horizontal = margin / (2f * camera.orthographicSize * camera.aspect); // 가로 뷰포트 여유
            float vertical = margin / (2f * camera.orthographicSize); // 세로 뷰포트 여유
            Vector3 origin = camera.WorldToViewportPoint(player.transform.position); // 플레이어 화면 위치
            Vector3 step = camera.WorldToViewportPoint(player.transform.position + (Vector3)direction) - origin; // 단위 방향 화면 변화
            float xExit = float.PositiveInfinity; // 가로 경계 거리 초기화
            float yExit = float.PositiveInfinity; // 세로 경계 거리 초기화
            if (step.x > 0.000001f) // 오른쪽 경계 방향 확인
            { // 조건 시작
                xExit = (1f + horizontal - origin.x) / step.x; // 오른쪽 화면 경계 거리
            } // 조건 종료
            else if (step.x < -0.000001f) // 왼쪽 경계 방향 확인
            { // 조건 시작
                xExit = (-horizontal - origin.x) / step.x; // 왼쪽 화면 경계 거리
            } // 조건 종료
            if (step.y > 0.000001f) // 위쪽 경계 방향 확인
            { // 조건 시작
                yExit = (1f + vertical - origin.y) / step.y; // 위쪽 화면 경계 거리
            } // 조건 종료
            else if (step.y < -0.000001f) // 아래쪽 경계 방향 확인
            { // 조건 시작
                yExit = (-vertical - origin.y) / step.y; // 아래쪽 화면 경계 거리
            } // 조건 종료
            float exit = Mathf.Min(xExit, yExit); // 가장 먼저 벗어나는 경계 거리
            if (float.IsInfinity(exit) || float.IsNaN(exit)) // 비정상 투영 확인
            { // 조건 시작
                return minimum; // 기존 거리 대체
            } // 조건 종료
            return Mathf.Max(minimum, Mathf.Max(0f, exit) + 0.01f); // 최소 거리와 화면 밖 여유 적용
        } // 함수 종료
        private void HandleEnemyDied(WeaponTarget target) // 적 처치 처리
        { // 함수 시작
            if (target == null || !targets.Remove(target)) // 등록 대상과 중복 사망 확인
            { // 조건 시작
                return; // 중복 사망 무시
            } // 조건 종료
            enemyScales.Remove(target); // 처치 적 능력치 추적 해제
            bool elite = eliteTargets.Remove(target); // 실제 엘리트 처치 여부
            bool summon = bossSummonTargets.Remove(target); // 무보상 소환 처치 여부
            eliteSummonTargets.Remove(target); // 처치된 엘리트 소환 적 집계 해제
            EnemyDied?.Invoke(elite, summon); // 실제 모든 적 처치 알림
            if (elite) // 엘리트 개별 처치 확인
            { // 조건 시작
                eliteRewards?.QueueReward(); // 선택 보상 대기열 추가
            } // 조건 종료
            if (!summon) // 보상 가능한 일반 적 또는 엘리트 확인
            { // 조건 시작
                RewardableEnemyDied?.Invoke(elite); // 실제 런 성과 한 번 기록
            } // 조건 종료
            activeEnemies = Mathf.Max(0, activeEnemies - 1); // 생존 적 감소
        } // 함수 종료
        public static bool ShouldDespawn(Vector3 position, Vector3 playerPosition, float distance, bool elite) // 거리 정리 조건
        { // 함수 시작
            float safeDistance = Mathf.Max(0.1f, distance); // 최소 정리 거리
            return !elite && (position - playerPosition).sqrMagnitude > safeDistance * safeDistance; // 일반 적 거리 초과 여부
        } // 함수 종료
        private void CleanupDistantEnemies() // 먼 일반 적 정리
        { // 함수 시작
            float cleanupDistance = ResolveCleanupDistance(); // 현재 화면의 안전 정리 거리
            for (int index = targets.Count - 1; index >= 0; index--) // 생존 적 역순 확인
            { // 반복 시작
                WeaponTarget target = targets[index]; // 현재 적 조회
                if (target == null) // 외부 제거 적 확인
                { // 조건 시작
                    enemyScales.Remove(target); // 외부 제거 적 능력치 추적 해제
                    eliteTargets.Remove(target); // 외부 제거 엘리트 정리
                    bossSummonTargets.Remove(target); // 외부 제거 소환 적 정리
                    eliteSummonTargets.Remove(target); // 외부 제거 엘리트 소환 적 정리
                    targets.RemoveAt(index); // 빈 대상 제거
                    activeEnemies = Mathf.Max(0, activeEnemies - 1); // 생존 수 보정
                    continue; // 다음 적 확인
                } // 조건 종료
                if (!ShouldDespawn(target.transform.position, player.transform.position, cleanupDistance, eliteTargets.Contains(target))) // 정리 조건 확인
                { // 조건 시작
                    continue; // 유지 대상 건너뛰기
                } // 조건 종료
                target.Died -= HandleEnemyDied; // 처치 수량 연결 해제
                enemyScales.Remove(target); // 거리 정리 적 능력치 추적 해제
                bossSummonTargets.Remove(target); // 거리 정리 소환 적 제외
                eliteSummonTargets.Remove(target); // 거리 정리 엘리트 소환 적 제외
                targets.RemoveAt(index); // 생존 목록 제거
                activeEnemies = Mathf.Max(0, activeEnemies - 1); // 생존 수 감소
                target.gameObject.SetActive(false); // 지연 파괴 전 보상과 공격 대상 해제
                Destroy(target.gameObject); // 보상 없이 적 제거
            } // 반복 종료
        } // 함수 종료
        private float ResolveCleanupDistance() // 생성 직후 정리 방지 거리
        { // 함수 시작
            float safeDistance = Mathf.Max(despawnDistance, Mathf.Max(2f, spawnDistance) + 0.1f); // 기존 정리 및 출현 거리
            Camera camera = Camera.main; // 현재 주 카메라 조회
            if (camera == null || !camera.orthographic || camera.orthographicSize <= 0f || camera.aspect <= 0f) // 직교 카메라 유효성 확인
            { // 조건 시작
                return safeDistance; // 카메라 부재 시 기본 거리
            } // 조건 종료
            Vector2 offset = camera.transform.position - player.transform.position; // 플레이어와 카메라 거리
            float margin = Mathf.Max(0f, spawnViewportMargin); // 화면 밖 여유 거리
            float halfHeight = camera.orthographicSize + margin; // 여유를 포함한 세로 반폭
            float halfWidth = camera.orthographicSize * camera.aspect + margin; // 여유를 포함한 가로 반폭
            float cornerDistance = Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight); // 여유 경계의 최장 거리
            float screenDistance = offset.magnitude + cornerDistance + 0.1f; // 화면 밖 생성 보존 거리
            return Mathf.Max(safeDistance, screenDistance); // 현재 화면을 포함한 정리 거리
        } // 함수 종료
        private void ProcessEliteSchedule() // 엘리트 일정과 동시 상한
        { // 함수 시작
            if (enemies == null || enemies.Length <= 3 || enemies[3] == null) // 엘리트 설정 확인
            { // 조건 시작
                return; // 설정 부재 시 일정 유지
            } // 조건 종료
            int laterCount = laterEliteAppearanceTimes == null ? 0 : laterEliteAppearanceTimes.Length; // 후속 회차 수
            while (nextEliteRound <= laterCount) // 남은 일정 순회
            { // 반복 시작
                float appearance = nextEliteRound == 0 ? enemies[3].firstAppearance : laterEliteAppearanceTimes[nextEliteRound - 1]; // 현재 회차의 출현 시각
                if (elapsed < appearance) // 다음 회차 시각 확인
                { // 조건 시작
                    break; // 미래 일정 대기
                } // 조건 종료
                pendingEliteRounds.Enqueue(nextEliteRound); // 도달한 회차 보류
                nextEliteRound++; // 다음 회차 선택
            } // 반복 종료
            int concurrentLimit = elapsed >= secondEliteConcurrentTime ? 2 : 1; // 임시 시점별 동시 상한
            if (pendingEliteRounds.Count == 0 || eliteTargets.Count >= concurrentLimit || !HasSpawnCapacity) // 대기 회차와 엘리트 동시 상한 확인
            { // 조건 시작
                return; // 자리 확보 전 대기
            } // 조건 종료
            int round = pendingEliteRounds.Dequeue(); // 가장 오래된 회차 소비
            EarlyEnemySettings[] additionalRounds = waveSettings == null ? null : waveSettings.AdditionalEliteRounds; // 조정 가능한 후속 회차
            EarlyEnemySettings selected = round > 0 && additionalRounds != null && round - 1 < additionalRounds.Length ? additionalRounds[round - 1] : null; // 해당 후속 회차 설정
            float enhancedChance = waveSettings == null ? 0f : waveSettings.EnhancedEliteChance; // 실제 강화형 시험 확률
            if (round > 0 && enhancedChance > 0f && (enhancedChance >= 1f || UnityEngine.Random.value < enhancedChance)) // 후속 회차 강화형 추첨
            { // 조건 시작
                EarlyEnemySettings enhanced = CreateEnhancedElite(SelectNormalEnemy()); // 현재 해금된 일반 적의 강화형
                if (enhanced != null) // 실제 강화형 생성 확인
                { // 조건 시작
                    Spawn(enhanced); // 기존 일정과 상한을 따르는 강화형 출현
                    return; // 전용형 중복 출현 방지
                } // 조건 종료
            } // 조건 종료
            Spawn(selected != null && selected.kind == EarlyEnemyKind.Elite ? selected : enemies[3]); // 유효한 전용 엘리트 또는 기존 기본 엘리트 출현
        } // 함수 종료
    } // 형식 종료
} // 이름 공간 종료
