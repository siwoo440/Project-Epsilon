using System; // 실제 예외와 대기 조건
using System.Collections; // 실제 프레임 대기
using ProjectEpsilon.Combat; // 실제 포탑 장착
using ProjectEpsilon.Core; // 실제 게임 상태
using ProjectEpsilon.Data; // 실제 시작 포탑 데이터
using ProjectEpsilon.Player; // 실제 몸통과 캐릭터
using ProjectEpsilon.Progression; // 실제 저장과 해금
using ProjectEpsilon.UI; // 실제 화면과 씬 역할
using ProjectEpsilon.World; // 실제 맵 선택
using UnityEditor; // 실제 배치 제어
using UnityEditor.SceneManagement; // 실제 시작 씬 열기
using UnityEngine; // Unity 실행 기능
using UnityEngine.EventSystems; // 실제 UI 이벤트
using UnityEngine.InputSystem.UI; // 실제 UI 입력 모듈
using UnityEngine.SceneManagement; // 실제 씬 상태
using UnityEngine.UI; // 실제 버튼 입력

namespace ProjectEpsilon.Editor // 실제 배치 시험 영역
{
    [InitializeOnLoad] // 실제 플레이 모드 재연결
    public static class AutomatedSceneFlowVerification // 실제 분리 씬 전환 시험
    {
        private const string Key = "EpsilonSceneFlowVerification"; // 실제 시험 진행 표식
        private static bool started; // 실제 시험 실행 여부
        static AutomatedSceneFlowVerification() // 실제 도메인 재시작 연결
        {
            if (SessionState.GetBool(Key, false)) // 실제 시험 진행 확인
            {
                EditorApplication.update += Tick; // 실제 시험 시작 감시
            }
        }
        public static void Run() // 실제 Unity 배치 진입점
        {
            EditorSceneManager.OpenScene(SceneFrontendContext.MainMenuPath); // 실제 메인 메뉴 씬 열기
            SessionState.SetBool(Key, true); // 실제 시험 진행 기록
            EditorApplication.update -= Tick; // 기존 감시 제거
            EditorApplication.update += Tick; // 실제 플레이 시작 감시
            EditorApplication.isPlaying = true; // 실제 플레이 모드 시작
        }
        private static void Tick() // 실제 플레이 시작 확인
        {
            if (!EditorApplication.isPlaying || started) // 실제 시작과 중복 확인
            {
                return; // 실제 플레이 시작 대기
            }
            started = true; // 실제 시험 중복 방지
            GameObject runner = new GameObject("SceneFlowVerification"); // 실제 배치 시험 객체
            UnityEngine.Object.DontDestroyOnLoad(runner); // 실제 씬 간 시험 유지
            runner.AddComponent<SceneFlowVerificationRunner>(); // 실제 씬 전환 시험 실행
        }
        public static void Finish(int code, string message) // 실제 배치 종료
        {
            if (code == 0) // 실제 시험 성공 확인
            {
                Debug.Log("[SceneFlowVerification] PASS: " + message); // 실제 성공 결과
            }
            else // 실제 시험 실패 확인
            {
                Debug.LogError("[SceneFlowVerification] FAIL: " + message); // 실제 실패 결과
            }
            SessionState.SetBool(Key, false); // 실제 시험 표식 제거
            EditorApplication.update -= Tick; // 실제 감시 연결 해제
            EditorApplication.Exit(code); // 실제 시험 종료 코드
        }
    }
    public sealed class SceneFlowVerificationRunner : MonoBehaviour // 실제 화면 흐름 시험 실행기
    {
        private IEnumerator Start() // 실제 예외를 포함한 시험 실행
        {
            IEnumerator steps = RunSteps(); // 실제 화면 흐름 단계
            while (true) // 실제 시험 완료까지 반복
            {
                bool moved; // 실제 다음 단계 여부
                try // 실제 시험 단계 실행
                {
                    moved = steps.MoveNext(); // 실제 다음 단계 진행
                }
                catch (Exception error) // 실제 시험 오류 확인
                {
                    AutomatedSceneFlowVerification.Finish(1, error.ToString()); // 실제 오류와 실패 종료
                    yield break; // 추가 시험 중단
                }
                if (!moved) // 실제 시험 완료 확인
                {
                    yield break; // 실제 실행 종료
                }
                yield return steps.Current; // 실제 다음 프레임 대기
            }
        }
        private IEnumerator RunSteps() // 실제 화면과 저장 검증
        {
            bool swampScenario = Array.IndexOf(Environment.GetCommandLineArgs(), "-epsilonSwampScenario") >= 0; // 실제 습지와 기동형 시험 여부
            int targetMap = swampScenario ? 2 : 1; // 실제 시험할 맵 번호
            Require(Application.productName.EndsWith("-Isolated", StringComparison.Ordinal), "User save profile is not isolated."); // 실제 사용자 저장 격리 확인
            yield return null; // 실제 메뉴 초기화 대기
            PlayerPrefs.DeleteKey("ProjectEpsilon.MetaProgress.v1"); // 실제 격리 프로필의 이전 시험 저장 제거
            PlayerPrefs.Save(); // 실제 격리 저장 초기화 반영
            MetaProgressionController menuMeta = MetaProgressionController.Instance; // 실제 메뉴 진행 관리자
            typeof(MetaProgressionController).GetProperty("Service").SetValue(menuMeta, new MetaProgressionService(new PlayerPrefsMetaStorage("ProjectEpsilon.MetaProgress.v1"))); // 실제 초기 저장 서비스 재연결
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.MainMenuPath && Button("FrontendStartButton") != null, "Main menu did not initialize."); // 실제 메인 메뉴 확인
            Image menuTitle = GameObject.Find("FrontendTitle")?.GetComponent<Image>(); // 실제 메인 메뉴 제목 이미지
            Require(menuTitle != null && menuTitle.sprite != null && menuTitle.sprite.name == "SnakeSurvivalTitle" && menuTitle.preserveAspect && !menuTitle.raycastTarget, "메인 메뉴의 뱀 서바이벌 타이틀 이미지가 올바르게 연결되지 않았습니다."); // 타이틀 그림·비율·입력 방해 여부
            Require(GameObject.Find("FrontendSubtitle") == null, "메인 메뉴에서 이전 부제목이 삭제되지 않았습니다."); // 이전 안내 문구 제거 확인
            CanvasScaler menuScaler = GameObject.Find("RunFrontendCanvas")?.GetComponent<CanvasScaler>(); // 분리된 메인 메뉴의 배율 설정
            Require(menuScaler != null && menuScaler.referenceResolution == new Vector2(1920f, 1080f) && menuScaler.screenMatchMode == CanvasScaler.ScreenMatchMode.Expand, "Menu canvas can crop fixed-position controls."); // 메뉴 기준 해상도와 잘림 방지 검증
            VerifyPersonalBests(); // 최고점 저장 규칙 확인
            VerifyTurretCatalog(); // 메인 메뉴의 48종 도감 확인
            InputSystemUIInputModule module = EventSystem.current == null ? null : EventSystem.current.GetComponent<InputSystemUIInputModule>(); // 실제 UI 입력 모듈
            Require(module != null && module.actionsAsset != null, "Main menu input actions missing."); // 실제 UI 입력 구성 확인
            Button("FrontendSettingsButton").onClick.Invoke(); // 실제 메뉴 설정 열기
            yield return null; // 실제 설정 구성 대기
            Button("FrontendInputSettingsButton").onClick.Invoke(); // 실제 키 설정 열기
            yield return null; // 실제 키 설정 표시 대기
            SettingsMenuController settings = FindFirstObjectByType<SettingsMenuController>(); // 실제 기존 키 설정기
            Require(settings != null && settings.IsOpen && Button("InputClose") != null, "Standalone input settings did not open."); // 실제 메뉴 키 설정 확인
            CanvasScaler inputScaler = GameObject.Find("StandaloneInputCanvas")?.GetComponent<CanvasScaler>(); // 분리된 키 설정의 배율 설정
            Require(inputScaler != null && inputScaler.referenceResolution == menuScaler.referenceResolution && inputScaler.screenMatchMode == menuScaler.screenMatchMode, "Input settings can crop fixed-position controls."); // 메뉴와 키 설정의 동일 배율 검증
            Button("InputClose").onClick.Invoke(); // 실제 키 설정 닫기
            yield return null; // 실제 입력 복귀 대기
            Button("FrontendSettingsBackButton").onClick.Invoke(); // 실제 메인 메뉴 복귀
            yield return null; // 실제 메뉴 갱신 대기
            Button("FrontendStartButton").onClick.Invoke(); // 실제 준비 씬 이동
            yield return null; // 실제 준비 씬 초기화 대기
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.PreparationPath && Button("FrontendCharacterButton2") != null, "Preparation character screen missing."); // 실제 캐릭터 선택 확인
            RectTransform mapIcon = GameObject.Find("FrontendMapSelectIcon")?.GetComponent<RectTransform>(); // 실제 지도 아이콘 위치
            RectTransform mapLabel = Button("FrontendCharactersNextButton").GetComponentInChildren<Text>().rectTransform; // 실제 맵 선택 글자 위치
            Require(mapIcon != null && mapIcon.anchoredPosition.x < 0f && mapLabel.anchoredPosition.x > 0f && mapIcon.anchoredPosition.x + mapIcon.rect.width / 2f <= mapLabel.anchoredPosition.x - mapLabel.rect.width / 2f, "Map icon and label layout invalid."); // 아이콘과 글자의 순서 및 겹침 확인
            for (int index = 0; index < 6; index++) // 실제 전체 캐릭터 확인
            { // 반복 시작
                Button characterButton = Button("FrontendCharacterButton" + index); // 실제 캐릭터 버튼
                Require(characterButton.interactable && !characterButton.GetComponentInChildren<Text>().text.Contains("잠김"), "캐릭터 선택 또는 잠금 문구 오류: " + index); // 모든 캐릭터 사용 확인
                CharacterData expectedCharacter = FindFirstObjectByType<SceneFrontendContext>().GetCharacter(index); // 실제 캐릭터 데이터
                characterButton.onClick.Invoke(); // 실제 캐릭터 선택
                yield return null; // 실제 선택 화면 갱신 대기
                Require(CharacterRunInitializer.SelectedCharacter == expectedCharacter, "캐릭터 선택 적용 실패: " + index); // 실제 선택 결과 확인
            } // 반복 종료
            Button("FrontendCharacterButton1").onClick.Invoke(); // 실제 기동형 선택
            yield return null; // 실제 기동형 정보 갱신 대기
            Require(CharacterRunInitializer.SelectedCharacter != null && CharacterRunInitializer.SelectedCharacter.Id == "mobile", "새 저장의 기동형 선택 실패"); // 보스 처치 전 기동형 선택 확인
            Button(swampScenario ? "FrontendCharacterButton1" : "FrontendCharacterButton2").onClick.Invoke(); // 실제 기동형 또는 중장형 선택
            yield return null; // 실제 캐릭터 정보 갱신 대기
            CharacterData selected = CharacterRunInitializer.SelectedCharacter; // 실제 선택된 캐릭터
            Require(selected != null && selected.Id == (swampScenario ? "mobile" : "heavy"), "Character selection was not retained."); // 실제 선택 데이터 확인
            WeaponData turret = selected.StartingWeapons.Weapons[1]; // 실제 두 번째 시작 포탑
            Button("FrontendCharactersNextButton").onClick.Invoke(); // 실제 맵 선택 이동
            yield return null; // 실제 맵 화면 갱신 대기
            Require(Button("FrontendMapButton0").GetComponentInChildren<Text>().text.StartsWith("평원") && Button("FrontendMapButton1").GetComponentInChildren<Text>().text.StartsWith("폐허") && Button("FrontendMapButton2").GetComponentInChildren<Text>().text.StartsWith("습지"), "Map display names invalid."); // 실제 세 맵 표시 이름 확인
            for (int index = 0; index < 3; index++) // 실제 전체 맵 확인
            { // 반복 시작
                Button mapButton = Button("FrontendMapButton" + index); // 실제 맵 버튼
                Require(mapButton.interactable && !mapButton.GetComponentInChildren<Text>().text.Contains("잠김"), "맵 선택 또는 잠금 문구 오류: " + index); // 모든 맵 사용 확인
            } // 반복 종료
            MetaProgressionController preparationMeta = MetaProgressionController.Instance; // 실제 준비 화면 저장 관리자
            Require(!preparationMeta.Service.FinishedFirstRun && !preparationMeta.Service.IsMapUnlocked(1) && !preparationMeta.Service.IsMapUnlocked(2) && !preparationMeta.Service.IsCharacterUnlocked(0) && !preparationMeta.Service.TryPurchase(MetaNode.Health), "새 저장 또는 영구 성장 제한 변경"); // 기록과 성장 조건 보존 확인
            Require(!preparationMeta.IsTurretUnlocked(AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/PrototypeColdWave.asset")), "포탑 해금 조건 변경"); // 별도 포탑 해금 유지 확인
            Button("FrontendMapButton2").onClick.Invoke(); // 실제 습지 선택
            yield return null; // 실제 습지 선택 갱신 대기
            Require(FindFirstObjectByType<SceneFrontendContext>().SelectedMap == 2, "새 저장의 습지 선택 실패"); // 보스 처치 전 습지 선택 확인
            Button("FrontendMapButton" + targetMap).onClick.Invoke(); // 실제 시험 맵 선택
            yield return null; // 실제 선택 맵 갱신 대기
            Button("FrontendMapsNextButton").onClick.Invoke(); // 실제 포탑 선택 이동
            float loadDeadline = Time.realtimeSinceStartup + 30f; // 실제 씬 로딩 제한 시각
            while (Time.realtimeSinceStartup < loadDeadline && (SceneManager.GetActiveScene().path != SceneFrontendContext.GamePath || FindFirstObjectByType<StartingWeaponSelection>() == null || !FindFirstObjectByType<StartingWeaponSelection>().IsSelecting)) // 실제 맵의 포탑 선택 대기
            { // 반복 시작
                yield return null; // 실제 게임 씬 초기화 대기
            } // 반복 종료
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.GamePath && FindFirstObjectByType<StartingWeaponSelection>() != null && FindFirstObjectByType<StartingWeaponSelection>().IsSelecting, "Game scene starting selection missing."); // 실제 맵 안 시작 선택 확인
            StartingWeaponBatchHelper.HandleStartingSelection(1); // 실제 두 번째 포탑 선택
            for (int frame = 0; frame < 120 && (GameManager.Instance == null || !GameManager.Instance.IsPlaying); frame++) // 실제 전투 시작 대기
            {
                yield return null; // 실제 씬 초기화 프레임 대기
            }
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.GamePath && GameManager.Instance != null && GameManager.Instance.IsPlaying, "Game scene did not start."); // 실제 전투 씬과 시작 확인
            SnakeBodyManager body = FindFirstObjectByType<SnakeBodyManager>(); // 실제 몸통 관리자
            SnakeHealth health = FindFirstObjectByType<SnakeHealth>(); // 실제 공용 체력
            SnakeWeaponManager weapons = FindFirstObjectByType<SnakeWeaponManager>(); // 실제 장착 관리자
            PrototypeMapSelection maps = FindFirstObjectByType<PrototypeMapSelection>(); // 실제 적용 맵
            Require(CharacterRunInitializer.ActiveCharacter == selected && body != null && body.CurrentBodyCount == selected.StartingBodyCount && health != null && health.MaximumHealth == Mathf.RoundToInt(selected.BodyMaxHealth) && weapons != null && weapons.Slots[0].Weapon == turret && maps != null && maps.SelectedIndex == targetMap, $"Prepared data mismatch: selected={selected?.Id}, active={CharacterRunInitializer.ActiveCharacter?.Id}, body={body?.CurrentBodyCount}, hp={health?.MaximumHealth}, weapon={weapons?.Slots[0].Weapon?.Id}, expected={turret?.Id}, map={maps?.SelectedIndex}."); // 실제 선택과 능력치 전달 확인
            VerifySkin(selected); // 전투 진입 시 선택 외형 확인
            Require(body.TryGainBodyFromLevelUp() && body.TryRemoveBody() && body.TryRepairBody(), "Could not grow and repair selected skin."); // 실제 성장과 복구 확인
            VerifySkin(selected); // 성장과 복구 후 외형 확인
            MetaProgressionController meta = MetaProgressionController.Instance; // 실제 전투 성과 관리자
            SceneFlowMemoryStorage storage = new SceneFlowMemoryStorage(); // 실제 저장 실패 시험 저장소
            MetaProgressionService service = new MetaProgressionService(storage); // 실제 임시 저장 서비스
            typeof(MetaProgressionController).GetProperty("Service").SetValue(meta, service); // 실제 시험 저장소 교체
            SnakeExperience.Current.Configure(1000000, 1f); // 점수 검증 동안 전투 레벨업 대기 방지
            SnakeExperience.Current.AddExperience(510); // 보스 처치 전 계정 레벨 기준을 넘는 경험치 점수
            int abandonedScore = meta.CurrentScore; // 포기 직전 현재 점수 보관
            Require(abandonedScore >= 5100 && meta.ExperienceScore > 0, "경험치 획득 직후 현재 점수 갱신 실패"); // 실제 플레이 중 점수 확인
            storage.FailWrite = true; // 실제 저장 실패 재현
            GameManager.Instance.AbandonRun(); // 실제 런 포기와 성과 저장
            yield return null; // 실제 결과 씬 전환 대기
            yield return null; // 실제 결과 화면 생성 대기
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.ResultsPath && meta.HasPendingSave && Button("FrontendRetryButton") != null, "Results or failed save state was lost."); // 실제 결과와 저장 실패 보존 확인
            Text abandonedTotal = GameObject.Find("FrontendTotalScore")?.GetComponent<Text>(); // 실제 패배 결과 씬의 총점
            Require(meta.ScoreFinalized && meta.CurrentScore == abandonedScore && meta.BossScore == 0 && abandonedTotal != null && abandonedTotal.text.Contains(abandonedScore.ToString("N0")) && service.AccountLevel == 1 && service.Cores == 0, "패배 총점 또는 저장 실패 시 계정 진행 상태 오류"); // 패배 총점은 표시하고 코어는 저장 성공까지 대기
            Button("FrontendRetryButton").onClick.Invoke(); // 실제 저장 실패 중 재도전
            yield return null; // 실제 실패 처리 대기
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.ResultsPath && meta.HasPendingSave, "Failed save did not block retry."); // 실제 저장 실패의 이동 차단 확인
            storage.FailWrite = false; // 실제 저장 성공 복원
            Button("FrontendRetryButton").onClick.Invoke(); // 실제 재도전 재시도
            loadDeadline = Time.realtimeSinceStartup + 30f; // 실제 재도전 로딩 제한 시각
            while (Time.realtimeSinceStartup < loadDeadline && (SceneManager.GetActiveScene().path != SceneFrontendContext.GamePath || FindFirstObjectByType<StartingWeaponSelection>() == null || !FindFirstObjectByType<StartingWeaponSelection>().IsSelecting)) // 실제 맵의 재도전 선택 대기
            { // 반복 시작
                yield return null; // 실제 새 전투 씬 초기화 대기
            } // 반복 종료
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.GamePath && FindFirstObjectByType<StartingWeaponSelection>() != null && FindFirstObjectByType<StartingWeaponSelection>().IsSelecting && storage.Content != null, "Retry did not save and return to turret selection."); // 실제 저장 후 맵의 포탑 재선택 확인
            var restoredAccount = new MetaProgressionService(storage); // 재시도에서 확정된 계정 재로드
            Require(restoredAccount.AccountLevel == 1 + abandonedScore / restoredAccount.AccountScorePerLevel && restoredAccount.AccountScoreProgress == abandonedScore % restoredAccount.AccountScorePerLevel && restoredAccount.GetPersonalBest(targetMap, selected.Id) == abandonedScore && restoredAccount.Cores == restoredAccount.AccountLevel - 1, "저장 재시도 후 패배 점수와 코어 불일치"); // 스코어와 레벨 보상 및 최고점의 동시 저장 확인
            StartingWeaponBatchHelper.HandleStartingSelection(1); // 실제 같은 포탑 재도전
            for (int frame = 0; frame < 120 && (GameManager.Instance == null || !GameManager.Instance.IsPlaying); frame++) // 실제 재도전 시작 대기
            {
                yield return null; // 실제 재도전 초기화 프레임 대기
            }
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.GamePath && GameManager.Instance != null && GameManager.Instance.IsPlaying && CharacterRunInitializer.ActiveCharacter.Id == selected.Id && FindFirstObjectByType<PrototypeMapSelection>().SelectedIndex == targetMap, "Retry lost selected character or map."); // 실제 재도전 캐릭터와 맵 확인
            VerifySkin(selected); // 재도전 후 선택 외형 확인
            GameObject bossObject = new GameObject("SceneFlowTestBoss"); // 실제 등록할 시험 보스
            WeaponTarget boss = bossObject.AddComponent<WeaponTarget>(); // 실제 공격 대상
            Require(GameManager.Instance.RegisterFinalBoss(boss), "Could not register final boss."); // 실제 보스 등록 확인
            boss.TakeDamage(1000f); // 실제 등록 보스 처치
            yield return null; // 실제 결과 씬 전환 대기
            yield return null; // 실제 결과 버튼 생성 대기
            GameObject titleObject = GameObject.Find("FrontendTitle"); // 실제 결과 제목 객체
            Text title = titleObject == null ? null : titleObject.GetComponent<Text>(); // 실제 결과 제목
            Require(title != null && title.text == "승리" && MetaProgressionController.Instance.Service.IsMapUnlocked(2) == !swampScenario, "Victory result or boss unlock was lost."); // 실제 승리 표시와 다음 맵 해금 확인
            Text scoreDetails = GameObject.Find("FrontendScoreDetails")?.GetComponent<Text>(); // 실제 분리 결과 씬의 점수 상세
            Text scoreTotal = GameObject.Find("FrontendTotalScore")?.GetComponent<Text>(); // 실제 분리 결과 씬의 총점
            Text record = GameObject.Find("FrontendPersonalBest")?.GetComponent<Text>(); // 실제 저장 최고점
            Require(record != null && MetaProgressionController.Instance.LastRunPersonalBest == MetaProgressionController.Instance.CurrentScore, "Victory best score was not saved or shown."); // 승리 저장과 결과 화면의 최고점 확인
            Require(scoreDetails != null && scoreDetails.text.Contains("보스 처치") && !scoreDetails.text.Contains("총점") && scoreTotal != null && scoreTotal.text.Contains("총점"), "Victory score details or total missing in results scene."); // 실제 씬 전환 후 점수 항목과 독립 총점 확인
            Button("FrontendResultMainButton").onClick.Invoke(); // 실제 메인 메뉴 복귀
            yield return null; // 실제 종료 관리자 제거 대기
            yield return null; // 실제 메뉴 씬 로드 대기
            yield return null; // 실제 메뉴 화면 생성 대기
            Require(SceneManager.GetActiveScene().path == SceneFrontendContext.MainMenuPath && GameManager.Instance == null && Button("FrontendStartButton") != null, "Main menu return kept old game state."); // 실제 이전 전투 정리 확인
            AutomatedSceneFlowVerification.Finish(0, "Menu, controls, preparation, selected loadout, save failure, retry and main menu passed."); // 실제 전체 시험 성공
        }
        private static void VerifyPersonalBests() // 기존 저장과 저장 실패의 최고점 검증
        { // 함수 시작
            var storage = new SceneFlowMemoryStorage(); // 사용자 저장과 분리된 시험 저장소
            var service = new MetaProgressionService(storage); // 실제 진행 저장 서비스
            Require(service.TryCompleteRun("first", 1200d, 100, 4, true, 0, "heavy", 70000), "Initial best was not stored."); // 첫 승리 최고점 기록
            Require(service.TryCompleteRun("lower", 1200d, 100, 4, true, 0, "heavy", 60000), "Lower score run was not saved."); // 낮은 점수의 런은 별도 저장
            Require(service.TryCompleteRun("loss", 100d, 0, 0, false, 0, "heavy", 55000), "Defeat run was not saved."); // 기존 최고점보다 낮은 패배 기록 저장
            Require(service.TryCompleteRun("other", 1200d, 100, 4, true, 1, "heavy", 71000), "Second map score was not stored."); // 다른 맵 점수 독립 저장
            Require(service.TryCompleteRun("mobile", 1200d, 100, 4, true, 0, "mobile", 72000), "Second character score was not stored."); // 다른 캐릭터 점수 독립 저장
            storage.FailWrite = true; // 저장 실패 조건 준비
            Require(!service.TryCompleteRun("retry", 1200d, 100, 4, true, 0, "heavy", 80000) && service.GetPersonalBest(0, "heavy") == 70000, "Failed save overwrote a personal best."); // 저장 실패 시 이전 점수 유지
            storage.FailWrite = false; // 저장 성공 조건 복구
            Require(service.TryCompleteRun("retry", 1200d, 100, 4, true, 0, "heavy", 80000), "Personal best retry failed."); // 같은 런의 저장 재시도
            var reloaded = new MetaProgressionService(storage); // 저장된 실제 JSON 다시 읽기
            Require(reloaded.GetPersonalBest(0, "heavy") == 80000 && reloaded.GetPersonalBest(1, "heavy") == 71000 && reloaded.GetPersonalBest(0, "mobile") == 72000 && reloaded.GetPersonalBest(2, "mobile") == 0, "Personal best was lost or mixed across profiles."); // 맵과 캐릭터별 최고점 분리 확인
        } // 함수 종료

        private static void VerifyTurretCatalog() // 메뉴의 포탑 목록과 상세 확인
        { // 함수 시작
            Button("FrontendTurretCatalogButton").onClick.Invoke(); // 실제 포탑 도감 열기
            RunFrontendController frontend = RunFrontendController.Instance; // 실제 도감 화면 관리자
            var selectedWeapon = typeof(RunFrontendController).GetField("catalogWeapon", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); // 도감 선택 포탑 필드
            for (int index = 0; index < 8; index++) // 모든 속성 탭 확인
            { // 반복 시작
                Button tab = Button("FrontendCatalogAttribute" + index); // 현재 속성 탭 조회
                Require(tab != null, "Turret catalog attribute tab missing."); // 실제 탭 존재 확인
                if (tab.interactable) // 선택하지 않은 탭 확인
                { // 조건 시작
                    tab.onClick.Invoke(); // 해당 속성 포탑 표시
                } // 조건 종료
                Require(Button("FrontendCatalogTurret5") != null && Button("FrontendCatalogTurret6") == null, "Catalog attribute does not contain exactly six turrets."); // 각 속성의 여섯 포탑 확인
                for (int turretIndex = 0; turretIndex < 6; turretIndex++) // 해당 속성의 모든 포탑 상세 확인
                { // 반복 시작
                    Button turret = Button("FrontendCatalogTurret" + turretIndex); // 실제 포탑 버튼 조회
                    Require(turret != null, "Catalog turret button missing."); // 포탑 버튼이 표시되는지 확인
                    if (turret.interactable) // 아직 선택하지 않은 포탑 확인
                    { // 조건 시작
                        turret.onClick.Invoke(); // 해당 포탑 상세 열기
                    } // 조건 종료
                    Text effects = GameObject.Find("FrontendCatalogEffects")?.GetComponent<Text>(); // 실제 등급 표시 확인
                    Require(effects != null && effects.text.Contains("★3") && effects.text.Contains("★5"), "Catalog grade details missing."); // 모든 포탑의 등급 상세 확인
                    WeaponData weapon = selectedWeapon?.GetValue(frontend) as WeaponData; // 현재 도감의 선택 포탑
                    Image artwork = GameObject.Find("FrontendCatalogIcon")?.GetComponent<Image>(); // 현재 도감의 포탑 그림
                    Require(weapon != null && weapon.Artwork != null && artwork != null && artwork.sprite == weapon.Artwork, "도감 그림과 장착 그림 불일치"); // 도감과 전투의 공용 그림 확인
                } // 반복 종료
            } // 반복 종료
            Button("FrontendCatalogBack").onClick.Invoke(); // 실제 메인 메뉴 복귀
            Require(Button("FrontendStartButton") != null, "Catalog did not return to menu."); // 시작 버튼 복귀 확인
        } // 함수 종료

        private static void VerifySkin(CharacterData selected) // 선택 외형의 실제 표시 확인
        { // 함수 시작
            SnakeMovement player = FindFirstObjectByType<SnakeMovement>(); // 실제 플레이어 조회
            SnakeBodyManager body = FindFirstObjectByType<SnakeBodyManager>(); // 실제 몸통 관리자 조회
            SpriteRenderer head = player == null ? null : player.GetComponent<SpriteRenderer>(); // 실제 머리 표시기 조회
            Require(head != null && head.sprite == selected.BattleHeadSprite && SameTint(head.color, selected.BattleTint), "Selected head skin was not retained."); // 선택 머리 외형 확인
            Require(body != null && body.TailSegment != null, "Selected tail is missing."); // 선택 꼬리 존재 확인
            SpriteRenderer tail = body.TailSegment.GetComponent<SpriteRenderer>(); // 실제 꼬리 표시기 조회
            Require(tail != null && tail.sprite == selected.BattleTailSprite && SameTint(tail.color, selected.BattleTint), "Selected tail skin was not retained."); // 선택 꼬리 외형 확인
            foreach (SnakeSegment segment in body.BodySegments) // 실제 몸통 순회
            { // 반복 시작
                SpriteRenderer part = segment == null ? null : segment.GetComponent<SpriteRenderer>(); // 몸통 표시기 조회
                Require(part != null && part.sprite == selected.BattleBodySprite && SameTint(part.color, selected.BattleTint), "Selected body skin was not retained."); // 선택 몸통 외형 확인
            } // 반복 종료
        } // 함수 종료
        private static bool SameTint(Color actual, Color expected) // 점멸 투명도와 별개로 색상 비교
        { // 함수 시작
            return Mathf.Approximately(actual.r, expected.r) && Mathf.Approximately(actual.g, expected.g) && Mathf.Approximately(actual.b, expected.b); // 전투 색상 비교 결과
        } // 함수 종료
        private static Button Button(string name) // 실제 활성 버튼 조회
        {
            GameObject item = GameObject.Find(name); // 실제 화면 객체 검색
            return item == null ? null : item.GetComponent<Button>(); // 실제 버튼 반환
        }
        private static void Require(bool condition, string message) // 실제 시험 조건 확인
        {
            if (!condition) // 실제 조건 실패 확인
            {
                throw new InvalidOperationException(message); // 실제 시험 중단
            }
        }
    }
    public sealed class SceneFlowMemoryStorage : IMetaStorage // 실제 저장 실패 시험 저장소
    {
        public string Content; // 실제 저장 내용
        public bool FailWrite; // 실제 저장 실패 여부
        public bool TryRead(out string json) // 실제 시험 저장 읽기
        {
            json = Content; // 실제 저장 내용 반환
            return true; // 실제 읽기 성공
        }
        public bool TryWrite(string json) // 실제 시험 저장 기록
        {
            if (FailWrite) // 실제 저장 실패 확인
            {
                return false; // 실제 기록 실패 반환
            }
            Content = json; // 실제 저장 내용 기록
            return true; // 실제 기록 성공
        }
    }
}
