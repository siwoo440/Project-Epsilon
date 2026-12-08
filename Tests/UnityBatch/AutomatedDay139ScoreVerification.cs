using System; // 예외 처리
using System.Reflection; // 실제 HUD 필드 조회
using ProjectEpsilon.Core; // 게임 상태
using ProjectEpsilon.Progression; // 점수와 계정 메타 저장
using ProjectEpsilon.UI; // 전투 HUD
using UnityEditor; // 배치 실행
using UnityEditor.SceneManagement; // 전투 씬 열기
using UnityEngine; // Unity 기능
using UnityEngine.UI; // 실제 HUD 글자

namespace ProjectEpsilon.Editor // 배치 시험 영역
{ // 영역 시작
    [InitializeOnLoad] // 플레이 모드 재연결
    public static class AutomatedDay139ScoreVerification // 전투 HUD 배치 시험
    { // 시험 시작
        private const string Key = "EpsilonDay139Score"; // 시험 진행 표식
        private static bool started; // 중복 실행 방지
        private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic; // 내부 필드 조회
        static AutomatedDay139ScoreVerification() // 도메인 재시작 처리
        { // 생성자 시작
            if (SessionState.GetBool(Key, false)) // 시험 상태 확인
            { // 조건 시작
                EditorApplication.update += Tick; // 전투 준비 감시
            } // 조건 종료
        } // 생성자 종료
        public static void Run() // 배치 진입점
        { // 함수 시작
            EditorSceneManager.OpenScene("Assets/Scenes/Game.unity"); // 실제 전투 씬
            SessionState.SetBool(Key, true); // 시험 상태 기록
            EditorApplication.update += Tick; // 전투 준비 감시
            EditorApplication.isPlaying = true; // 플레이 모드 시작
        } // 함수 종료
        private static void Tick() // 실제 전투 준비 감시
        { // 함수 시작
            if (!EditorApplication.isPlaying || started || StartingWeaponBatchHelper.HandleStartingSelection()) // 시작 상태 확인
            { // 조건 시작
                return; // 전투 준비 대기
            } // 조건 종료
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying || Time.time < 0.35f) // 전투 준비 확인
            { // 조건 시작
                return; // 전투 준비 대기
            } // 조건 종료
            started = true; // 중복 시험 방지
            try // HUD 배치 시험
            { // 시험 시작
                Verify(); // 실제 HUD 배치 확인
                Finish(0, "Live XP score, defeat finalization, account levels and core rewards verified."); // 성공 기록
            } // 시험 종료
            catch (Exception error) // 시험 실패 처리
            { // 실패 시작
                Finish(1, error.ToString()); // 실패 원인 기록
            } // 실패 종료
        } // 함수 종료
        private static void Verify() // 실제 점수 집계 검사
        { // 함수 시작
            ProjectEpsilon.Progression.MetaProgressionController meta = ProjectEpsilon.Progression.MetaProgressionController.Instance; // 실제 전투 점수 관리자
            ProjectEpsilon.Progression.SnakeExperience experience = ProjectEpsilon.Progression.SnakeExperience.Current; // 실제 경험치 관리자
            Require(meta != null && experience != null, "점수 또는 경험치 관리자 누락"); // 실제 관리자 확인
            ProjectEpsilon.Progression.RunScoreSettings settings = Resources.Load<ProjectEpsilon.Progression.RunScoreSettings>("RunScoreSettings"); // 실제 점수 설정
            Require(settings != null && settings.ExperienceTarget == 2000 && settings.NormalKillTarget == 1600 && settings.AccountScorePerLevel == 5000, "적용한 점수 기준이 다릅니다."); // 경험치·처치 만점과 계정 레벨 기준
            experience.Configure(1000000, 1f); // 시험 중 레벨업 방지
            experience.AddExperience(25); // 실제 경험치 획득
            Text currentScore = GameObject.Find("CurrentScoreText")?.GetComponent<Text>(); // 전투 중 현재 점수 글자
            Require(meta.ExperienceScore == meta.TotalExperience * 10 && currentScore != null && currentScore.text.Contains(meta.CurrentScore.ToString("N0")), "전투 중 획득 경험치가 현재 점수에 즉시 반영되지 않았습니다."); // HUD의 경험치 점수 확인
            MethodInfo enemyDied = meta.GetType().GetMethod("HandleEnemyDied", Private); // 실제 처치 이벤트 처리기
            enemyDied.Invoke(meta, new object[] { false }); // 일반 적 처치 처리
            int baseScore = (int)Math.Floor(meta.TotalExperience * 10d) + 6; // 경험치 1당 10점과 첫 일반 적 6점
            Require(meta.TotalExperience >= 25 && meta.ExperienceScore > 0 && meta.NormalKillScore == 6 && meta.CurrentScore == baseScore, "초반 경험치와 일반 적 처치가 점수에 반영되지 않았습니다."); // 실제 누적 점수 활성 확인
            enemyDied.Invoke(meta, new object[] { true }); // 엘리트 처치 처리
            Require(meta.CurrentScore == baseScore + 2500, "엘리트 점수 오류"); // 기존 점수에 엘리트 점수 추가
            Text score = GameObject.Find("CurrentScoreText").GetComponent<Text>(); // 실제 현재 점수 글자
            Text gain = GameObject.Find("ScoreGainText").GetComponent<Text>(); // 실제 증가량 글자
            Require(score.text.Contains((baseScore + 2500).ToString("N0")) && gain.text.Contains("2,500"), "점수 또는 증가량 표시 오류"); // 현재 점수와 엘리트 증가량 표시
            Require(meta.TryAwardFullRecoveryPickupScore() && meta.PickupScore == 100 && meta.CurrentScore == baseScore + 2600 && gain.text.Contains("100"), "아이템 보너스 또는 증가량 표시 오류"); // 실제 보너스와 HUD 표시 확인
            typeof(ProjectEpsilon.Progression.RunScoreSettings).GetField("experienceTarget", Private).SetValue(settings, 1000); // 시험용 경험치 기준 설정
            typeof(ProjectEpsilon.Progression.RunScoreSettings).GetField("normalKillTarget", Private).SetValue(settings, 100); // 시험용 일반 처치 기준 설정
            experience.AddExperience(25); // 실제 경험치 획득과 기준 반영
            int expected = (int)Math.Floor(Math.Min(1d, meta.TotalExperience / 1000d) * 20000d) + 100 + 2500 + 100; // 시험 기준과 아이템 보너스
            Require(meta.CurrentScore == expected, "경험치 또는 일반 처치 점수 오류"); // 실제 누적 점수 확인
            ProjectEpsilon.Player.SnakeHealth health = UnityEngine.Object.FindFirstObjectByType<ProjectEpsilon.Player.SnakeHealth>(); // 실제 공용 체력
            ProjectEpsilon.Player.SnakeBodyManager body = UnityEngine.Object.FindFirstObjectByType<ProjectEpsilon.Player.SnakeBodyManager>(); // 실제 몸통
            int bonus = 40000 + (int)Math.Floor(10000d * health.CurrentHealth / health.MaximumHealth) + (int)Math.Floor(10000d * body.CurrentBodyCount / body.EarnedBodyCount); // 실제 승리 보너스
            Require(meta.CompleteRun(true) && meta.ScoreFinalized && meta.CurrentScore == expected + bonus, "승리 점수 확정 오류"); // 실제 승리 점수 확인
            Require(meta.CompleteRun(true) && meta.CurrentScore == expected + bonus, "승리 점수 중복 지급"); // 종료 재시도 중복 방지 확인
            meta.BeginRun(); // 새 전투 점수 초기화
            Require(meta.CurrentScore == 0 && meta.PickupScore == 0 && meta.TotalExperience == 0 && !meta.ScoreFinalized, "새 전투 초기화 오류"); // 이전 전투 점수와 보너스 제거 확인
            typeof(ProjectEpsilon.Progression.RunScoreSettings).GetField("experienceTarget", Private).SetValue(settings, 1); // 경험치 만점 시험 기준
            typeof(ProjectEpsilon.Progression.RunScoreSettings).GetField("normalKillTarget", Private).SetValue(settings, 1); // 일반 적 만점 시험 기준
            experience.AddExperience(1); // 실제 경험치 만점 달성
            enemyDied.Invoke(meta, new object[] { false }); // 실제 일반 적 만점 달성
            for (int index = 0; index < 4; index++) // 실제 엘리트 만점 순회
            { // 반복 시작
                enemyDied.Invoke(meta, new object[] { true }); // 실제 엘리트 처치 집계
            } // 반복 종료
            health.ResetHealth(); // 실제 체력 만점 구성
            Require(meta.TryAwardFullRecoveryPickupScore(), "최종 상한 시험 아이템 보너스 실패"); // 실제 아이템 보너스 지급
            Require(meta.CompleteRun(true) && meta.CurrentScore == 100000 && meta.PickupScore == 0, "최종 점수 상한 또는 보너스 조정 오류"); // 총점 상한과 상세 합계 확인
            MethodInfo fraction = typeof(ProjectEpsilon.Progression.MetaProgressionController).GetMethod("FractionScore", BindingFlags.Static | BindingFlags.NonPublic); // 실제 점수 계산 접근
            Require(fraction != null && (int)fraction.Invoke(null, new object[] { 43L, 2000, 20000 }) == 430, "경험치 점수의 정수 경계 오류"); // 경험치 43의 정확한 점수
            Require((int)fraction.Invoke(null, new object[] { 228L, 1600, 10000 }) == 1425, "일반 적 점수의 정수 경계 오류"); // 일반 적 228마리의 정확한 점수
            Require((int)fraction.Invoke(null, new object[] { long.MaxValue, 2000, 20000 }) == 20000, "경험치 점수 상한 오류"); // 긴 전투의 누적값 상한
            meta.BeginRun(); // 패배 점수 시험 초기화
            typeof(RunScoreSettings).GetField("experienceTarget", Private).SetValue(settings, 2000); // 출시 시 경험치 기준 복구
            experience.AddExperience(530); // 보스 처치 없이 경험치 점수 획득
            int defeatScore = meta.CurrentScore; // 패배 전 전투 점수 보관
            int coresBeforeDefeat = meta.Service.Cores; // 패배 전 보유 코어
            Require(defeatScore >= 5300 && meta.CompleteRun(false) && meta.ScoreFinalized && meta.CurrentScore == defeatScore && meta.BossScore == 0, "패배 시 경험치 점수 확정 실패"); // 패배 경로의 총점과 보스 보너스 확인
            Require(meta.LastAccountLevelsGained > 0 && meta.Service.Cores - coresBeforeDefeat == meta.LastAccountLevelsGained, "패배한 판의 계정 성장 코어 지급 실패"); // 플레이어 경로의 레벨당 코어 확인
            int coresAfterDefeat = meta.Service.Cores; // 정상 지급 후 코어 수
            Require(meta.CompleteRun(false) && meta.Service.Cores == coresAfterDefeat, "패배 결과의 코어 중복 지급"); // 동일 판의 중복 완료 확인
            VerifyAccountProgression(); // 계정 성장의 저장과 재시도 검증
        } // 함수 종료

        private static void VerifyAccountProgression() // 독립 메모리에서 계정 진행 검증
        { // 함수 시작
            var storage = new AccountScoreTestStorage(); // 이전 버전 형식의 격리 저장
            var service = new MetaProgressionService(storage); // 기존 프로필 불러오기
            Require(service.IsAvailable && service.Cores == 7 && service.GetLevel(MetaNode.Health) == 1, "이전 계정의 코어 또는 강화 데이터 손실"); // 레거시 코어와 강화 상태 확인
            Require(service.TryCompleteRun("defeat-first", 0d, 0, 0, false, 0, "balanced", 4800) && service.Cores == 7, "레벨 기준 미달 점수의 조기 지급"); // 여러 판에 걸친 계정 점수 누적 준비
            string previous = storage.Json; // 쓰기 실패 전 기록 보관
            storage.FailWrite = true; // 저장 실패 재현
            Require(!service.TryCompleteRun("defeat-second", 0d, 0, 0, false, 0, "balanced", 5300) && service.Cores == 7 && storage.Json == previous, "저장 실패가 계정 진행 또는 코어를 확정했습니다."); // 실패 시 이전 저장 유지 검사
            storage.FailWrite = false; // 정상 저장 복구
            Require(service.TryCompleteRun("defeat-second", 0d, 0, 0, false, 0, "balanced", 5300) && service.Cores == 9, "계정 레벨 두 단계의 코어 두 개 지급 실패"); // 레벨당 정확히 한 코어 지급 확인
            Require(service.TryCompleteRun("defeat-second", 0d, 0, 0, false, 0, "balanced", 5300) && service.Cores == 9, "동일한 판의 코어 중복 지급"); // 종료 재시도의 멱등성 확인
            var restored = new MetaProgressionService(storage); // 저장한 계정 다시 불러오기
            Require(restored.AccountLevel == 3 && restored.AccountScoreProgress == 100 && restored.Cores == 9 && restored.GetPersonalBest(0, "balanced") == 5300, "재로드 후 레벨·남은 점수·패배 최고점 불일치"); // 계정 저장과 패배 최고점 확인
        } // 함수 종료

        private sealed class AccountScoreTestStorage : IMetaStorage // 사용자 저장과 분리한 계정 저장소
        { // 형식 시작
            public string Json = "{\"version\":1,\"cores\":7,\"finishedFirstRun\":true,\"mapMask\":1,\"characterMask\":0,\"turretAttributeMask\":0,\"levels\":[1,0,0,0,0,0,0,0,0,0,0,0],\"rewardedRuns\":[]}"; // 계정 레벨 이전의 실제 저장 필드
            public bool FailWrite; // 쓰기 실패 재현 설정
            public bool TryRead(out string json) // 격리 저장 읽기
            { // 함수 시작
                json = Json; // 현재 시험 데이터 반환
                return true; // 읽기 성공 표시
            } // 함수 종료
            public bool TryWrite(string json) // 격리 저장 기록
            { // 함수 시작
                if (FailWrite) // 쓰기 실패 조건 확인
                { // 조건 시작
                    return false; // 이전 데이터 유지
                } // 조건 종료
                Json = json; // 성공한 저장 결과 보관
                return true; // 쓰기 성공 표시
            } // 함수 종료
        } // 형식 종료
        private static Vector2 GlyphHeight(Text label) // 실제 보이는 글자 높이 범위
        { // 함수 시작
            var vertices = label.cachedTextGenerator.verts; // 실제 생성 글자 꼭짓점
            float minimum = float.PositiveInfinity; // 실제 글자 아래쪽 초기값
            float maximum = float.NegativeInfinity; // 실제 글자 위쪽 초기값
            for (int index = 0; index + 3 < vertices.Count - 4; index += 4) // 실제 글자별 꼭짓점 순회
            { // 반복 시작
                float bottom = float.PositiveInfinity; // 실제 글자 아래쪽
                float top = float.NegativeInfinity; // 실제 글자 위쪽
                for (int corner = 0; corner < 4; corner++) // 실제 글자 꼭짓점 순회
                { // 반복 시작
                    Vector3 local = vertices[index + corner].position / label.pixelsPerUnit; // 실제 글자 로컬 위치
                    float y = label.rectTransform.TransformPoint(local).y; // 실제 화면의 글자 높이
                    bottom = Mathf.Min(bottom, y); // 실제 글자 아래쪽 갱신
                    top = Mathf.Max(top, y); // 실제 글자 위쪽 갱신
                } // 반복 종료
                if (top > bottom) // 공백이 아닌 실제 글자 확인
                { // 조건 시작
                    minimum = Mathf.Min(minimum, bottom); // 전체 글자 아래쪽 갱신
                    maximum = Mathf.Max(maximum, top); // 전체 글자 위쪽 갱신
                } // 조건 종료
            } // 반복 종료
            Require(!float.IsInfinity(minimum) && !float.IsInfinity(maximum), "실제 HUD 글자 꼭짓점 누락: " + label.name); // 실제 보이는 글자 확인
            return new Vector2(minimum, maximum); // 실제 글자 높이 범위 반환
        } // 함수 종료
        private static Vector2 RectHeight(RectTransform rect) // 실제 UI 영역 높이 범위
        { // 함수 시작
            Vector3[] corners = new Vector3[4]; // 실제 UI 영역 모서리
            rect.GetWorldCorners(corners); // 실제 화면 좌표 계산
            return new Vector2(corners[0].y, corners[1].y); // 실제 아래와 위 높이 반환
        } // 함수 종료
        private static void Require(bool condition, string message) // 시험 조건 확인
        { // 함수 시작
            if (!condition) // 실패 조건 확인
            { // 조건 시작
                throw new InvalidOperationException(message); // 실패 원인 전달
            } // 조건 종료
        } // 함수 종료
        private static void Finish(int code, string message) // 배치 결과 처리
        { // 함수 시작
            SessionState.SetBool(Key, false); // 시험 표식 제거
            EditorApplication.update -= Tick; // 전투 감시 해제
            if (code == 0) // 성공 여부 확인
            { // 조건 시작
                Debug.Log("[Day139Score] PASS: " + message); // 성공 결과 기록
            } // 조건 종료
            else // 실패 여부 확인
            { // 조건 시작
                Debug.LogError("[Day139Score] FAIL: " + message); // 실패 결과 기록
            } // 조건 종료
            EditorApplication.Exit(code); // 배치 종료
        } // 함수 종료
    } // 시험 종료
} // 영역 종료
