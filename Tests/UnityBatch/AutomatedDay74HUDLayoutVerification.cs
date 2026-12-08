using System; // 예외 처리
using System.Reflection; // 실제 HUD 필드 조회
using ProjectEpsilon.Core; // 게임 상태
using ProjectEpsilon.Player; // 실제 몸통과 피해 처리
using ProjectEpsilon.UI; // 전투 HUD
using UnityEditor; // 배치 실행
using UnityEditor.SceneManagement; // 전투 씬 열기
using UnityEngine; // Unity 기능
using UnityEngine.UI; // 실제 HUD 글자

namespace ProjectEpsilon.Editor // 배치 시험 영역
{ // 영역 시작
    [InitializeOnLoad] // 플레이 모드 재연결
    public static class AutomatedDay74HUDLayoutVerification // 전투 HUD 배치 시험
    { // 시험 시작
        private const string Key = "EpsilonDay74HUDLayout"; // 시험 진행 표식
        private static bool started; // 중복 실행 방지
        private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic; // 내부 필드 조회
        static AutomatedDay74HUDLayoutVerification() // 도메인 재시작 처리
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
                Finish(0, "Actual HUD text, bars and gameplay viewport measured."); // 성공 기록
            } // 시험 종료
            catch (Exception error) // 시험 실패 처리
            { // 실패 시작
                Finish(1, error.ToString()); // 실패 원인 기록
            } // 실패 종료
        } // 함수 종료
        private static void Verify() // 실제 화면 배치 검사
        { // 함수 시작
            HUDController hud = UnityEngine.Object.FindFirstObjectByType<HUDController>(); // 실제 HUD 제어기
            GameTimerUI timer = UnityEngine.Object.FindFirstObjectByType<GameTimerUI>(); // 실제 시간 표시기
            Require(hud != null && timer != null, "HUD 또는 타이머 누락"); // 실제 표시기 확인
            Require(GameObject.Find("CurrentScoreText") != null, "현재 점수 표시 누락"); // 실제 점수 표시 확인
            Require(typeof(ProjectEpsilon.Progression.MetaProgressionController).GetProperty("CurrentScore") != null, "점수 집계 누락"); // 실제 점수 속성 확인
            Canvas.ForceUpdateCanvases(); // 실제 UI 영역 계산
            Debug.Log("[Day74HUDLayout] Screen=" + Screen.width + "x" + Screen.height); // 실제 배치 화면 크기
            foreach (string name in new[] { "healthText", "bodyCountText", "experienceText", "levelText", "staminaText" }) // 실제 HUD 글자 순회
            { // 순회 시작
                Text text = typeof(HUDController).GetField(name, Private).GetValue(hud) as Text; // 실제 HUD 글자
                Require(text != null && text.gameObject.activeInHierarchy && text.font != null, "HUD 글자 누락: " + name); // 실제 표시 상태 확인
                Vector3[] corners = new Vector3[4]; // 글자 영역 모서리
                text.rectTransform.GetWorldCorners(corners); // 실제 화면 영역 조회
                Debug.Log("[Day74HUDLayout] " + name + " rect=" + corners[0] + " to " + corners[2] + " font=" + text.fontSize + " alignment=" + text.alignment + " preferred=" + text.preferredWidth + " text=" + text.text); // 실제 글자 배치 기록
            } // 순회 종료
            Text timerText = typeof(GameTimerUI).GetField("timerText", Private).GetValue(timer) as Text; // 실제 시간 글자
            Require(timerText != null && timerText.gameObject.activeInHierarchy, "시간 글자 누락"); // 실제 타이머 확인
            Vector3[] timerCorners = new Vector3[4]; // 시간 영역 모서리
            timerText.rectTransform.GetWorldCorners(timerCorners); // 실제 시간 화면 영역
            Debug.Log("[Day74HUDLayout] timer rect=" + timerCorners[0] + " to " + timerCorners[2] + " font=" + timerText.fontSize); // 실제 타이머 배치 기록
            foreach (string name in new[] { "HealthBar", "ExperienceBar", "StaminaBar" }) // 실제 게이지 순회
            { // 순회 시작
                GameObject bar = GameObject.Find(name); // 실제 게이지 배경
                Require(bar != null && bar.transform.Find("Fill") != null, "HUD 게이지 누락: " + name); // 게이지 구성 확인
            } // 순회 종료
            hud.SetBodyCount(4, 4, 10); // 몸통 네 칸을 확보한 상태의 체력바 준비
            hud.SetHealth(100, 100, 0); // 실제 체력과 보호막 표시
            Transform healthTrack = GameObject.Find("HealthBar").transform; // 몸통 전체 체력바 배경
            for (int index = 1; index < 4; index++) // 네 칸 사이 실제 절단선 세 개 확인
            { // 반복 시작
                Image divider = healthTrack.Find("BodyHealthDivider_" + index)?.GetComponent<Image>(); // 각 절단 위치의 표시선
                Require(divider != null && divider.enabled && Mathf.Approximately(divider.rectTransform.anchorMin.x, index / 4f) && !divider.raycastTarget, "네 칸 체력바의 절단선 누락: " + index); // 25·50·75% 실제 절단 위치와 입력 확인
            } // 반복 종료
            Require(healthTrack.Find("BodyHealthDivider_4") == null || !healthTrack.Find("BodyHealthDivider_4").GetComponent<Image>().enabled, "네 칸 체력바에 추가 절단선 표시"); // 네 칸에 필요한 경계 개수 확인
            Image threshold = GameObject.Find("HealthBar").transform.Find("BodyLossThreshold")?.GetComponent<Image>(); // 실제 체력바의 위험 눈금
            Require(threshold != null && threshold.sprite != null && threshold.sprite.name == "HealthBodyLossThreshold" && Mathf.Approximately(threshold.rectTransform.anchorMin.x, 0.8125f) && !threshold.raycastTarget, "현재 몸통 칸의 위험 눈금 위치 오류"); // 네 번째 칸의 내부 25% 위치 확인
            Image healthFill = GameObject.Find("HealthBar").transform.Find("Fill").GetComponent<Image>(); // 실제 체력바 채움 이미지
            Color normalFill = healthFill.color; // 정상 체력 색상 보관
            Color normalMark = threshold.color; // 정상 상태 눈금 색상 보관
            hud.SetHealth(26, 100); // 위험 구간 바로 위의 공용 체력
            Require(healthFill.color == normalFill && threshold.color == normalMark, "위험 구간 위에서 체력바 색상이 변경됐습니다."); // 경계 위 정상 색 확인
            hud.SetHealth(25, 100, 5); // 보호막을 가진 상태의 위험 경계
            Require(healthFill.color != normalFill && threshold.color != normalMark, "25% 체력에서 위험 표시가 켜지지 않았습니다."); // 보호막과 별도로 위험 상태 강조 확인
            Require(Mathf.Approximately(healthFill.rectTransform.anchorMax.x, 0.8125f), "몸통 네 칸 중 네 번째 칸의 채움 비율 오류"); // 공용 체력 25%를 마지막 칸에 표시
            hud.SetHealth(32, 125, 0); // 최대 체력이 다른 캐릭터의 위험선 위 상태
            Require(healthFill.color == normalFill && threshold.color == normalMark, "회복된 체력바의 정상 표시가 복원되지 않았습니다."); // 위험 구간 이탈 후 복구 확인
            hud.SetBodyCount(3, 4, 10); // 몸통 하나를 잃고 성장 최대는 유지한 상태
            hud.SetHealth(100, 100, 0); // 다음 몸통의 공용 체력 재충전
            Require(Mathf.Approximately(healthFill.rectTransform.anchorMax.x, 0.75f) && healthTrack.Find("BodyHealthDivider_3").GetComponent<Image>().enabled, "몸통 절단 뒤 마지막 빈 칸 또는 경계 누락"); // 잘린 칸이 비어 있는 상태 확인
            hud.SetBodyCount(4, 4, 10); // 몸통 복구로 마지막 칸을 다시 획득
            Require(Mathf.Approximately(healthFill.rectTransform.anchorMax.x, 1f), "몸통 복구 직후 마지막 칸 채움 미반영"); // 체력 갱신 없이 몸통 이벤트의 UI 반영 확인
            hud.SetHealth(100, 100, 0); // 기존 배치 검증용 체력 복구
            hud.SetBodyCount(3, 3, 10); // 실제 몸통 수 표시
            hud.SetStamina(67, 100); // 실제 스태미나 표시
            Canvas.ForceUpdateCanvases(); // 실제 글자와 막대 배치 갱신
            Text health = (Text)typeof(HUDController).GetField("healthText", Private).GetValue(hud); // 실제 체력 글자
            Text body = (Text)typeof(HUDController).GetField("bodyCountText", Private).GetValue(hud); // 실제 몸통 글자
            Text stamina = (Text)typeof(HUDController).GetField("staminaText", Private).GetValue(hud); // 실제 스태미나 글자
            Vector2 healthGlyphs = GlyphHeight(health); // 실제 체력 글자의 높이 범위
            Vector2 bodyGlyphs = GlyphHeight(body); // 실제 몸통 글자의 높이 범위
            Vector2 staminaGlyphs = GlyphHeight(stamina); // 실제 스태미나 글자의 높이 범위
            Vector2 healthBar = RectHeight((RectTransform)GameObject.Find("HealthBar").transform); // 실제 체력 막대 높이 범위
            Vector2 staminaBar = RectHeight((RectTransform)GameObject.Find("StaminaBar").transform); // 실제 스태미나 막대 높이 범위
            Require(healthGlyphs.x >= healthBar.y && bodyGlyphs.y <= healthBar.x, "체력 글자·막대·몸통 글자가 겹침: " + healthGlyphs + " / " + healthBar + " / " + bodyGlyphs); // 실제 글자와 체력 막대 간격 확인
            Require(staminaGlyphs.x >= staminaBar.y && bodyGlyphs.x >= staminaGlyphs.y, "몸통·스태미나 글자와 막대가 겹침: " + bodyGlyphs + " / " + staminaGlyphs + " / " + staminaBar); // 실제 글자와 스태미나 막대 간격 확인
            hud.SetLevel(200); // 높은 레벨 표시
            hud.SetExperience(10000000, 20000000); // 큰 경험치 표시
            Text level = (Text)typeof(HUDController).GetField("levelText", Private).GetValue(hud); // 실제 레벨 글자
            Text experience = (Text)typeof(HUDController).GetField("experienceText", Private).GetValue(hud); // 실제 경험치 글자
            Canvas.ForceUpdateCanvases(); // 변경된 글자 크기 계산
            float required = level.preferredWidth + experience.preferredWidth + 8f; // 양쪽 글자와 간격
            float available = Mathf.Min(level.rectTransform.rect.width, experience.rectTransform.rect.width); // 공통 HUD 너비
            Debug.Log("[Day74HUDLayout] stress required=" + required + " available=" + available + " fonts=" + level.fontSize + "," + experience.fontSize); // 긴 글자 측정 결과
            Require(required <= available + 0.5f, "긴 레벨과 경험치 글자가 겹침"); // 실제 글자 간격 확인
            RectTransform experienceBar = (RectTransform)GameObject.Find("ExperienceBar").transform; // 실제 경험치 막대 영역
            RectTransform fill = (RectTransform)experienceBar.Find("Fill"); // 실제 경험치 채움 영역
            Require(Mathf.Abs(experienceBar.rect.width - available) < 0.1f && Mathf.Abs(fill.anchorMax.x - 0.5f) < 0.001f, "긴 글자 조정 중 경험치 막대 변경"); // 전체 막대 너비와 비율 확인
            hud.SetLevel(1); // 일반 레벨 복귀
            hud.SetExperience(0, 10); // 일반 경험치 복귀
            Require(level.fontSize == 26 && experience.fontSize == 26, "일반 글자 크기 복원 실패"); // 기본 글자 크기 복원 확인
            SnakeBodyManager bodyManager = UnityEngine.Object.FindFirstObjectByType<SnakeBodyManager>(); // 실제 전투 몸통 관리
            SnakeHealth snakeHealth = UnityEngine.Object.FindFirstObjectByType<SnakeHealth>(); // 실제 피해와 공용 체력 연결
            Require(bodyManager != null && snakeHealth != null && bodyManager.CurrentBodyCount == 3 && bodyManager.TryGainBodyFromLevelUp(), "실제 몸통 네 칸 성장 검증 준비 실패"); // 몸통 변경 이벤트로 네 칸 구성
            snakeHealth.GetComponent<SnakeInvulnerability>()?.ClearInvulnerability(); // 피해 시험용 초기 무적 해제
            snakeHealth.ShieldController?.Clear(); // 피해를 흡수하는 보호막 제거
            snakeHealth.ResetHealth(); // 몸통 피해 전 실제 체력 복구
            int damage = Mathf.CeilToInt(snakeHealth.MaximumHealth / CharacterRunInitializer.DamageReceivedMultiplier) + 1; // 몸통 하나가 잘리고 피해가 다음 칸에 남는 수치
            Require(snakeHealth.TakeDamage(damage) && bodyManager.CurrentBodyCount == 3 && bodyManager.EarnedBodyCount == 4 && healthFill.rectTransform.anchorMax.x < 0.75f && healthTrack.Find("BodyHealthDivider_3").GetComponent<Image>().enabled, "실제 피해로 잘린 몸통 칸의 체력바가 갱신되지 않았습니다."); // 실제 피해 후 빈 칸과 남은 칸 체력 확인
            snakeHealth.ResetHealth(); // 남은 몸통 공용 체력 회복
            Require(bodyManager.TryRepairBody() && bodyManager.CurrentBodyCount == 4 && Mathf.Approximately(healthFill.rectTransform.anchorMax.x, 1f), "실제 몸통 복구 후 체력 칸이 채워지지 않았습니다."); // 실제 복구 이벤트와 전체 체력바 확인
        } // 함수 종료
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
                Debug.Log("[Day74HUDLayout] PASS: " + message); // 성공 결과 기록
            } // 조건 종료
            else // 실패 여부 확인
            { // 조건 시작
                Debug.LogError("[Day74HUDLayout] FAIL: " + message); // 실패 결과 기록
            } // 조건 종료
            EditorApplication.Exit(code); // 배치 종료
        } // 함수 종료
    } // 시험 종료
} // 영역 종료
