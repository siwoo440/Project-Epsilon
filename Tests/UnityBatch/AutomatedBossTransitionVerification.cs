using System; // 기본 형식
using System.Collections; // 코루틴 형식
using System.Collections.Generic; // 소환 적 보관 목록
using System.Reflection; // 실제 제품 상태 조회
using ProjectEpsilon.Combat; // 실제 공격 대상
using ProjectEpsilon.Core; // 실제 게임 상태
using ProjectEpsilon.Enemies; // 실제 적 출현과 투사체
using ProjectEpsilon.Player; // 플레이어 구성
using ProjectEpsilon.Progression; // 실제 보석과 회복 아이템
using ProjectEpsilon.UI; // 실제 출격 메뉴
using ProjectEpsilon.World; // 맵과 보스 설정
using UnityEditor; // 배치 실행
using UnityEditor.SceneManagement; // 실제 씬 열기
using UnityEngine; // 유니티 기능
using UnityEngine.UI; // 실제 맵 버튼

namespace ProjectEpsilon.Editor // 배치 시험 영역
{
    [InitializeOnLoad] // 도메인 재시작 연결
    public static class AutomatedBossTransitionVerification // 실제 보스 전환 검증
    {
        private const string ActiveKey = "EpsilonBossTransitionVerification"; // 시험 진행 표식
        private static bool injected; // 실행기 생성 여부
        private static bool finished; // 중복 종료 방지
        private static double started; // 시험 시작 시각
        private static bool mapConfigured; // 선택 맵 적용 여부

        static AutomatedBossTransitionVerification() // 도메인 재시작 처리
        {
            if (SessionState.GetBool(ActiveKey, false)) // 진행 시험 확인
            {
                EditorApplication.update += Tick; // 플레이 시작 감시
            }
        }

        public static void Run() // Unity 배치 진입점
        {
            bool useMapMenu = Array.IndexOf(Environment.GetCommandLineArgs(), "-epsilonBossMap") >= 0; // 맵 선택 인수 확인
            EditorSceneManager.OpenScene(useMapMenu ? SceneFrontendContext.MainMenuPath : SceneFrontendContext.GamePath); // 청크 생성 전 출격 맵 선택 경로
            SessionState.SetBool(ActiveKey, true); // 시험 진행 표식
            EditorApplication.update -= Tick; // 기존 감시 제거
            EditorApplication.update += Tick; // 플레이 시작 감시
            EditorApplication.isPlaying = true; // 플레이 모드 시작
        }

        private static void Tick() // 실제 시작 화면과 시험 실행 감시
        {
            if (!EditorApplication.isPlaying) // 플레이 진입 확인
            {
                return; // 진입 대기
            }
            if (started <= 0d) // 최초 시각 확인
            {
                started = EditorApplication.timeSinceStartup; // 실제 시험 시작 기록
            }
            if (EditorApplication.timeSinceStartup - started > 180d) // 시험 시간 제한
            {
                Finish(1, "Timed out waiting for boss transition."); // 시간 초과 실패
                return; // 감시 종료
            }
            if (!mapConfigured && RunFrontendController.Instance?.Stage == FrontendStage.Maps) // 로딩 전 실제 맵 선택 화면 확인
            { // 조건 시작
                string[] arguments = Environment.GetCommandLineArgs(); // 배치 실행 인수 조회
                int index = Array.IndexOf(arguments, "-epsilonBossMap"); // 시험 맵 인수 위치
                if (index < 0 || index + 1 >= arguments.Length || !int.TryParse(arguments[index + 1], out int mapIndex) || mapIndex < 0 || mapIndex > 2) // 유효한 시험 맵 검증
                { // 조건 시작
                    Finish(1, "Invalid requested boss map."); // 맵 인수 오류 기록
                    return; // 잘못된 맵 시험 중단
                } // 조건 종료
                Button button = GameObject.Find("FrontendMapButton" + mapIndex)?.GetComponent<Button>(); // 지정 맵의 실제 선택 버튼
                SceneFrontendContext context = UnityEngine.Object.FindFirstObjectByType<SceneFrontendContext>(); // 실제 준비 씬의 선택 상태
                if (button == null || context == null) // 선택 화면 생성 대기
                { // 조건 시작
                    return; // 다음 프레임에서 선택 재시도
                } // 조건 종료
                button.onClick.Invoke(); // 청크 생성 전 실제 맵 선택
                if (context.SelectedMap != mapIndex) // 제품 선택 결과 확인
                { // 조건 시작
                    Finish(1, "Could not select the requested boss map in Preparation."); // 맵 선택 실패 기록
                    return; // 잘못된 맵에서 실행 방지
                } // 조건 종료
                mapConfigured = true; // 시험 맵 적용 완료
            } // 조건 종료
            if (StartingWeaponBatchHelper.HandleStartingSelection() || injected) // 시작 선택과 실행기 확인
            {
                return; // 실제 시작 또는 결과 대기
            }
            SnakeMovement player = UnityEngine.Object.FindFirstObjectByType<SnakeMovement>(); // 실제 플레이어 조회
            if (player == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying || Time.time < 0.35f) // 실제 씬 초기화 확인
            {
                return; // 초기화 대기
            }
            injected = true; // 실행기 중복 방지
            player.gameObject.AddComponent<BossTransitionVerificationRunner>(); // 실제 씬 시험 실행
        }

        public static void Finish(int code, string message) // 실제 결과 기록과 종료
        {
            if (finished) // 중복 종료 확인
            {
                return; // 중복 처리 방지
            }
            finished = true; // 종료 상태 저장
            SessionState.SetBool(ActiveKey, false); // 시험 표식 해제
            EditorApplication.update -= Tick; // 시작 감시 해제
            Debug.Log($"[BossTransitionVerification] {(code == 0 ? "PASS" : "FAIL")}: {message}"); // 실제 시험 결과
            EditorApplication.Exit(code); // 실제 프로세스 종료
        }
    }

    public sealed class BossTransitionVerificationRunner : MonoBehaviour // 실제 전환 시나리오
    {
        private EarlyEnemyWaveSpawner spawner; // 실제 출현기
        private FieldInfo elapsedField; // 실제 출현 시간 필드
        private PropertyInfo transitioned; // 실제 전환 상태
        private int transitions; // 실제 전환 알림 수

        private IEnumerator Start() // 실제 누적 시간과 전환 관찰
        {
            spawner = UnityEngine.Object.FindFirstObjectByType<EarlyEnemyWaveSpawner>(); // 실제 출현기 조회
            SnakeMovement player = GetComponent<SnakeMovement>(); // 실제 머리 조회
            SnakeBodyManager body = UnityEngine.Object.FindFirstObjectByType<SnakeBodyManager>(); // 실제 몸통 조회
            SnakeHealth health = GetComponent<SnakeHealth>(); // 실제 체력 조회
            Require(spawner != null && player != null && body != null && health != null, "Missing actual scene fixtures."); // 실제 씬 구성 확인
            elapsedField = typeof(EarlyEnemyWaveSpawner).GetField("elapsed", BindingFlags.Instance | BindingFlags.NonPublic); // 실제 누적 시간 조회
            transitioned = typeof(EarlyEnemyWaveSpawner).GetProperty("HasEnteredBossTransition"); // 실제 전환 상태 조회
            EventInfo transitionEvent = typeof(EarlyEnemyWaveSpawner).GetEvent("BossTransitionStarted"); // 실제 전환 이벤트 조회
            Require(elapsedField != null && transitioned != null && transitionEvent != null, "Boss transition clock, state, or event missing."); // 실제 제품 계약 확인
            transitionEvent.AddEventHandler(spawner, new Action(ObserveTransition)); // 실제 전환 이벤트 구독
            player.enabled = false; // 플레이어 이동 통제
            SnakeBodyFollower follower = UnityEngine.Object.FindFirstObjectByType<SnakeBodyFollower>(); // 실제 몸통 추적 조회
            if (follower != null) // 몸통 추적 확인
            {
                follower.enabled = false; // 몸통 이동 통제
            }
            SnakeSelfCollision self = GetComponent<SnakeSelfCollision>(); // 실제 자기 충돌 조회
            SnakeInvulnerability protection = GetComponent<SnakeInvulnerability>(); // 시험 중 무적 구성 조회
            if (self != null) // 자기 충돌 확인
            {
                self.enabled = false; // 시험 중 자기 충돌 방지
            }
            if (protection != null) // 실제 무적 구성 확인
            { // 조건 시작
                protection.StartInvulnerability(3600f, false); // 충돌 처리기를 유지한 시험 보호
            } // 조건 종료
            SnakeWeaponManager weapons = UnityEngine.Object.FindFirstObjectByType<SnakeWeaponManager>(); // 실제 무기 조회
            var startingWeapon = weapons.Slots[0].Weapon; // 실제 시작 무기 보존
            foreach (SnakeWeaponSlot slot in weapons.Slots) // 실제 장착 무기 순회
            {
                slot.Clear(); // 시험 중 자동 처치 방지
            }
            weapons.enabled = false; // 합성 재료 재장착 후에도 자동 공격 차단
            Time.timeScale = 32f; // 실제 게임 시간 가속
            bool fastBoundary = Array.IndexOf(Environment.GetCommandLineArgs(), "-epsilonFastBossBoundary") >= 0; // 보스 경계 단축 시험 여부
            if (fastBoundary) // 보스 경계 단축 시험 확인
            { // 조건 시작
                elapsedField.SetValue(spawner, 1190f); // 보스 직전 시각으로 시험 이동
                Require(spawner.SpawnMapChaser(player.transform.position + Vector3.right * 8f) != null, "Missing enemy for the fast boundary cleanup check."); // 전환 정리 대상 추적자 생성
            } // 조건 종료
            float deadline = Time.realtimeSinceStartup + 140f; // 실제 시험 제한 시각
            while (Elapsed() < 1190f && Time.realtimeSinceStartup < deadline) // 실제 누적 경계 대기
            {
                DisableEnemyActions(); // 자연 적 행동 통제
                yield return null; // 실제 게임 프레임 진행
            }
            Require(Elapsed() >= 1190f && !(bool)transitioned.GetValue(spawner) && transitions == 0, "Transition began before 1200 seconds or clock did not advance."); // 전환 전 실제 상태 확인
            Vector3 distant = player.transform.position + Vector3.right * 2000f; // 자동 수집 밖 위치
            ExperiencePickup gem = ExperiencePickup.Spawn(distant, 5, null, null); // 실제 보존 경험치 보석
            RecoveryPickup heal = RecoveryPickup.Spawn(distant, player.transform, health, body, RecoveryPickupType.Heal, 15, null); // 실제 보존 회복 아이템
            RecoveryPickup repair = RecoveryPickup.Spawn(distant, player.transform, health, body, RecoveryPickupType.BodyRepair, 1, null); // 실제 제거 몸통 복구
            GameObject shotObject = new GameObject("TransitionTestProjectile"); // 실제 적 투사체 객체
            shotObject.transform.position = distant; // 실제 투사체 위치
            EnemyTestProjectile shot = shotObject.AddComponent<EnemyTestProjectile>(); // 실제 적 투사체 추가
            shot.Configure(Vector2.right, 0f, 100f, 8, health, body, player, null); // 실제 투사체 구성
            int before = spawner.ActiveEnemies; // 전환 전 등록 적 수
            EliteRewardController rewards = UnityEngine.Object.FindFirstObjectByType<EliteRewardController>(); // 실제 엘리트 보상 조회
            int pendingRewards = rewards == null ? 0 : rewards.PendingRewardCount; // 기존 보상 대기 수
            int gemCount = UnityEngine.Object.FindObjectsByType<ExperiencePickup>(FindObjectsSortMode.None).Length; // 기존 경험치 보석 수
            Require(before > 0, "No actual spawned enemies available for cleanup."); // 실제 정리 대상 확인
            Debug.Log($"[BossTransitionVerification] merge fixture: elapsed={Elapsed():F3}, weapon={(startingWeapon == null ? "missing" : startingWeapon.name)}, bodies={body.CurrentBodyCount}, slots={weapons.Slots.Count}, remaining={deadline - Time.realtimeSinceStartup:F2}."); // 실제 합성 준비 상태 기록
            Require(Elapsed() < 1200f && startingWeapon != null && weapons.TryEquipAt(0, startingWeapon, 1) && weapons.TryEquipAt(1, startingWeapon, 1), "Could not prepare actual merge materials before transition."); // 실제 미확정 합성 재료 준비
            SnakeWeaponMergeController merge = UnityEngine.Object.FindFirstObjectByType<SnakeWeaponMergeController>(); // 실제 합성 화면 조회
            Require(merge != null && merge.OpenMergePanel() && !merge.IsMergeOpen && Mathf.Approximately(Time.timeScale, 32f), "Immediate merge changed the game speed or opened a selection panel."); // 현재 즉시 합성과 기존 게임 속도 확인
            while (!(bool)transitioned.GetValue(spawner) && Time.realtimeSinceStartup < deadline) // 실제 20분 전환 대기
            {
                DisableEnemyActions(); // 자연 적 행동 통제
                yield return null; // 실제 게임 시간 진행
            }
            yield return null; // 실제 지연 파괴 완료 대기
            Require(Elapsed() >= 1200f && transitions == 1 && spawner.ActiveEnemies == 0, "Transition did not occur once or managed enemies remain."); // 실제 전환과 무보상 제거 확인
            Require(gem != null && heal != null && repair == null && shot == null, "Transition cleanup or pickup preservation failed."); // 실제 제거와 보존 확인
            Require((rewards == null || rewards.PendingRewardCount == pendingRewards) && UnityEngine.Object.FindObjectsByType<ExperiencePickup>(FindObjectsSortMode.None).Length == gemCount, "Cleanup incorrectly created experience or elite rewards."); // 정리 무보상 확인
            Require(!merge.IsMergeOpen && weapons.OccupiedSlotCount == 1 && weapons.Slots[0].Weapon == startingWeapon && weapons.Slots[0].Grade == 2 && weapons.Slots[1].Weapon == null, "Immediate merge result was not preserved at transition."); // 즉시 합성 결과의 보스 전환 보존 확인
            Require(!merge.OpenMergePanel() && !merge.IsMergeOpen, "Merge succeeded again without a matching pair."); // 같은 재료가 없을 때 추가 합성 차단 확인
            yield return null; // 중복 전환 확인 프레임
            Require(transitions == 1 && spawner.ActiveEnemies == 0 && GameManager.Instance.IsPlaying, "Transition repeated, waves resumed, or play stopped."); // 실제 전환 후 진행 확인
            Type encounterType = typeof(EarlyEnemyWaveSpawner).Assembly.GetType("ProjectEpsilon.Enemies.PrototypeBossEncounter"); // 실제 시험 보스 형식 조회
            Component encounter = encounterType == null ? null : spawner.GetComponent(encounterType); // 실제 씬 보스 출현기 조회
            PropertyInfo bossProperty = encounterType == null ? null : encounterType.GetProperty("Boss"); // 실제 보스 대상 조회
            PropertyInfo phaseProperty = encounterType == null ? null : encounterType.GetProperty("IsPhaseTwo"); // 실제 보스 단계 조회
            Require(encounter != null && bossProperty != null && phaseProperty != null, "Actual scene boss encounter is missing."); // 실제 보스 구성 확인
            WeaponTarget boss = bossProperty.GetValue(encounter) as WeaponTarget; // 실제 출현 보스
            Require(boss != null && boss.IsAlive && !(bool)phaseProperty.GetValue(encounter), "Actual live first-phase boss did not spawn."); // 실제 보스 생존 확인
            PrototypeMapSelection chosenMap = UnityEngine.Object.FindFirstObjectByType<PrototypeMapSelection>(); // 실제 선택 맵 조회
            float[] expectedBossHealth = { 768f, 896f, 832f }; // 평원·폐허·습지의 조정된 보스 체력
            Require(chosenMap != null && chosenMap.SelectedProfile != null && Mathf.Approximately(boss.MaximumHealth, expectedBossHealth[chosenMap.SelectedIndex]) && Mathf.Approximately(boss.MaximumHealth, chosenMap.SelectedProfile.BossHealth), "맵별 보스 최대 체력 20% 감소 불일치"); // 실제 보스와 맵 표시 수치 확인
            Debug.Log($"[BossTransitionVerification] map={chosenMap.SelectedIndex}, bossMaximumHealth={boss.MaximumHealth}"); // 선택 맵에서 실제로 생성한 보스 체력 기록
            List<WeaponTarget> summons = new List<WeaponTarget>(); // 시험 소환 적 보관
            const int maximumSummons = 1999; // 보스 한 마리를 제외한 공용 상한
            int slots = maximumSummons - spawner.ActiveEnemies; // 현재 소환 빈자리
            for (int index = 0; index < slots; index++) // 남은 소환 자리 순회
            { // 반복 시작
                WeaponTarget summon = spawner.SpawnBossSummon(distant + Vector3.right * index); // 실제 보스 소환 적 생성
                Require(summon != null && Mathf.Approximately(summon.MaximumHealth, 157.44f), "보스 소환수 출현 또는 20% 감소 체력 불일치"); // 남은 자리와 20분 소환수 체력 확인
                summons.Add(summon); // 시험 소환 적 보관
            } // 반복 종료
            Require(spawner.ActiveEnemies == maximumSummons && spawner.SpawnBossSummon(distant) == null, "보스와 소환수의 합이 2,000마리 상한을 넘었습니다."); // 보스 포함 전체 상한 확인
            foreach (WeaponTarget summon in summons) // 시험 소환 적 순회
            { // 반복 시작
                spawner.RemoveBossSummon(summon); // 시험 소환 적 무보상 제거
            } // 반복 종료
            Require(spawner.ActiveEnemies == 0, "Boss summon cleanup left active enemies."); // 소환 적 집계 정리 확인
            boss.TakeDamage(boss.MaximumHealth * 0.5f); // 실제 보스 피해 적용
            yield return null; // 실제 단계 관찰 프레임
            Require(boss.IsAlive && (bool)phaseProperty.GetValue(encounter) && GameManager.Instance.IsPlaying, "Actual surviving boss did not enter phase two without victory."); // 실제 절반 체력 단계 확인
            boss.TakeDamage(boss.MaximumHealth); // 실제 보스 치명 피해 적용
            Require(GameManager.Instance.CurrentState.ToString() == "Victory" && Time.timeScale == 0f, "Actual boss death did not trigger victory and time stop."); // 실제 보스 사망 승리 확인
            Debug.Log($"[BossTransitionVerification] elapsed={Elapsed():F3}, initial managed enemies={before}, transitions={transitions}, XP and healing preserved, body repair and enemy projectile removed, actual boss phase two and death victory."); // 실제 경계 결과 기록
            AutomatedBossTransitionVerification.Finish(0, fastBoundary ? "Controlled 1190-to-1200-second transition, cleanup, summon cap and forced boss victory passed." : "Actual accelerated 0-to-1200-second transition, cleanup, summon cap and forced boss victory passed."); // 실제 시험 범위와 결과
        }

        private float Elapsed() // 실제 출현 경과 시간
        {
            return (float)elapsedField.GetValue(spawner); // 실제 누적 시간 반환
        }

        private void ObserveTransition() // 실제 전환 알림 기록
        {
            transitions++; // 전환 횟수 증가
        }

        private static void DisableEnemyActions() // 실제 자연 적 행동 통제
        {
            foreach (EarlyEnemyBehaviour enemy in UnityEngine.Object.FindObjectsByType<EarlyEnemyBehaviour>(FindObjectsSortMode.None)) // 실제 적 순회
            {
                enemy.enabled = false; // 피해와 이동 방지
            }
        }

        private static void Require(bool condition, string message) // 실제 시험 조건 확인
        {
            if (!condition) // 실패 조건 확인
            {
                AutomatedBossTransitionVerification.Finish(1, message); // 실제 실패 기록
                throw new InvalidOperationException(message); // 후속 시험 중단
            }
        }
    }
}
