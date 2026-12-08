using System; // 실제 예외 형식
using System.Collections.Generic;
using System.Collections; // 실제 시험 코루틴
using System.Reflection; // 실제 출현기 내부 조회
using Unity.Profiling; // Unity Profiler 물리 구간 측정
using ProjectEpsilon.Combat; // 실제 적 전투 대상
using ProjectEpsilon.Core; // 실제 게임 상태
using ProjectEpsilon.Enemies; // 실제 적과 출현기
using ProjectEpsilon.Player; // 실제 플레이어 이동
using UnityEditor; // 실제 Unity 배치 제어
using UnityEditor.SceneManagement; // 실제 게임 씬 열기
using UnityEngine; // Unity 기능

namespace ProjectEpsilon.Editor // 실제 배치 시험 영역
{
    [InitializeOnLoad] // 도메인 재시작 연결
    public static class AutomatedEnemyWaveStagesVerification // 구간별 실제 적 출현 검증
    {
        private const string ActiveKey = "EpsilonEnemyWaveStagesVerification"; // 실제 시험 진행 표식
        private static bool injected; // 실제 실행기 생성 여부
        private static double started; // 실제 시험 시작 시각
        private static bool diagnosed; // 시험 대기 상태 기록 여부

        static AutomatedEnemyWaveStagesVerification() // 실제 도메인 재시작 처리
        {
            if (SessionState.GetBool(ActiveKey, false)) // 실제 진행 상태 확인
            {
                EditorApplication.update += Tick; // 실제 플레이 감시 연결
            }
        }

        public static void Run() // 실제 Unity 배치 진입
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Game.unity"); // 실제 게임 씬 열기
            SessionState.SetBool(ActiveKey, true); // 실제 시험 진행 기록
            EditorApplication.update -= Tick; // 기존 감시 제거
            EditorApplication.update += Tick; // 실제 시작 감시 연결
            EditorApplication.isPlaying = true; // 실제 플레이 시작
        }

        private static void Tick() // 실제 게임 초기화 감시
        {
            if (!EditorApplication.isPlaying) // 실제 플레이 진입 확인
            {
                return; // 실제 플레이 대기
            }
            if (started <= 0d) // 실제 시작 시각 확인
            {
                started = EditorApplication.timeSinceStartup; // 실제 시작 시각 저장
            }
            if (EditorApplication.timeSinceStartup - started > 120d) // 실제 시험 시간 제한
            {
                Finish(1, "Timed out."); // 시간 초과 기록
                return; // 추가 처리 차단
            }
            if (!diagnosed && EditorApplication.timeSinceStartup - started > 5d) // 초기화 지연 진단 시점
            { // 조건 시작
                diagnosed = true; // 중복 진단 방지
                var selection = UnityEngine.Object.FindFirstObjectByType<ProjectEpsilon.Progression.StartingWeaponSelection>(); // 시작 선택기 조회
                var frontend = ProjectEpsilon.UI.RunFrontendController.Instance; // 시작 화면 조회
                var panel = UnityEngine.Object.FindFirstObjectByType<ProjectEpsilon.UI.LevelUpPanelController>(FindObjectsInactive.Include); // 포탑 선택 화면 조회
                var field = typeof(ProjectEpsilon.UI.LevelUpPanelController).GetField("candidateButton01", BindingFlags.Instance | BindingFlags.NonPublic); // 첫 후보 버튼 필드 조회
                var button = field == null || panel == null ? null : field.GetValue(panel) as UnityEngine.UI.Button; // 실제 첫 후보 버튼 조회
                Debug.Log($"[EnemyWaveStartDiagnostic] state={GameManager.Instance?.CurrentState}, frontend={frontend?.Stage}, selecting={selection?.IsSelecting}, button={button != null}, active={button?.IsActive()}, interactable={button?.interactable}, injected={injected}, time={Time.time:F2}"); // 실제 시작 상태 기록
            } // 조건 종료
            if (StartingWeaponBatchHelper.HandleStartingSelection() || injected) // 실제 시작 선택과 실행 여부 확인
            {
                return; // 실제 전투와 시험 결과 대기
            }
            SnakeMovement player = UnityEngine.Object.FindFirstObjectByType<SnakeMovement>(); // 실제 플레이어 조회
            if (player == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying || Time.time < 0.35f) // 실제 전투 초기화 확인
            {
                return; // 실제 씬 구성 대기
            }
            injected = true; // 중복 실행 차단
            player.gameObject.AddComponent<EnemyWaveStagesVerificationRunner>(); // 실제 구간 시험 실행
        }

        public static void Finish(int code, string message) // 실제 시험 결과와 종료
        {
            SessionState.SetBool(ActiveKey, false); // 실제 시험 표식 제거
            EditorApplication.update -= Tick; // 실제 감시 연결 해제
            Debug.Log($"[EnemyWaveStagesVerification] {(code == 0 ? "PASS" : "FAIL")}: {message}"); // 실제 시험 결과 기록
            EditorApplication.Exit(code); // 실제 종료 코드 반환
        }
    }

    public sealed class EnemyWaveStagesVerificationRunner : MonoBehaviour // 실제 출현 구간 시험 실행기
    {
        private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic; // 실제 내부 필드 범위
        private const int SharedEnemyLimit = 2000; // 전체 적 동시 상한 기대값
        private const float ExpectedEnemyHealthScale = 1.28f; // 직전 체력 배율 1.6의 80%

        private IEnumerator Start() // 실제 출현 데이터와 경계 검증
        {
            EarlyEnemyWaveSpawner spawner = UnityEngine.Object.FindFirstObjectByType<EarlyEnemyWaveSpawner>(); // 실제 적 출현기
            ScriptableObject data = Resources.Load<ScriptableObject>("EnemyWaveSettings"); // 실제 구간별 데이터 에셋
            Require(spawner != null && data != null, "Adjustable enemy wave settings are missing."); // 실제 출현기와 데이터 확인
            spawner.enabled = false; // 자연 적 출현 중지
            GetComponent<SnakeMovement>().enabled = false; // 실제 머리 이동 중지
            SnakeWeaponManager weapons = UnityEngine.Object.FindFirstObjectByType<SnakeWeaponManager>(); // 실제 포탑 관리자
            if (weapons != null) // 실제 포탑 관리자 확인
            {
                weapons.enabled = false; // 시험 적 자동 처치 차단
            }
            FieldInfo elapsed = typeof(EarlyEnemyWaveSpawner).GetField("elapsed", Private); // 실제 출현 경과 시간 필드
            FieldInfo enemyField = typeof(EarlyEnemyWaveSpawner).GetField("enemies", Private); // 실제 원본 적 설정
            MethodInfo spawn = typeof(EarlyEnemyWaveSpawner).GetMethod("SpawnAt", Private); // 실제 적 생성 경로
            Require(elapsed != null && enemyField != null && spawn != null, "Actual wave fixtures missing."); // 실제 시험 구성 확인
            EarlyEnemySettings[] enemies = enemyField.GetValue(spawner) as EarlyEnemySettings[]; // 실제 원본 적 목록
            Require(enemies != null && enemies.Length >= 4 && enemies[0] != null && enemies[3] != null, "Actual base enemies missing."); // 실제 일반 적과 엘리트 확인
            float[] times = { 0f, 299.99f, 300f, 599.99f, 600f, 899.99f, 900f, 1080f, 1140f, 1200f }; // 실제 구간 경계 시각
            float[] intervals = { 1.3f, 0.94f, 0.85f, 0.57f, 0.5f, 0.356f, 0.32f, 0.24f, 0.24f, 0.24f }; // 실제 기대 생성 간격
            int[] limits = { 40, 88, 100, 196, 220, 332, 360, 500, 500, 500 }; // 실제 일반 적 최대 상한
            float[] health = { 1f, 1.233544f, 1.3f, 1.686579f, 1.8f, 2.341027f, 2.5f, 3.1f, 3.340659f, 3.6f }; // 실제 체력 배율
            float[] damage = { 1f, 1.047719f, 1.06f, 1.123531f, 1.14f, 1.219322f, 1.24f, 1.32f, 1.359412f, 1.4f }; // 실제 공격 배율
            float[] rangedCadence = { 1f, 1f, 1f, 1f, 1f, 1f, 1.15f, 1.25f, 1.25f, 1.25f }; // 구간별 일반 원거리 사격 간격
            EnemyWaveSettings wave = data as EnemyWaveSettings; // 실제 웨이브 설정 조회
            Require(wave != null, "Actual wave settings have an unexpected type."); // 실제 설정 형식 확인
            EnemyWavePacing? firstMinute = wave.SampleMinute(0); // 시작 분의 실제 설정
            Require(firstMinute.HasValue, "Starting wave pacing is missing."); // 시작 설정 존재 확인
            float previousHealth = firstMinute.Value.HealthMultiplier; // 이전 분 체력 배율
            float previousDamage = firstMinute.Value.DamageMultiplier; // 이전 분 공격력 배율
            float previousHealthGain = 0f; // 이전 분 체력 증가폭
            float previousDamageGain = 0f; // 이전 분 공격력 증가폭
            for (int minute = 1; minute <= 20; minute++) // 모든 경과 분 순회
            { // 반복 시작
                EnemyWavePacing? sample = wave.SampleMinute(minute); // 실제 분별 설정 조회
                Require(sample.HasValue, "Missing minute pacing: " + minute); // 분별 설정 존재 확인
                float healthGain = sample.Value.HealthMultiplier - previousHealth; // 현재 분 체력 증가폭
                float damageGain = sample.Value.DamageMultiplier - previousDamage; // 현재 분 공격력 증가폭
                Require(healthGain > 0f && damageGain > 0f && healthGain + 0.0001f >= previousHealthGain && damageGain + 0.0001f >= previousDamageGain, "Enemy growth did not accelerate at minute " + minute); // 매분 상승과 증가폭 확인
                previousHealth = sample.Value.HealthMultiplier; // 현재 체력 배율 저장
                previousDamage = sample.Value.DamageMultiplier; // 현재 공격력 배율 저장
                previousHealthGain = healthGain; // 현재 체력 증가폭 저장
                previousDamageGain = damageGain; // 현재 공격력 증가폭 저장
            } // 반복 종료
            Require(Mathf.Approximately(wave.EnemyHealthScale, ExpectedEnemyHealthScale), "일반 적과 정예의 최종 체력 20% 감소 누락"); // 실제 웨이브 데이터의 최대 체력 배율 확인
            Require(Mathf.CeilToInt(25f * wave.SampleMinute(19).Value.HealthMultiplier) == 113, "최종 배율 적용 전 19분 병정개미 체력은 113이어야 합니다."); // 분별 성장의 기준 체력 확인
            for (int index = 0; index < times.Length; index++) // 실제 구간 경계 순회
            {
                float expectedHealth = 1f + (health[index] - 1f) * 1.5f; // 기존 체력 증가량의 1.5배
                float expectedDamage = 1f + (damage[index] - 1f) * 1.5f; // 기존 공격력 증가량의 1.5배
                elapsed.SetValue(spawner, times[index]); // 실제 경계 시각 통제
                Require(Mathf.Abs(ReadFloat(spawner, "CurrentSpawnInterval") - intervals[index] / 3f) < 0.0001f && ReadInt(spawner, "CurrentNormalEnemyLimit") == limits[index] * 4, "세 배 출현 시도 간격 또는 기존 상한 불일치 " + times[index]); // 모든 구간의 세 배 시도 빈도와 기존 상한 확인
                Require(Mathf.Abs(ReadFloat(spawner, "CurrentNormalHealthMultiplier") - expectedHealth) < 0.001f && Mathf.Abs(ReadFloat(spawner, "CurrentNormalDamageMultiplier") - expectedDamage) < 0.001f, "구간별 적 능력치 배율 불일치 " + times[index]); // 실제 구간별 성장 배율 확인
                Require(Mathf.Approximately(ReadFloat(spawner, "CurrentNormalRangedAttackIntervalMultiplier"), rangedCadence[index]), "Ranged attack interval changed outside its configured stage."); // 초반 유지와 후반 배율 확인
                WeaponTarget target = spawn.Invoke(spawner, new object[] { enemies[0], new Vector3(100f + index * 3f, 100f, 0f), false }) as WeaponTarget; // 실제 일반 적 생성
                Require(target != null && Mathf.Approximately(target.MaximumHealth, ExpectedEnemyHealthScale * Mathf.Ceil(enemies[0].health * expectedHealth)), "출현 적의 감소된 최대 체력 불일치 " + times[index]); // 올림 후 최종 체력 배율 확인
                FieldInfo behaviourSettings = typeof(EarlyEnemyBehaviour).GetField("settings", Private); // 실제 생성 적 행동 설정
                EarlyEnemySettings actual = behaviourSettings == null ? null : behaviourSettings.GetValue(target.GetComponent<EarlyEnemyBehaviour>()) as EarlyEnemySettings; // 실제 생성 적 능력치
                Require(actual != null && actual.damage == Mathf.CeilToInt(enemies[0].damage * expectedDamage), "Actual spawned enemy damage mismatch at " + times[index]); // 실제 공격 배율과 올림 확인
                target.gameObject.SetActive(false); // 시험 적 후속 충돌 차단
                Destroy(target.gameObject); // 실제 시험 적 제거
            }
            Require(Mathf.Approximately(enemies[0].health, 25f) && enemies[0].damage == 10, "Wave scaling mutated the shared base enemy settings."); // 원본 능력치 보존 확인
            elapsed.SetValue(spawner, 900f);
            WeaponTarget elite = spawn.Invoke(spawner, new object[] { enemies[3], new Vector3(150f, 100f, 0f), false }) as WeaponTarget; // 실제 엘리트 생성
            Require(elite != null && Mathf.Approximately(elite.MaximumHealth, ExpectedEnemyHealthScale * Mathf.Ceil(enemies[3].health * 3.25f)), "정예의 감소된 최대 체력 불일치"); // 출현 정예의 체력 확인
            elite.TakeDamage(elite.MaximumHealth * 0.5f); // 엘리트 체력 절반 감소
            elapsed.SetValue(spawner, 960f); // 다음 분 경계 이동
            MethodInfo refresh = typeof(EarlyEnemyWaveSpawner).GetMethod("RefreshEnemyScaling", Private); // 실제 생존 적 갱신 경로
            Require(refresh != null, "Retroactive minute scaling is missing."); // 분 단위 소급 갱신 존재 확인
            refresh.Invoke(spawner, null); // 실제 생존 적 능력치 갱신
            Require(Mathf.Approximately(elite.MaximumHealth, ExpectedEnemyHealthScale * Mathf.Ceil(enemies[3].health * 3.5287645f)) && Mathf.Approximately(elite.CurrentHealth, elite.MaximumHealth * 0.5f), "Retroactive elite scaling did not preserve health ratio."); // 기존 체력 비율과 증가 확인
            elapsed.SetValue(spawner, 0f); // 신규 적의 시작 시각 설정
            WeaponTarget normal = spawn.Invoke(spawner, new object[] { enemies[0], new Vector3(160f, 100f, 0f), false }) as WeaponTarget; // 시작 시각의 일반 적 생성
            normal.TakeDamage(normal.MaximumHealth * 0.4f); // 기존 일반 적의 체력 감소
            refresh.Invoke(spawner, null); // 시작 분 적용
            elapsed.SetValue(spawner, 60f); // 첫 분 경계 이동
            refresh.Invoke(spawner, null); // 생존 적 소급 갱신
            float minuteHealth = ExpectedEnemyHealthScale * Mathf.Ceil(enemies[0].health * 1.080811f); // 첫 분의 일반 적 최대 체력
            int minuteDamage = Mathf.CeilToInt(enemies[0].damage * 1.017583f); // 첫 분의 일반 적 공격력
            EarlyEnemySettings normalRuntime = typeof(EarlyEnemyBehaviour).GetField("settings", Private).GetValue(normal.GetComponent<EarlyEnemyBehaviour>()) as EarlyEnemySettings; // 생존 적의 실제 공격 설정
            Require(Mathf.Approximately(normal.MaximumHealth, minuteHealth) && Mathf.Approximately(normal.CurrentHealth, minuteHealth * 0.6f), "Retroactive normal scaling lost its health ratio."); // 일반 적 체력 비율 확인
            Require(normalRuntime != null && normalRuntime.damage == minuteDamage && Mathf.Approximately(normalRuntime.speedRatio, enemies[0].speedRatio), "Retroactive damage or movement speed mismatch."); // 기존 적 공격력과 속도 확인
            WeaponTarget newNormal = spawn.Invoke(spawner, new object[] { enemies[0], new Vector3(165f, 100f, 0f), false }) as WeaponTarget; // 같은 분의 신규 일반 적 생성
            Require(Mathf.Approximately(newNormal.MaximumHealth, normal.MaximumHealth), "New and existing normal enemies use different scaling."); // 기존 적과 신규 적 배율 일치 확인
            normal.TakeDamage(normal.MaximumHealth * 10f); // 기존 일반 적 처치
            elapsed.SetValue(spawner, 120f); // 다음 분 경계 이동
            refresh.Invoke(spawner, null); // 사망 이후 재갱신
            Require(!normal.IsAlive && Mathf.Approximately(enemies[0].health, 25f) && enemies[0].damage == 10, "Scaling revived a dead enemy or changed base data."); // 사망 상태와 원본 보존 확인
            elapsed.SetValue(spawner, 899f); // 후반 경계 직전의 기존 원거리 적
            WeaponTarget shooter = spawn.Invoke(spawner, new object[] { enemies[2], new Vector3(170f, 100f, 0f), false }) as WeaponTarget; // 실제 말벌 생성
            Require(shooter != null, "Could not spawn the ranged cadence fixture."); // 시험 적 생성 확인
            var shooterRuntime = (EarlyEnemySettings)typeof(EarlyEnemyBehaviour).GetField("settings", Private).GetValue(shooter.GetComponent<EarlyEnemyBehaviour>()); // 기존 말벌의 실제 설정
            float baseInterval = enemies[2].attackInterval; // 원본 사격 간격
            Require(Mathf.Approximately(shooterRuntime.attackInterval, baseInterval), "Pre-15-minute firing cadence was modified."); // 15분 이전 사격 확인
            elapsed.SetValue(spawner, 900f); // 사격 조정 적용 경계
            refresh.Invoke(spawner, null); // 기존 말벌의 다음 공격 주기 갱신
            var initialCadence = Mathf.Approximately(shooterRuntime.attackInterval, baseInterval * 1.15f); // 15분 소급 간격 확인
            elapsed.SetValue(spawner, 1080f); // 두 번째 후반 사격 조정 경계
            refresh.Invoke(spawner, null); // 기존 원거리 적의 다음 공격 주기 갱신
            Require(initialCadence && Mathf.Approximately(shooterRuntime.attackInterval, baseInterval * 1.25f) && enemies[2].attackInterval == baseInterval, "Ranged cadence did not update from the existing enemy's base interval."); // 누적 배율과 원본 오염 방지
            shooter.gameObject.SetActive(false); // 상한 시험 전에 사격 중지
            Destroy(shooter.gameObject); // 원거리 시험 대상 제거
            Debug.Log("[EnemyWaveCheckpoint] 분별 성장과 체력 비율 확인 완료"); // 성장 검증 도달 기록
            yield return null; // 실제 제거 프레임 대기
            yield return VerifySprinter(spawner, wave, elapsed, spawn); // 실제 질주딱정벌레와 출현 주기 확인
            elapsed.SetValue(spawner, 1080f);
            Debug.Log($"[EnemyWaveCheckpoint] {SharedEnemyLimit}마리 생성 시작"); // 대량 생성 시작 기록
            VerifySharedCapacity(spawner);
            Debug.Log($"[EnemyWaveCheckpoint] {SharedEnemyLimit}마리와 정예 대기 확인 완료: {spawner.ActiveEnemies}"); // 상한 검증 완료 기록
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-epsilonPhysicsProfile") >= 0) // 동일 조건의 물리 비교 시험 여부
            { // 조건 시작
                yield return ProfileEnemyContacts(); // 실제 적 충돌을 켜고 끈 고정 스텝 비교
                AutomatedEnemyWaveStagesVerification.Finish(0, "Actual wave boundaries, shared cap, and controlled Unity physics profiling passed."); // 물리 비교 검증 종료
                yield break; // 별도 프레임 시험 생략
            } // 조건 종료
            SnakeInvulnerability protection = GetComponent<SnakeInvulnerability>(); // 스트레스 시험용 무적 조회
            if (protection != null) // 무적 구성 확인
            { // 조건 시작
                protection.StartInvulnerability(120f, false); // 측정 중 체력 손실 방지
            } // 조건 종료
            const int sampleCount = 30; // 실제 프레임 표본 수
            double[] frameMilliseconds = new double[sampleCount]; // 실제 프레임 간격 보관
            int minimumEnemies = spawner.ActiveEnemies; // 측정 중 최소 적 수
            int maximumEnemies = spawner.ActiveEnemies; // 측정 중 최대 적 수
            double previous = Time.realtimeSinceStartupAsDouble; // 첫 실시간 기준
            for (int frame = 0; frame < sampleCount; frame++) // 실제 프레임 측정 반복
            { // 반복 시작
                yield return null; // 실제 적 행동 프레임 진행
                double current = Time.realtimeSinceStartupAsDouble; // 현재 실시간 조회
                frameMilliseconds[frame] = (current - previous) * 1000d; // 프레임 간격 밀리초 기록
                previous = current; // 다음 프레임 기준 갱신
                minimumEnemies = Mathf.Min(minimumEnemies, spawner.ActiveEnemies); // 실제 최소 적 수 갱신
                maximumEnemies = Mathf.Max(maximumEnemies, spawner.ActiveEnemies); // 실제 최대 적 수 갱신
                if ((frame + 1) % 15 == 0) // 측정 진행 상태 확인
                { // 조건 시작
                    Debug.Log($"[EnemyWaveCheckpoint] 측정 프레임 {frame + 1}/{sampleCount}, 상태={GameManager.Instance?.CurrentState}"); // 장시간 측정 진행 기록
                } // 조건 종료
            } // 반복 종료
            Array.Sort(frameMilliseconds); // 프레임 간격 백분위 정렬
            Require(maximumEnemies <= SharedEnemyLimit, "검증 중 실제 적 수가 동시 상한을 넘었습니다."); // 측정 중 전체 상한 확인
            double median = (frameMilliseconds[(sampleCount - 1) / 2] + frameMilliseconds[sampleCount / 2]) / 2d; // 짝수 표본 중앙값
            double percentile95 = frameMilliseconds[Mathf.CeilToInt(sampleCount * 0.95f) - 1]; // 최근접 순위 95백분위
            Debug.Log($"[EnemyCapFrameSample] frames={sampleCount}, enemies={minimumEnemies}-{maximumEnemies}, p50={median:F2}ms, p95={percentile95:F2}ms, graphics={SystemInfo.graphicsDeviceType}, weapons=disabled, player=stationary"); // 비대화형 프레임과 실제 그래픽 장치 기록
            AutomatedEnemyWaveStagesVerification.Finish(0, "Actual adjustable wave boundaries, spawn settings, minute scaling and retroactive elite health passed."); // 실제 전체 성공 기록
        }

        private IEnumerator VerifySprinter(EarlyEnemyWaveSpawner spawner, EnemyWaveSettings wave, FieldInfo elapsed, MethodInfo spawn) // 빠른 적과 고빈도 출현 검증
        { // 함수 시작
            EarlyEnemySettings sprinter = Array.Find(wave.AdditionalEnemies, enemy => enemy.kind == EarlyEnemyKind.Sprinter); // 질주딱정벌레 데이터 조회
            Require(sprinter != null && sprinter.enemySprite != null && sprinter.firstAppearance == 60f, "질주딱정벌레의 1분 출현 또는 그림 누락"); // 최초 출현과 스프라이트 확인
            MethodInfo weight = typeof(EarlyEnemyWaveSpawner).GetMethod("NormalSpawnWeight", Private); // 실제 적 추첨 가중치 조회
            elapsed.SetValue(spawner, 59.99f); // 질주딱정벌레 출현 직전 시각
            Require((float)weight.Invoke(spawner, new object[] { sprinter }) == 0f, "1분 전에 질주딱정벌레가 추첨됐습니다."); // 출현 전 가중치 차단 확인
            elapsed.SetValue(spawner, 60f); // 새 적 출현 구간 선택
            Require((float)weight.Invoke(spawner, new object[] { sprinter }) == 8f && wave.Resolve(60f).GetSpawnWeight(EarlyEnemyKind.Shooter) == 0f && wave.Resolve(120f).GetSpawnWeight(sprinter.kind) == 8f, "1분부터의 질주딱정벌레 추첨 비율 불일치"); // 첫 두 구간의 8% 출현 확인
            WeaponTarget target = (WeaponTarget)spawn.Invoke(spawner, new object[] { sprinter, transform.position + Vector3.right * 15f, false }); // 실제 질주딱정벌레 배치
            Require(target != null && target.GetComponent<SpriteRenderer>().sprite == sprinter.enemySprite, "질주딱정벌레가 전용 그림으로 출현하지 않았습니다."); // 출현 시 실제 그림 확인
            yield return new WaitForFixedUpdate(); // 첫 물리 이동 대기
            float initialDistance = Vector2.Distance(target.transform.position, transform.position); // 머리까지 시작 거리
            float initialTime = Time.fixedTime; // 이동 측정 시작 시각
            for (int step = 0; step < 20; step++) // 머리 추적 속도의 물리 표본 수집
            { // 반복 시작
                yield return new WaitForFixedUpdate(); // 물리 이동 대기
            } // 반복 종료
            float speed = (initialDistance - Vector2.Distance(target.transform.position, transform.position)) / (Time.fixedTime - initialTime); // 실제 머리 접근 속도
            Require(Mathf.Abs(speed - GetComponent<SnakeMovement>().BaseMoveSpeed * 0.6f) < 0.05f, "질주딱정벌레의 실제 머리 추적 속도 불일치: " + speed); // 기존 실제 추적 속도의 절반 확인
            spawner.RemoveBossSummon(target); // 시험 적 정리
            VerifyNormalSpawnDirections(spawner); // 진행 방향 기준 사방과 정면 가중치 확인

            MethodInfo spawnWave = typeof(EarlyEnemyWaveSpawner).GetMethod("SpawnNormalWave", Private); // 고빈도 출현 처리 조회
            FieldInfo nextSpawn = typeof(EarlyEnemyWaveSpawner).GetField("nextSpawn", Private); // 다음 출현 시각 조회
            Require(spawnWave != null && nextSpawn != null, "일반 웨이브 실행 경로 누락"); // 실제 웨이브 검증 경로 확인
            var previous = new HashSet<WeaponTarget>(UnityEngine.Object.FindObjectsByType<WeaponTarget>(FindObjectsSortMode.None)); // 이전 시험 대상 보관
            const float start = 1081f; // 18분 이후 출현 계측 시작
            elapsed.SetValue(spawner, start); // 후기 웨이브의 기준 시각
            float interval = spawner.CurrentSpawnInterval; // 후기 웨이브의 시도 간격
            int skipped = 0; // 출현에 실패한 시도 횟수
            UnityEngine.Random.State originalRandomState = UnityEngine.Random.state; // 시험 전 난수 상태 보관
            for (int attempt = 0; attempt < 64; attempt++) // 난수별 실제 출현 시도 확인
            { // 반복 시작
                UnityEngine.Random.InitState(9030 + attempt); // 재현 가능한 시도별 난수 초기화
                UnityEngine.Random.State rollStart = UnityEngine.Random.state; // 첫 난수 직전 상태 저장
                bool shouldSpawn = UnityEngine.Random.value < 0.9f; // 성공 확률 90%의 기대 판정
                UnityEngine.Random.state = rollStart; // 실제 출현기에 같은 난수 제공
                int before = spawner.ActiveEnemies; // 시도 직전 관리 적 수
                nextSpawn.SetValue(spawner, start); // 일반 적 출현 한 번 예약
                spawnWave.Invoke(spawner, null); // 시도 성공 또는 건너뛰기 실행
                Require(spawner.ActiveEnemies - before == (shouldSpawn ? 1 : 0), "일반 적 출현 확률 90% 판정 불일치: " + attempt); // 기대 출현과 실제 적 수 비교
                Require(Mathf.Abs((float)nextSpawn.GetValue(spawner) - (start + interval)) < 0.001f, "실패한 출현 시도가 정상 간격을 소비하지 않았습니다."); // 성공과 실패 모두 한 번의 예약 소비 확인
                skipped += shouldSpawn ? 0 : 1; // 실패 시도 횟수 기록
            } // 반복 종료
            UnityEngine.Random.state = originalRandomState; // 시험 전 난수 상태 복구
            Require(skipped > 0 && skipped < 64, "시험 표본에 출현 성공과 실패가 모두 있어야 합니다."); // 두 판정의 시험 포함 확인
            nextSpawn.SetValue(spawner, start); // 낮은 프레임률 시나리오 초기화
            for (int frame = 0; frame < 10; frame++) // 초당 10프레임으로 시도 누적 재현
            { // 반복 시작
                elapsed.SetValue(spawner, start + frame / 10f); // 프레임별 경과 시간 입력
                spawnWave.Invoke(spawner, null); // 실제 일반 적 출현 처리
            } // 반복 종료
            Require(Mathf.Abs((float)nextSpawn.GetValue(spawner) - (start + 12f * interval)) < 0.003f, "낮은 프레임률에서 일반 적 생성 시도가 누락됐습니다."); // 열 프레임의 출현 시도 열두 번 확인
            foreach (WeaponTarget spawned in UnityEngine.Object.FindObjectsByType<WeaponTarget>(FindObjectsSortMode.None)) // 이번 출현 표본 순회
            { // 반복 시작
                if (!previous.Contains(spawned)) // 이번 시험에서 늘어난 적 확인
                { // 조건 시작
                    spawner.RemoveBossSummon(spawned); // 누적 출현 시험 대상 제거
                } // 조건 종료
            } // 반복 종료
            Debug.Log($"[EnemyWaveCheckpoint] 질주딱정벌레 속도 {speed:F2}, 출현 시도 64회 중 건너뛰기 {skipped}회, 10프레임에서 시도 12회 확인"); // 실제 이동과 출현 시도 결과 기록
        } // 함수 종료

        private void VerifyNormalSpawnDirections(EarlyEnemyWaveSpawner spawner) // 방향이 다른 두 경우의 전방 가중치 확인
        { // 함수 시작
            MethodInfo selectDirection = typeof(EarlyEnemyWaveSpawner).GetMethod("TakeNormalSpawnDirection", Private); // 실제 웨이브 방향 추첨 조회
            MethodInfo resolveDistance = typeof(EarlyEnemyWaveSpawner).GetMethod("ResolveSpawnDistance", Private); // 실제 화면 밖 출현 거리 조회
            FieldInfo nextSide = typeof(EarlyEnemyWaveSpawner).GetField("nextNormalSpawnSide", Private); // 기존 방향 묶음의 진행 위치
            Require(selectDirection != null && resolveDistance != null && nextSide != null, "일반 적의 방향 추첨 경로 누락"); // 실제 방향과 거리 경로 확인
            nextSide.SetValue(spawner, 5); // 초반 출현이 소비한 묶음 이후의 새 추첨부터 검증
            Quaternion restore = transform.rotation; // 플레이어 원래 방향 보관
            foreach (float heading in new[] { 0f, 90f }) // 북쪽과 왼쪽을 보는 경우 검증
            { // 반복 시작
                transform.rotation = Quaternion.Euler(0f, 0f, heading); // 현재 플레이어 진행 방향 변경
                int[] counts = new int[4]; // 전방·측면·후방별 생성 횟수
                for (int index = 0; index < 5; index++) // 한 차례의 방향 추첨 확인
                { // 반복 시작
                    Vector2 direction = (Vector2)selectDirection.Invoke(spawner, null); // 실제 일반 적 출현 방향
                    int side = (Mathf.RoundToInt(Vector2.SignedAngle(transform.up, direction) / 90f) + 4) % 4; // 플레이어 기준 사방 번호
                    counts[side]++; // 현재 방향의 출현 횟수 증가
                    float distance = (float)resolveDistance.Invoke(spawner, new object[] { direction }); // 화면 밖까지의 실제 출현 거리
                    Vector3 viewport = Camera.main.WorldToViewportPoint(transform.position + (Vector3)(direction * distance)); // 출현 지점의 화면 좌표
                    Require(viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f, "일반 적 출현이 화면 안으로 들어왔습니다."); // 네 방향 모두 화면 밖 확인
                } // 반복 종료
                Require(counts[0] == 2 && counts[1] == 1 && counts[2] == 1 && counts[3] == 1, "정면 두 마리와 나머지 세 방향 한 마리씩의 배치 불일치"); // 정면 40%와 나머지 각 20% 확인
            } // 반복 종료
            transform.rotation = restore; // 플레이어 원래 방향 복원
        } // 함수 종료

        private static IEnumerator ProfileEnemyContacts() // 동시 상한까지 배치한 적의 물리 비용 비교
        { // 함수 시작
            int enemyLayer = LayerMask.NameToLayer("EnemyContact"); // 정식 적 전용 레이어 조회
            bool hasProjectLayer = enemyLayer >= 0; // 프로젝트 레이어 등록 확인
            if (!hasProjectLayer) // 기존 프로젝트의 시험 준비
            { // 조건 시작
                enemyLayer = 8; // 미사용 시험 레이어
            } // 조건 종료
            EarlyEnemyBehaviour[] enemies = UnityEngine.Object.FindObjectsByType<EarlyEnemyBehaviour>(FindObjectsSortMode.None); // 실제 생성된 모든 적
            Require(enemies.Length == SharedEnemyLimit, "물리 계측의 실제 적 수가 동시 상한과 다릅니다."); // 물리 시험 대상 숫자 확인
            bool originalIgnore = Physics2D.GetIgnoreLayerCollision(enemyLayer, enemyLayer); // 원래 레이어 설정 저장
            if (hasProjectLayer) // 최적화 코드가 반영된 프로젝트 확인
            { // 조건 시작
                Require(originalIgnore, "Enemy-to-enemy collision should be disabled in project settings."); // 제품 설정 적용 여부 확인
            } // 조건 종료
            var simulationMode = Physics2D.simulationMode; // 원래 물리 실행 방식 저장
            Physics2D.simulationMode = SimulationMode2D.Script; // 고정 횟수의 수동 물리 실행
            try // 임시 물리 설정 복구 범위
            { // 처리 시작
                for (int index = 0; index < enemies.Length; index++) // 적별 동일 배치 준비
                { // 반복 시작
                    GameObject enemy = enemies[index].gameObject; // 실제 적 객체
                    Require(!hasProjectLayer || enemy.layer == enemyLayer, "A spawned enemy did not use the configured contact layer."); // 일반 적과 정예의 제품 레이어 확인
                    enemy.layer = enemyLayer; // 두 조건 모두 같은 충돌 레이어 사용
                    enemy.transform.position = new Vector3(20f + index % 25 * 0.08f, 20f + index / 25 * 0.08f); // 플레이어와 떨어진 밀집 위치
                    enemies[index].enabled = false; // 고정 위치로 물리만 비교
                } // 반복 종료
                Physics2D.SyncTransforms(); // 동일한 좌표를 물리에 반영
                double baseline = 0d; // 적끼리 접촉할 때의 측정값
                double filtered = 0d; // 적끼리 접촉을 끈 측정값
                var marker = new ProfilerMarker("ProjectEpsilon.EnemyContactPhysics"); // Unity Profiler 물리 구간 표식
                for (int pass = 0; pass < 2; pass++) // 두 충돌 조건 순회
                { // 반복 시작
                    Physics2D.IgnoreLayerCollision(enemyLayer, enemyLayer, pass == 1); // 이번 조건의 적끼리 충돌 선택
                    for (int warmup = 0; warmup < 4; warmup++) // 물리 접촉 캐시 준비
                    { // 반복 시작
                        Physics2D.Simulate(0.02f); // 표본 전 안정화 스텝
                    } // 반복 종료
                    using (var recorder = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "ProjectEpsilon.EnemyContactPhysics", 4)) // 실제 물리 스텝 Profiler 기록
                    { // 기록 시작
                        const int steps = 20; // 조건별 고정 물리 스텝 수
                        var watch = System.Diagnostics.Stopwatch.StartNew(); // 동일 구간의 실시간 보조 측정
                        using (marker.Auto()) // 물리 스텝만 프로파일링
                        { // 측정 시작
                            for (int step = 0; step < steps; step++) // 동일 스텝 수 반복
                            { // 반복 시작
                                Require(Physics2D.Simulate(0.02f), "The physics simulation did not execute."); // 실제 고정 물리 스텝 실행
                            } // 반복 종료
                        } // 측정 종료
                        double milliseconds = watch.Elapsed.TotalMilliseconds / steps; // 한 물리 스텝의 평균 실제 경과 시간
                        yield return null; // Profiler 프레임 집계 완료 대기
                        double profilerMilliseconds = recorder.Valid ? recorder.LastValue / (1_000_000d * steps) : 0d; // Profiler 나노초를 스텝당 밀리초로 변환
                        Debug.Log($"[EnemyContactPhysics] enemies={enemies.Length} contacts={(pass == 0 ? "enabled" : "disabled")} steps={steps} wallStepMs={milliseconds:F3} profilerStepMs={profilerMilliseconds:F3}"); // 물리 스텝 비교 결과
                        if (pass == 0) // 원본 충돌 조건 확인
                        { // 조건 시작
                            baseline = milliseconds; // 접촉 허용 측정값 기록
                        } // 조건 종료
                        else // 접촉 필터 조건
                        { // 분기 시작
                            filtered = milliseconds; // 접촉 차단 측정값 기록
                        } // 분기 종료
                    } // 기록 종료
                } // 반복 종료
                Require(filtered < baseline, "Filtering enemy contacts did not reduce the dense physics step cost."); // 밀집 물리 비용 감소 확인
            } // 처리 종료
            finally // 시험 설정 원복
            { // 처리 시작
                Physics2D.IgnoreLayerCollision(enemyLayer, enemyLayer, originalIgnore); // 원래 적끼리 충돌 설정 복원
                Physics2D.simulationMode = simulationMode; // 원래 물리 실행 방식 복원
            } // 처리 종료
        } // 함수 종료

        private static void VerifySharedCapacity(EarlyEnemyWaveSpawner spawner)
        {
            // 이전 시험에서 지연 파괴한 오브젝트를 실제 출현기 집계에서 정리한다.
            typeof(EarlyEnemyWaveSpawner).GetMethod("CleanupDistantEnemies", Private).Invoke(spawner, null);
            Vector3 position = spawner.transform.position + Vector3.right * 10f;
            int remaining = SharedEnemyLimit - 1 - spawner.ActiveEnemies; // 소환 적을 위해 한 자리 예약
            for (int index = 0; index < remaining; index++)
            {
                float angle = index * Mathf.PI * 2f / Mathf.Max(1, remaining); // 실제 적 분산 각도
                Vector3 spread = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 10f; // 플레이어 주변 분산 위치
                Require(spawner.SpawnMapChaser(spawner.transform.position + spread) != null, "Map wave could not reach the late-game limit."); // 분산된 실제 적 생성 확인
            }
            WeaponTarget last = spawner.SpawnEliteSummon(position);
            Require(last != null && spawner.ActiveEnemies == SharedEnemyLimit, "전체 상한의 마지막 자리에 소환하지 못했습니다."); // 마지막 소환 자리 확인
            Require(spawner.SpawnMapChaser(position) == null && spawner.SpawnEliteSummon(position) == null, "맵 적 또는 정예 소환이 전체 상한을 넘었습니다."); // 적 유형 공통 상한 확인

            MethodInfo schedule = typeof(EarlyEnemyWaveSpawner).GetMethod("ProcessEliteSchedule", Private);
            var pending = (Queue<int>)typeof(EarlyEnemyWaveSpawner).GetField("pendingEliteRounds", Private).GetValue(spawner);
            schedule.Invoke(spawner, null);
            int queuedAtCapacity = pending.Count;
            schedule.Invoke(spawner, null);
            Require(queuedAtCapacity > 0 && pending.Count == queuedAtCapacity && spawner.ActiveEnemies == SharedEnemyLimit, "전체 상한에서 예정된 정예가 대기하지 않았습니다."); // 상한 도달 시 정예 대기 확인
            spawner.RemoveBossSummon(last);
            schedule.Invoke(spawner, null);
            Require(spawner.ActiveEnemies == SharedEnemyLimit && pending.Count == queuedAtCapacity - 1 && spawner.SpawnMapChaser(position) == null, "빈 자리에 대기한 정예가 들어오지 않았습니다."); // 빈자리 확보 시 정예 우선 출현 확인
        }

        private static float ReadFloat(object target, string name) // 실제 출현 구간 실수 값 조회
        {
            PropertyInfo property = target.GetType().GetProperty(name); // 실제 공개 속성 조회
            Require(property != null, "Missing wave property " + name); // 실제 속성 존재 확인
            return (float)property.GetValue(target); // 실제 실수 값 반환
        }

        private static int ReadInt(object target, string name) // 실제 출현 구간 정수 값 조회
        {
            PropertyInfo property = target.GetType().GetProperty(name); // 실제 공개 속성 조회
            Require(property != null, "Missing wave property " + name); // 실제 속성 존재 확인
            return (int)property.GetValue(target); // 실제 정수 값 반환
        }

        private static void Require(bool condition, string message) // 실제 시험 조건 확인
        {
            if (!condition) // 실제 실패 조건 확인
            {
                AutomatedEnemyWaveStagesVerification.Finish(1, message); // 실제 실패 기록
                throw new InvalidOperationException(message); // 추가 처리 중단
            }
        }
    }
}
