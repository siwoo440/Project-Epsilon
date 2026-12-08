using System; // 실제 시간과 동작
using ProjectEpsilon.Core; // 실제 게임 상태
using ProjectEpsilon.Data; // 실제 캐릭터 데이터
using ProjectEpsilon.Player; // 실제 캐릭터 선택
using ProjectEpsilon.Progression; // 실제 진행과 포탑 선택
using ProjectEpsilon.World; // 실제 맵 선택
using UnityEngine; // Unity 화면 기능
using UnityEngine.SceneManagement; // 실제 화면 씬 전환
using UnityEngine.InputSystem; // 안내 취소 입력
using UnityEngine.UI; // 실제 화면과 버튼

namespace ProjectEpsilon.UI // 실제 메뉴 영역
{ // 이름 공간 시작
    public enum FrontendStage // 실제 화면 단계
    { // 형식 시작
        Main, Characters, Maps, Weapons, Playing, Paused, Settings, Results, Tutorial, TurretCatalog // 실제 메뉴 흐름
    } // 형식 종료
    [DefaultExecutionOrder(300)] // 기존 시작 데이터 이후 화면 구성
    public sealed class RunFrontendController : MonoBehaviour // 실제 메뉴와 런 흐름
    { // 형식 시작
        private static bool retryNext; // 실제 재도전 진입 예약
        private static int retryMap; // 실제 재도전 맵
        private Canvas canvas; // 실제 화면 캔버스
        private CanvasGroup group; // 실제 입력 우선권
        private RectTransform panel; // 실제 메뉴 배경
        private Font font; // 실제 기본 화면 글꼴
        private bool ownsFont; // 실제 생성 글꼴 소유 여부
        private SettingsMenuController inputSettings; // 기존 입력 설정 화면
        private CharacterRunInitializer characters; // 실제 캐릭터 선택기
        private PrototypeMapSelection maps; // 실제 맵 선택기
        private StartingWeaponSelection startingWeapons; // 실제 포탑 선택기
        private FrontendOptions options; // 실제 화면과 음량 설정
        private FrontendStage settingsReturn; // 설정 닫기 복귀 화면
        private SceneFrontendContext sceneContext; // 실제 분리 화면 데이터
        private const string TutorialCompletedKey = "ProjectEpsilon.TutorialCompleted.v1"; // 첫 안내 완료 저장 키
        private const int TutorialPageCount = 8; // 기획서 안내 단계 수
        private bool tutorialAutoChecked; // 첫 안내 자동 확인 여부
        private bool tutorialOwnsPause; // 안내가 시작한 일시정지 여부
        private int tutorialPage; // 현재 안내 단계
        private WeaponAttribute catalogAttribute; // 현재 도감 속성
        private WeaponData catalogWeapon; // 현재 도감 포탑
        public static RunFrontendController Instance { get; private set; } // 실제 메뉴 관리자
        public FrontendStage Stage { get; private set; } // 실제 현재 단계
        public Font DisplayFont => font; // 실제 화면의 한글 우선 글꼴
        public float ScreenShakeStrength => options != null && options.IsAvailable ? options.Shake / 100f : 0f; // 저장 설정의 화면 흔들림 배율
        public bool IsMainMenu => Stage == FrontendStage.Main; // 실제 주 메뉴 여부
        public bool AllowsStartingWeaponSelection => Stage == FrontendStage.Weapons; // 실제 포탑 선택 허용
        private void Awake() // 실제 관리자 등록
        { // 함수 시작
            Instance = this; // 실제 현재 화면 등록
            sceneContext = GetComponent<SceneFrontendContext>(); // 실제 독립 씬 구성 조회
            options = new FrontendOptions(); // 실제 저장된 화면 설정
        } // 함수 종료
        private void Start() // 실제 시작 화면 구성
        { // 함수 시작
            inputSettings = FindFirstObjectByType<SettingsMenuController>(); // 기존 입력 설정 조회
            characters = FindFirstObjectByType<CharacterRunInitializer>(); // 실제 캐릭터 선택 조회
            maps = FindFirstObjectByType<PrototypeMapSelection>(); // 실제 맵 선택 조회
            startingWeapons = FindFirstObjectByType<StartingWeaponSelection>(); // 실제 시작 포탑 조회
            font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Noto Sans CJK KR", "Arial" }, 32); // 한글 우선 시스템 글꼴
            ownsFont = font != null; // 실제 생성 글꼴 소유 기록
            if (font == null) // 실제 시스템 글꼴 확인
            { // 조건 시작
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // Unity 기본 화면 글꼴
            } // 조건 종료
            LevelUpPanelController rewardPanel = FindFirstObjectByType<LevelUpPanelController>(FindObjectsInactive.Include); // 실제 포탑과 아이템 보상 화면
            WeaponMergePanelController mergePanel = FindFirstObjectByType<WeaponMergePanelController>(FindObjectsInactive.Include); // 실제 포탑 합성 화면
            rewardPanel?.ApplyDisplayFont(font); // 실제 보상 화면 한글 글꼴 적용
            mergePanel?.ApplyDisplayFont(font); // 실제 합성 화면 한글 글꼴 적용
            HUDController hud = FindFirstObjectByType<HUDController>(FindObjectsInactive.Include); // 실제 기존 전투 HUD
            if (hud != null) // 실제 전투 HUD 확인
            { // 조건 시작
                HudTextLocalizer.Apply(hud.transform, font); // 실제 기존 문구와 한글 글꼴 적용
            } // 조건 종료
            GameObject canvasObject = new GameObject("RunFrontendCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup)); // 실제 메뉴 캔버스 생성
            canvasObject.transform.SetParent(transform, false); // 실제 관리자에 화면 연결
            canvas = canvasObject.GetComponent<Canvas>(); // 실제 캔버스 조회
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // 실제 화면 위 표시
            canvas.sortingOrder = 30; // 기존 선택 화면 위 표시
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); // 실제 크기 조정기
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // 해상도별 크기 조정
            scaler.referenceResolution = new Vector2(1920f, 1080f); // 실제 기준 해상도
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // 기준 가로와 세로가 화면에 모두 들어오는 배율
            group = canvasObject.GetComponent<CanvasGroup>(); // 실제 입력 차단기
            GameObject panelObject = new GameObject("FrontendPanel", typeof(RectTransform), typeof(Image)); // 실제 단계 배경
            panelObject.transform.SetParent(canvasObject.transform, false); // 실제 캔버스에 배경 연결
            panel = panelObject.GetComponent<RectTransform>(); // 실제 배경 위치
            panel.anchorMin = Vector2.zero; // 실제 화면 왼쪽 아래
            panel.anchorMax = Vector2.one; // 실제 화면 오른쪽 위
            panel.offsetMin = Vector2.zero; // 실제 화면 여백 제거
            panel.offsetMax = Vector2.zero; // 실제 화면 여백 제거
            panelObject.GetComponent<Image>().color = new Color(0.025f, 0.05f, 0.085f, 0.97f); // 실제 어두운 배경
            if (sceneContext != null) // 실제 분리 화면 확인
            { // 조건 시작
                if (sceneContext.Kind == SceneFrontendKind.MainMenu) // 실제 메인 메뉴 씬 확인
                { // 조건 시작
                    SceneFrontendContext.ResetFlow(); // 이전 런의 화면 흐름 정리
                    CreateStandaloneInputSettings(); // 실제 메뉴의 키 설정 구성
                    Show(FrontendStage.Main); // 실제 첫 메뉴 표시
                } // 조건 종료
                else if (sceneContext.Kind == SceneFrontendKind.Preparation) // 실제 출격 준비 씬 확인
                { // 조건 시작
                    Show(FrontendStage.Characters); // 실제 새 출격 캐릭터 화면
                } // 조건 종료
                else // 실제 결과 씬 확인
                { // 조건 시작
                    Show(FrontendStage.Results); // 실제 런 결과 표시
                } // 조건 종료
                return; // 기존 단일 씬 시작 처리 생략
            } // 조건 종료
            if (SceneFrontendContext.TakeStart(out int selectedMap)) // 분리 준비 씬의 출격 확인
            { // 조건 시작
                Show(FrontendStage.Weapons); // 실제 시작 포탑 선택 허용
                bool mapApplied = maps != null && maps.SelectMap(selectedMap); // 청크 생성 전 실제 선택 맵 적용
                startingWeapons?.RefreshStartingDisplay(); // 실제 캐릭터의 시작 후보 갱신
                if (!mapApplied || startingWeapons == null || !startingWeapons.IsSelecting) // 실제 맵과 시작 카드 확인
                { // 조건 시작
                    Debug.LogError("[뱀 서바이벌] 선택한 맵 또는 시작 포탑 카드를 준비하지 못했습니다."); // 실제 출격 오류 표시
                } // 조건 종료
                return; // 실제 분리 씬 출격 처리 완료
            } // 조건 종료
            if (retryNext) // 실제 재도전 예약 확인
            { // 조건 시작
                retryNext = false; // 실제 중복 예약 제거
                maps?.SelectMap(retryMap); // 이전 맵 복원
                startingWeapons?.RefreshStartingDisplay(); // 실제 맵 안내 복원
                Show(FrontendStage.Weapons); // 실제 포탑 선택 복귀
            } // 조건 종료
            else // 일반 시작 확인
            { // 조건 시작
                Show(GameManager.Instance != null && GameManager.Instance.IsPlaying ? FrontendStage.Playing : FrontendStage.Main); // 실제 게임 상태에 맞는 화면
            } // 조건 종료
        } // 함수 종료
        private void Update() // 실제 화면 상태 동기화
        { // 함수 시작
            if (canvas == null) // 실제 초기화 확인
            { // 조건 시작
                return; // 화면 구성 대기
            } // 조건 종료
            bool inputOpen = inputSettings != null && inputSettings.IsOpen; // 기존 입력 설정 상태
            bool growthOpen = MetaProgressionController.Instance != null && MetaProgressionController.Instance.Menu != null && MetaProgressionController.Instance.Menu.IsOpen; // 실제 성장 화면 상태
            canvas.enabled = !inputOpen; // 기존 설정 화면 표시 우선
            group.blocksRaycasts = !inputOpen && !growthOpen; // 실제 화면 입력 우선권
            if (Stage == FrontendStage.TurretCatalog && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) // 도감 키보드 복귀 입력
            { // 조건 시작
                Show(FrontendStage.Main); // 메인 메뉴 복귀
                return; // 같은 프레임의 추가 화면 처리 생략
            } // 조건 종료
            if (Stage == FrontendStage.Tutorial && !inputOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) // 안내 취소 입력 확인
            { // 조건 시작
                FinishTutorial(); // 안내 종료와 이전 화면 복귀
                return; // 같은 프레임의 다른 화면 처리 방지
            } // 조건 종료
            GameManager game = GameManager.Instance; // 실제 게임 관리자
            if (game == null) // 실제 관리자 확인
            { // 조건 시작
                return; // 추가 화면 처리 차단
            } // 조건 종료
            if ((game.CurrentState == GameState.Victory || game.CurrentState == GameState.Defeated) && Stage != FrontendStage.Results) // 실제 종료 확인
            { // 조건 시작
                if (sceneContext == null && SceneFrontendContext.UsesSeparateScenes) // 실제 분리 씬 런 확인
                { // 조건 시작
                    canvas.gameObject.SetActive(false); // 기존 전투 화면 입력 차단
                    Destroy(canvas.gameObject); // 이전 씬의 메뉴 화면 제거
                    Destroy(this); // 이전 화면 제어기 제거
                    SceneManager.LoadScene(SceneFrontendContext.ResultsPath); // 실제 결과 씬 이동
                    return; // 기존 단일 씬 결과 처리 생략
                } // 조건 종료
                Show(FrontendStage.Results); // 실제 결과 표시
            } // 조건 종료
            else if (game.IsPlaying && Stage != FrontendStage.Playing && Stage != FrontendStage.Settings) // 실제 출격과 외부 재개 확인
            { // 조건 시작
                Show(FrontendStage.Playing); // 실제 전투 화면 표시
            } // 조건 종료
            if (sceneContext == null && game.IsPlaying && Stage == FrontendStage.Playing && !tutorialAutoChecked) // 첫 실제 전투 확인
            { // 조건 시작
                tutorialAutoChecked = true; // 같은 런의 중복 안내 방지
                if (NeedsFirstTutorial()) // 첫 플레이 안내 확인
                { // 조건 시작
                    BeginTutorial(); // 첫 전투 안내 시작
                } // 조건 종료
            } // 조건 종료
        } // 함수 종료
        private void OnDestroy() // 실제 관리자 정리
        { // 함수 시작
            if (ownsFont && font != null) // 실제 생성 글꼴 확인
            { // 조건 시작
                Destroy(font); // 실제 글꼴 자원 정리
            } // 조건 종료
            if (Instance == this) // 실제 현재 관리자 확인
            { // 조건 시작
                Instance = null; // 실제 전역 참조 정리
            } // 조건 종료
        } // 함수 종료
        public void ShowManualPause() // 실제 수동 일시정지 표시
        { // 함수 시작
            if (GameManager.Instance != null && GameManager.Instance.IsPaused && (Stage == FrontendStage.Playing || Stage == FrontendStage.Weapons)) // 실제 수동 정지 확인
            { // 조건 시작
                Show(FrontendStage.Paused); // 실제 정지 화면 표시
            } // 조건 종료
        } // 함수 종료
        public void HideManualPause() // 실제 수동 일시정지 닫기
        { // 함수 시작
            if (Stage == FrontendStage.Paused) // 실제 정지 화면 확인
            { // 조건 시작
                Show(FrontendStage.Playing); // 실제 전투 복귀
            } // 조건 종료
        } // 함수 종료
        private void Show(FrontendStage next) // 실제 단계 전환
        { // 함수 시작
            Stage = next; // 실제 현재 단계 기록
            bool showPanel = next != FrontendStage.Playing && (next != FrontendStage.Weapons || sceneContext != null && sceneContext.Kind == SceneFrontendKind.Preparation); // 실제 전체 화면 필요 여부
            bool opaque = next == FrontendStage.Main || next == FrontendStage.Characters || next == FrontendStage.Maps || next == FrontendStage.Results || next == FrontendStage.Weapons && sceneContext != null; // 실제 전투와 분리할 전체 화면 확인
            panel.GetComponent<Image>().color = new Color(0.025f, 0.05f, 0.085f, opaque ? 1f : 0.97f); // 실제 선택·결과 화면 불투명 배경
            panel.gameObject.SetActive(showPanel); // 실제 메뉴 배경 표시
            if (!showPanel) // 실제 전투나 포탑 화면 확인
            { // 조건 시작
                return; // 전체 메뉴 생성 생략
            } // 조건 종료
            foreach (Transform child in panel) // 이전 화면 요소 순회
            { // 반복 시작
                child.gameObject.SetActive(false); // 실제 이전 입력 즉시 차단
                Destroy(child.gameObject); // 실제 이전 화면 제거
            } // 반복 종료
            if (next == FrontendStage.Characters || next == FrontendStage.Maps || next == FrontendStage.Weapons) // 실제 출격 전 선택 화면 확인
            { // 조건 시작
                CreateSelectionBackground(); // 승인된 이미지의 불투명 선택 배경
            } // 조건 종료
            if (next == FrontendStage.Paused || next == FrontendStage.Settings || next == FrontendStage.Results || next == FrontendStage.Tutorial) // 실제 공통 정보 화면 확인
            { // 조건 시작
                CreateContentFrame(panel, new Vector2(1600f, 1020f)); // 실제 정보 화면 프레임
            } // 조건 종료
            switch (next) // 실제 화면 종류 확인
            { // 조건 시작
                case FrontendStage.Main: BuildMain(); break; // 실제 주 메뉴 구성
                case FrontendStage.Characters: BuildCharacters(); break; // 실제 캐릭터 구성
                case FrontendStage.Maps: BuildMaps(); break; // 실제 맵 구성
                case FrontendStage.Paused: BuildPause(); break; // 실제 일시정지 구성
                case FrontendStage.Settings: BuildSettings(); break; // 실제 설정 구성
                case FrontendStage.Results: BuildResults(); break; // 실제 결과 구성
                case FrontendStage.Tutorial: BuildTutorial(); break; // 첫 플레이 안내 구성
                case FrontendStage.TurretCatalog: BuildTurretCatalog(); break; // 속성별 포탑 도감 구성
            } // 조건 종료
        } // 함수 종료
        private static void CreateContentFrame(Transform parent, Vector2 size) // 공통 정보 화면 배경
        { // 함수 시작
            GameObject frame = new GameObject("FrontendContentFrame", typeof(RectTransform), typeof(Image)); // 실제 공통 패널
            RectTransform rect = (RectTransform)frame.transform; // 실제 패널 위치
            rect.SetParent(parent, false); // 실제 화면에 연결
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); // 실제 중앙 기준
            rect.anchoredPosition = Vector2.zero; // 실제 중앙 배치
            rect.sizeDelta = size; // 실제 패널 크기
            Image image = frame.GetComponent<Image>(); // 실제 배경 이미지
            image.color = new Color(0.035f, 0.06f, 0.12f, 0.94f); // 이미지 부재 시 기본 배경
            ProjectUiSkin.ApplySidebar(image, true); // 공통 정보 화면 프레임
            image.raycastTarget = false; // 실제 버튼 입력 보존
        } // 함수 종료
        private void CreateSelectionBackground() // 실제 출격 선택 배경 구성
        { // 함수 시작
            Texture2D background = Resources.Load<Texture2D>("MenuBackground_Casual"); // 실제 승인된 메뉴 배경 이미지
            if (background == null) // 실제 이미지 존재 확인
            { // 조건 시작
                return; // 기존 불투명 패널 유지
            } // 조건 종료
            GameObject artwork = new GameObject("FrontendBackground", typeof(RectTransform), typeof(RawImage)); // 실제 선택 배경 객체
            artwork.transform.SetParent(panel, false); // 실제 선택 패널에 배경 연결
            RectTransform rect = artwork.GetComponent<RectTransform>(); // 실제 전체 화면 영역
            rect.anchorMin = Vector2.zero; // 실제 왼쪽 아래 기준
            rect.anchorMax = Vector2.one; // 실제 오른쪽 위 기준
            rect.offsetMin = Vector2.zero; // 실제 왼쪽 아래 여백 제거
            rect.offsetMax = Vector2.zero; // 실제 오른쪽 위 여백 제거
            RawImage image = artwork.GetComponent<RawImage>(); // 실제 배경 이미지 표시기
            image.texture = background; // 실제 승인 배경 적용
            image.color = new Color(0.28f, 0.28f, 0.28f, 1f); // 실제 선택 글자의 대비 확보
            image.raycastTarget = false; // 실제 선택 버튼 입력 보존
        } // 함수 종료
        private void BuildMain() // 실제 주 메뉴 구성
        { // 함수 시작
            Texture2D background = Resources.Load<Texture2D>("MenuBackground_LeftFacing"); // 머리 방향을 수정한 메뉴 이미지
            if (background == null) // 수정 이미지 누락 확인
            { // 조건 시작
                background = Resources.Load<Texture2D>("MenuBackground_Casual"); // 기존 배경 대체 사용
            } // 조건 종료
            if (background != null) // 실제 메뉴 이미지 확인
            { // 조건 시작
                GameObject artwork = new GameObject("FrontendBackground", typeof(RectTransform), typeof(RawImage)); // 실제 메뉴 배경 객체
                artwork.transform.SetParent(panel, false); // 실제 화면 배경 연결
                RectTransform artRect = artwork.GetComponent<RectTransform>(); // 실제 이미지 영역
                artRect.anchorMin = Vector2.zero; // 실제 화면 왼쪽 아래
                artRect.anchorMax = Vector2.one; // 실제 화면 오른쪽 위
                artRect.offsetMin = Vector2.zero; // 실제 화면 여백 제거
                artRect.offsetMax = Vector2.zero; // 실제 화면 여백 제거
                RawImage image = artwork.GetComponent<RawImage>(); // 실제 배경 이미지
                image.texture = background; // 실제 생성 이미지 적용
                image.raycastTarget = false; // 실제 버튼 입력 방해 방지
            } // 조건 종료
            Sprite titleArtwork = Resources.Load<Sprite>("UI/SnakeSurvivalTitle"); // 투명 배경의 게임 제목 스프라이트
            Vector2 titlePosition = new Vector2(568f, 289f); // 스크린샷의 빨간 제목 영역 중앙
            if (titleArtwork != null) // 제목 그림 연결 확인
            { // 조건 시작
                Preview(panel, "FrontendTitle", titleArtwork, titlePosition, new Vector2(680f, 210f)); // 빨간 영역 안에 맞춘 게임 타이틀
            } // 조건 종료
            else // 리소스 누락 시 읽을 수 있는 제목 표시
            { // 조건 시작
                Label(panel, "FrontendTitle", "뱀 서바이벌", titlePosition, new Vector2(680f, 100f), 56); // 이미지 누락 시 제목 보존
            } // 조건 종료
            bool hasCatalog = sceneContext?.TurretCatalog != null; // 포탑 도감을 포함한 버튼 수
            float firstButtonY = hasCatalog ? 56f : 14f; // 초록 영역에 맞춘 첫 번째 버튼 높이
            Vector2 buttonSize = new Vector2(480f, 72f); // 초록 영역 너비와 버튼 간 간격 확보
            Vector2 ButtonPosition(int row) => new Vector2(592f, firstButtonY - row * 84f); // 초록 영역 중앙과 행 간격
            CreateButton(panel, "FrontendStartButton", "시작", ButtonPosition(0), buttonSize, GoToPreparation); // 실제 캐릭터 선택 진입
            Button growth = CreateButton(panel, "FrontendGrowthButton", "영구 성장", ButtonPosition(1), buttonSize, () => MetaProgressionController.Instance?.Menu?.Open()); // 실제 성장 메뉴 진입
            growth.interactable = MetaProgressionController.Instance != null && MetaProgressionController.Instance.Service != null && MetaProgressionController.Instance.Service.FinishedFirstRun && MetaProgressionController.Instance.Service.IsAvailable; // 실제 첫 런 해금 확인
            CreateButton(panel, "FrontendSettingsButton", "설정", ButtonPosition(2), buttonSize, () => OpenSettings(FrontendStage.Main)); // 실제 설정 진입
            if (hasCatalog) // 도감 목록 연결 확인
            { // 조건 시작
                CreateButton(panel, "FrontendTurretCatalogButton", "포탑 도감", ButtonPosition(3), buttonSize, () => Show(FrontendStage.TurretCatalog)); // 메인 메뉴의 도감 진입
            } // 조건 종료
            CreateButton(panel, "FrontendQuitButton", "종료", ButtonPosition(hasCatalog ? 4 : 3), buttonSize, Application.Quit); // 버튼 수에 맞춘 종료 위치
            MetaProgressionController meta = MetaProgressionController.Instance; // 실제 성장 저장 관리자
            if (meta == null || meta.Service == null || !meta.Service.IsAvailable) // 성장 저장 오류 확인
            { // 조건 시작
                Label(panel, "FrontendGrowthError", "성장 저장을 사용할 수 없습니다", new Vector2(592f, -365f), new Vector2(800f, 55f), 26); // 버튼 아래 저장 오류 안내
            } // 조건 종료
        } // 함수 종료
        private void BuildTurretCatalog() // 속성별 포탑 목록과 등급 상세 구성
        { // 함수 시작
            Title("포탑 도감", string.Empty); // 도감 제목
            var pool = sceneContext.TurretCatalog; // 기존 레벨업 보상 데이터
            catalogWeapon ??= FindCatalogWeapon(pool, catalogAttribute); // 처음 열 때 첫 포탑 선택
            for (int index = 0; index < 8; index++) // 전체 속성 탭 순회
            { // 반복 시작
                WeaponAttribute selected = (WeaponAttribute)index; // 탭이 선택할 속성
                string label = WeaponDisplayNames.Attribute(selected); // 해당 속성의 한국어 이름
                Button tab = CreateButton(panel, "FrontendCatalogAttribute" + index, label, new Vector2(-700f + index * 200f, 320f), new Vector2(174f, 60f), () => SelectCatalogAttribute(pool, selected)); // 속성 필터 버튼
                tab.interactable = selected != catalogAttribute; // 현재 선택된 속성 표시
            } // 반복 종료
            int row = 0; // 속성 안의 포탑 위치
            foreach (WeaponRewardEntry entry in pool.Entries) // 실제 보상 포탑 순회
            { // 반복 시작
                WeaponData weapon = entry?.Weapon; // 해당 보상 포탑
                if (weapon == null || weapon.Attribute != catalogAttribute) // 현재 선택 속성 확인
                { // 조건 시작
                    continue; // 다른 속성 제외
                } // 조건 종료
                Button item = CreateButton(panel, "FrontendCatalogTurret" + row, weapon.DisplayName, new Vector2(-505f, 215f - row * 91f), new Vector2(520f, 72f), () => SelectCatalogWeapon(weapon)); // 실제 포탑 선택 버튼
                item.interactable = weapon != catalogWeapon; // 선택한 포탑 표시
                row++; // 다음 목록 위치
            } // 반복 종료
            if (catalogWeapon != null) // 선택 포탑 확인
            { // 조건 시작
                Preview(panel, "FrontendCatalogIcon", catalogWeapon.Artwork, new Vector2(275f, 175f), new Vector2(150f, 150f)); // 도감 포탑의 장착 그림
                string stats = $"{catalogWeapon.DisplayName}\n{WeaponDisplayNames.AttackType(catalogWeapon.AttackType)} · 피해 {catalogWeapon.BaseDamage:0.##} · 주기 {catalogWeapon.AttackInterval:0.##}초"; // 선택한 포탑의 기본 정보
                Label(panel, "FrontendCatalogStats", stats, new Vector2(275f, 30f), new Vector2(900f, 105f), 28); // 공격 방식과 기본 수치
                string effects = $"★3  {TurretCatalogText.Describe(catalogWeapon, 3)}\n\n★5  {TurretCatalogText.Describe(catalogWeapon, 5)}"; // 실제 등급 효과 수치
                Text description = Label(panel, "FrontendCatalogEffects", effects, new Vector2(275f, -195f), new Vector2(900f, 280f), 26); // 선택한 포탑의 효과
                description.resizeTextForBestFit = true; // 긴 효과 문구의 자동 맞춤
                description.resizeTextMinSize = 18; // 효과의 최소 글자 크기
            } // 조건 종료
            CreateButton(panel, "FrontendCatalogBack", "뒤로", new Vector2(-660f, -415f), new Vector2(265f, 70f), () => Show(FrontendStage.Main)); // 메인 메뉴 복귀
        } // 함수 종료

        private void SelectCatalogAttribute(WeaponRewardPool pool, WeaponAttribute attribute) // 속성 필터 변경
        { // 함수 시작
            catalogAttribute = attribute; // 선택한 속성 적용
            SelectCatalogWeapon(FindCatalogWeapon(pool, attribute)); // 새 목록의 첫 포탑 표시
        } // 함수 종료

        private void SelectCatalogWeapon(WeaponData weapon) // 선택 포탑 상세 표시
        { // 함수 시작
            catalogWeapon = weapon; // 도감 선택 포탑 저장
            Show(FrontendStage.TurretCatalog); // 선택 상태와 상세 갱신
        } // 함수 종료

        private static WeaponData FindCatalogWeapon(WeaponRewardPool pool, WeaponAttribute attribute) // 속성의 첫 포탑 조회
        { // 함수 시작
            foreach (WeaponRewardEntry entry in pool.Entries) // 실제 보상 포탑 순회
            { // 반복 시작
                if (entry?.Weapon != null && entry.Weapon.Attribute == attribute) // 속성이 일치하는 포탑 확인
                { // 조건 시작
                    return entry.Weapon; // 해당 속성의 첫 포탑 반환
                } // 조건 종료
            } // 반복 종료
            return null; // 해당 속성 목록이 비어 있음
        } // 함수 종료

        private void GoToPreparation() // 실제 출격 준비 화면 이동
        { // 함수 시작
            if (sceneContext != null && sceneContext.Kind == SceneFrontendKind.MainMenu) // 실제 독립 메인 메뉴 확인
            { // 조건 시작
                SceneManager.LoadScene(SceneFrontendContext.PreparationPath); // 실제 출격 준비 씬 이동
                return; // 기존 단일 씬 전환 생략
            } // 조건 종료
            Show(FrontendStage.Characters); // 기존 단일 씬의 캐릭터 화면
        } // 함수 종료
        private void BuildCharacters() // 실제 캐릭터 선택 구성
        { // 함수 시작
            Title("캐릭터 선택", "캐릭터를 선택하세요"); // 실제 캐릭터 제목
            if (characters == null && sceneContext == null) // 실제 선택 데이터 확인
            { // 조건 시작
                Label(panel, "FrontendCharacterError", "캐릭터 데이터를 찾을 수 없습니다", Vector2.zero, new Vector2(900f, 70f), 28); // 실제 구성 오류 표시
                return; // 잘못된 선택 차단
            } // 조건 종료
            int characterCount = sceneContext == null ? characters.CharacterCount : sceneContext.CharacterCount; // 실제 캐릭터 후보 수
            for (int index = 0; index < characterCount; index++) // 실제 여섯 캐릭터 순회
            { // 반복 시작
                int selected = index; // 실제 버튼별 캐릭터 번호
                CharacterData character = sceneContext == null ? characters.GetCharacter(index) : sceneContext.GetCharacter(index); // 실제 캐릭터 후보
                if (character == null) // 실제 누락 후보 확인
                { // 조건 시작
                    continue; // 잘못된 후보 생략
                } // 조건 종료
                string label = character.DisplayName; // 실제 캐릭터 이름
                Button button = CreateButton(panel, "FrontendCharacterButton" + index, label, new Vector2(-520f + index % 2 * 450f, 225f - index / 2 * 185f), new Vector2(420f, 160f), () => SelectCharacter(selected)); // 넓어진 캐릭터 선택 버튼
                Text buttonLabel = button.GetComponentInChildren<Text>(); // 실제 캐릭터 이름
                RectTransform buttonLabelRect = (RectTransform)buttonLabel.transform; // 실제 이름 영역
                buttonLabelRect.anchoredPosition = new Vector2(-55f, 0f); // 이름을 이미지 왼쪽에 배치
                buttonLabelRect.sizeDelta = new Vector2(275f, 135f); // 실제 캐릭터 이름 영역
                buttonLabel.resizeTextForBestFit = true; // 긴 캐릭터 이름 크기 조절
                buttonLabel.resizeTextMinSize = 18; // 캐릭터 이름 최소 글자 크기
                buttonLabel.resizeTextMaxSize = 27; // 캐릭터 이름 최대 글자 크기
                Preview(button.transform, "FrontendCharacterButtonPortrait" + index, character.Portrait, new Vector2(145f, 0f), new Vector2(125f, 125f)); // 버튼 오른쪽의 캐릭터 머리
            } // 반복 종료
            CharacterData active = sceneContext == null ? CharacterRunInitializer.ActiveCharacter : sceneContext.SelectedCharacter; // 실제 선택 캐릭터
            if (active != null) // 실제 캐릭터 확인
            { // 조건 시작
                string weapons = active.StartingWeapons == null || active.StartingWeapons.Weapons == null ? "-" : string.Join("  /  ", Array.ConvertAll(active.StartingWeapons.Weapons, item => item == null ? "-" : item.DisplayName)); // 실제 세 포탑 후보
                string info = $"{active.DisplayName}\n몸통 {active.StartingBodyCount}   체력 {active.BodyMaxHealth:0}\n이동 ×{active.EffectiveMoveSpeedMultiplier:0.00}   회전 ×{active.EffectiveTurnPowerMultiplier:0.00}\n특성: {DescribePassive(active)}\n시작 포탑: {weapons}"; // 실제 캐릭터 능력과 후보
                GameObject detailsFrame = new GameObject("FrontendCharacterDetailsFrame", typeof(RectTransform), typeof(Image)); // 캐릭터 정보 배경
                RectTransform detailsRect = (RectTransform)detailsFrame.transform; // 캐릭터 정보 배경 위치
                detailsRect.SetParent(panel, false); // 선택 화면에 정보 배경 연결
                detailsRect.anchorMin = detailsRect.anchorMax = new Vector2(0.5f, 0.5f); // 화면 중앙 기준
                detailsRect.anchoredPosition = new Vector2(535f, 115f); // 화면 오른쪽 정보 위치
                detailsRect.sizeDelta = new Vector2(700f, 350f); // 실제 정보 배경 크기
                Image detailsImage = detailsFrame.GetComponent<Image>(); // 실제 정보 배경 이미지
                ProjectUiSkin.ApplySidebar(detailsImage, true); // 기존 공통 카드 스킨
                detailsImage.raycastTarget = false; // 선택 버튼 입력 방해 방지
                Text details = Label(detailsRect, "FrontendCharacterDetails", info, Vector2.zero, new Vector2(630f, 300f), 28); // 카드 안의 캐릭터 정보
                details.resizeTextForBestFit = true; // 긴 포탑 이름 크기 조절
                details.resizeTextMinSize = 20; // 정보의 최소 글자 크기
                details.resizeTextMaxSize = 28; // 정보의 최대 글자 크기
            } // 조건 종료
            if (active != null && active.Portrait != null) // 실제 선택 캐릭터 초상화 확인
            { // 조건 시작
                Preview(panel, "FrontendCharacterPortrait", active.Portrait, new Vector2(535f, -165f), new Vector2(220f, 220f)); // 선택 캐릭터 초상화 위치 상향
            } // 조건 종료
            else // 초상화가 없는 기존 데이터 확인
            { // 대체 시작
                SnakeMovement movement = FindFirstObjectByType<SnakeMovement>(); // 실제 뱀 머리 조회
                SpriteRenderer head = movement == null ? null : movement.GetComponentInChildren<SpriteRenderer>(); // 실제 머리 스프라이트
                SnakeBodyManager body = FindFirstObjectByType<SnakeBodyManager>(); // 실제 몸통 관리자
                SpriteRenderer segment = body == null || body.BodySegments.Count == 0 ? null : body.BodySegments[0].GetComponent<SpriteRenderer>(); // 실제 몸통 스프라이트
                Sprite headImage = sceneContext == null ? head == null ? null : head.sprite : sceneContext.HeadSprite; // 실제 머리 미리보기
                Sprite bodyImage = sceneContext == null ? segment == null ? null : segment.sprite : sceneContext.BodySprite; // 실제 몸통 미리보기
                Preview(panel, "FrontendCharacterHead", headImage, new Vector2(365f, -210f), new Vector2(150f, 150f)); // 실제 머리 미리보기
                Preview(panel, "FrontendCharacterBody1", bodyImage, new Vector2(515f, -210f), new Vector2(150f, 150f)); // 실제 첫 몸통 미리보기
                Preview(panel, "FrontendCharacterBody2", bodyImage, new Vector2(665f, -210f), new Vector2(150f, 150f)); // 실제 둘째 몸통 미리보기
            } // 대체 종료
            CreateButton(panel, "FrontendCharactersBackButton", "뒤로", new Vector2(-815f, 435f), new Vector2(210f, 75f), BackFromCharacters); // 왼쪽 상단의 주 메뉴 복귀
            Button mapButton = CreateButton(panel, "FrontendCharactersNextButton", "맵 선택", new Vector2(520f, -400f), new Vector2(460f, 100f), () => Show(FrontendStage.Maps)); // 커진 맵 선택 버튼
            Text mapLabel = mapButton.GetComponentInChildren<Text>(); // 실제 맵 선택 글자
            ((RectTransform)mapLabel.transform).anchoredPosition = new Vector2(40f, 0f); // 아이콘 오른쪽의 글자 배치
            ((RectTransform)mapLabel.transform).sizeDelta = new Vector2(135f, 90f); // 중앙에 모은 글자 영역
            Texture2D mapIconTexture = Resources.Load<Texture2D>("UI/MapSelectIcon"); // 실제 맵 선택 아이콘
            if (mapIconTexture != null) // 아이콘 자원 확인
            { // 조건 시작
                Sprite mapIcon = Sprite.Create(mapIconTexture, new Rect(0f, 0f, mapIconTexture.width, mapIconTexture.height), new Vector2(0.5f, 0.5f)); // 정사각형 맵 아이콘
                Preview(mapButton.transform, "FrontendMapSelectIcon", mapIcon, new Vector2(-70f, 0f), new Vector2(80f, 80f)); // 글자 왼쪽의 맵 아이콘
            } // 조건 종료
        } // 함수 종료
        private void BackFromCharacters() // 실제 캐릭터 선택 이전 화면
        { // 함수 시작
            if (sceneContext != null && sceneContext.Kind == SceneFrontendKind.Preparation) // 실제 독립 준비 씬 확인
            { // 조건 시작
                SceneManager.LoadScene(SceneFrontendContext.MainMenuPath); // 실제 메인 메뉴 씬 복귀
                return; // 기존 화면 전환 생략
            } // 조건 종료
            Show(FrontendStage.Main); // 기존 단일 씬의 주 메뉴
        } // 함수 종료
        private static string DescribePassive(CharacterData character) // 실제 캐릭터 패시브 설명
        { // 함수 시작
            switch (character.Passive) // 실제 패시브 종류 확인
            { // 조건 시작
                case CharacterPassive.BalancedRecovery: // 균형형 회복
                case CharacterPassive.MobileRecovery: return $"스태미나 회복 ×{character.PassiveMultiplier:0.00}"; // 실제 스태미나 회복
                case CharacterPassive.HeavyDefense: return $"받는 피해 ×{character.PassiveMultiplier:0.00}"; // 실제 받는 피해
                case CharacterPassive.FusionCandidates: return $"보유 포탑 후보 확률 ×{character.PreferredCandidateWeight:0.00}"; // 실제 합성 후보 가중치
                case CharacterPassive.HolySpecialization: return $"회복 ×{character.PassiveMultiplier:0.00} / 신성 피해 ×{character.SecondaryMultiplier:0.00} / 신성 후보 ×{character.PreferredCandidateWeight:0.00}"; // 실제 신성 특화
                case CharacterPassive.DarkSpecialization: return $"저주 처치 회복 ×{character.PassiveMultiplier:0.00} / 암흑 후보 ×{character.PreferredCandidateWeight:0.00}"; // 실제 암흑 특화
                default: return "-"; // 알 수 없는 패시브
            } // 조건 종료
        } // 함수 종료
        private void SelectCharacter(int index) // 실제 캐릭터 확정
        { // 함수 시작
            if (sceneContext != null) // 실제 독립 준비 씬 확인
            { // 조건 시작
                if (sceneContext.SelectCharacter(index)) // 실제 캐릭터 해금과 선택 확인
                { // 조건 시작
                    Show(FrontendStage.Characters); // 실제 선택 정보 갱신
                } // 조건 종료
                return; // 기존 게임 씬 적용 생략
            } // 조건 종료
            CharacterData selected = characters == null ? null : characters.GetCharacter(index); // 실제 캐릭터 후보
            if (selected != null && characters.TryApply(selected)) // 실제 해금과 선택 확인
            { // 조건 시작
                CharacterRunInitializer.SelectForNextRun(selected); // 실제 다음 런 캐릭터 기록
                Show(FrontendStage.Characters); // 실제 정보와 후보 갱신
            } // 조건 종료
        } // 함수 종료
        private void BuildMaps() // 실제 맵 선택 구성
        { // 함수 시작
            Title("맵 선택", "플레이할 맵을 선택하세요"); // 실제 맵 제목
            if (maps == null && sceneContext == null) // 실제 맵 선택 데이터 확인
            { // 조건 시작
                Label(panel, "FrontendMapError", "맵 데이터를 찾을 수 없습니다", Vector2.zero, new Vector2(900f, 70f), 28); // 실제 구성 오류 표시
                return; // 잘못된 선택 차단
            } // 조건 종료
            int mapCount = sceneContext == null ? maps.ProfileCount : sceneContext.MapCount; // 실제 맵 후보 수
            int selectedMap = sceneContext == null ? maps.SelectedIndex : sceneContext.SelectedMap; // 실제 선택 맵 번호
            for (int index = 0; index < mapCount; index++) // 실제 세 맵 순회
            { // 반복 시작
                int selected = index; // 실제 버튼별 맵 번호
                PrototypeMapProfile profile = sceneContext == null ? maps.GetProfile(index) : sceneContext.GetMap(index); // 실제 맵 데이터
                if (profile == null) // 실제 맵 누락 확인
                { // 조건 시작
                    continue; // 잘못된 맵 생략
                } // 조건 종료
                string label = profile.DisplayName + (index == selectedMap ? "  [선택됨]" : ""); // 실제 맵과 선택 상태
                GameObject card = new GameObject("FrontendMapCard" + index, typeof(RectTransform), typeof(Image), typeof(Outline)); // 맵 카드 배경 생성
                card.transform.SetParent(panel, false); // 선택 화면에 카드 연결
                RectTransform cardRect = card.GetComponent<RectTransform>(); // 카드 위치 영역
                cardRect.anchoredPosition = new Vector2(-500f + index * 500f, 0f); // 맵별 카드 배치
                cardRect.sizeDelta = new Vector2(460f, 550f); // 카드 크기 설정
                Image cardImage = card.GetComponent<Image>(); // 카드 배경 표시기
                cardImage.color = new Color(0.025f, 0.09f, 0.14f, 0.92f); // 어두운 카드 배경
                ProjectUiSkin.ApplySidebar(cardImage, true); // 공통 맵 카드 프레임
                cardImage.raycastTarget = false; // 버튼 입력 보존
                Outline outline = card.GetComponent<Outline>(); // 카드 테두리
                outline.effectColor = index == selectedMap ? new Color(0.2f, 0.8f, 0.9f, 1f) : new Color(0.25f, 0.4f, 0.48f, 0.8f); // 선택 상태 구분
                outline.effectDistance = new Vector2(2f, -2f); // 테두리 두께
                Preview(card.transform, "FrontendMapPreview" + index, profile.SelectionPreview, new Vector2(0f, 90f), new Vector2(420f, 320f)); // 카드 위쪽 넓은 맵 이미지
                CreateButton(card.transform, "FrontendMapButton" + index, label, new Vector2(0f, -150f), new Vector2(400f, 90f), () => SelectMap(selected)); // 카드 아래쪽 맵 선택 버튼
            } // 반복 종료
            PrototypeMapProfile current = sceneContext == null ? maps.SelectedProfile : sceneContext.GetMap(selectedMap); // 실제 선택된 맵
            CharacterData recordCharacter = sceneContext == null ? CharacterRunInitializer.ActiveCharacter : sceneContext.SelectedCharacter; // 맵을 선택 중인 캐릭터
            int best = MetaProgressionController.Instance?.Service?.GetPersonalBest(selectedMap, recordCharacter?.Id) ?? 0; // 선택 조합의 저장 최고점
            if (current != null) // 실제 맵 정보 확인
            { // 조건 시작
                string record = best > 0 ? $"   {recordCharacter.DisplayName} 최고점 {best:N0}" : string.Empty; // 기록이 있는 조합만 표시
                Label(panel, "FrontendMapDetails", $"{current.DisplayName}{record}\n보스 체력 {current.BossHealth:0}   장애물 {current.ObstacleChance:P0}\n특수 지역 {current.SpecialZoneChance:P0}", new Vector2(0f, -330f), new Vector2(1100f, 75f), 22); // 카드 아래 맵과 최고점 정보
            } // 조건 종료
            CreateButton(panel, "FrontendMapsBackButton", "뒤로", new Vector2(-520f, -445f), new Vector2(260f, 75f), () => Show(FrontendStage.Characters)); // 실제 캐릭터 선택 복귀
            CreateButton(panel, "FrontendMapsNextButton", "출격", new Vector2(520f, -445f), new Vector2(360f, 75f), BeginSelectedMap); // 선택 맵에 출격
        } // 함수 종료
        private void BeginSelectedMap() // 실제 선택 맵에 출격
        { // 함수 시작
            if (sceneContext != null) // 실제 분리 준비 씬 확인
            { // 조건 시작
                if (!sceneContext.BeginRun()) // 실제 선택 맵 게임 씬 이동 확인
                { // 조건 시작
                    Text error = GameObject.Find("FrontendMapStartError")?.GetComponent<Text>(); // 기존 출격 오류 안내
                    if (error == null) // 실제 안내 부재 확인
                    { // 조건 시작
                        Label(panel, "FrontendMapStartError", "캐릭터와 시작 포탑 설정을 확인하세요", new Vector2(0f, -390f), new Vector2(1000f, 45f), 22); // 실제 출격 오류 안내
                    } // 조건 종료
                } // 조건 종료
                return; // 기존 단일 씬 처리 생략
            } // 조건 종료
            Show(FrontendStage.Weapons); // 기존 단일 씬 시작 카드 표시
        } // 함수 종료
        public void ShowSceneLoadError() // 실제 출격 로딩 실패 안내
        { // 함수 시작
            Text error = GameObject.Find("FrontendMapStartError")?.GetComponent<Text>(); // 기존 출격 오류 문구
            if (error == null && panel != null) // 실제 안내와 화면 확인
            { // 조건 시작
                error = Label(panel, "FrontendMapStartError", "맵을 불러오지 못했습니다", new Vector2(0f, -390f), new Vector2(1000f, 45f), 22); // 실제 로딩 실패 안내
            } // 조건 종료
            if (error != null) // 실제 오류 문구 확인
            { // 조건 시작
                error.text = "맵을 불러오지 못했습니다"; // 실제 로딩 실패 안내 갱신
            } // 조건 종료
        } // 함수 종료
        private void SelectMap(int index) // 실제 맵 선택
        { // 함수 시작
            if (sceneContext != null) // 실제 독립 준비 씬 확인
            { // 조건 시작
                if (sceneContext.SelectMap(index)) // 실제 맵 해금과 선택 확인
                { // 조건 시작
                    Show(FrontendStage.Maps); // 실제 선택 맵 표시 갱신
                } // 조건 종료
                return; // 기존 게임 씬 적용 생략
            } // 조건 종료
            if (maps != null && maps.SelectMap(index)) // 실제 해금과 선택 확인
            { // 조건 시작
                startingWeapons?.RefreshStartingDisplay(); // 실제 기존 포탑 화면 갱신
                Show(FrontendStage.Maps); // 실제 맵 표시 갱신
            } // 조건 종료
        } // 함수 종료
        private void CreateStandaloneInputSettings() // 독립 메뉴의 기존 키 설정 화면
        { // 함수 시작
            if (inputSettings != null) // 실제 기존 설정 화면 확인
            { // 조건 시작
                return; // 중복 키 설정 방지
            } // 조건 종료
            GameObject settingsRoot = new GameObject("StandaloneInputCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); // 실제 별도 키 설정 캔버스
            settingsRoot.transform.SetParent(transform, false); // 실제 씬 화면에 연결
            Canvas settingsCanvas = settingsRoot.GetComponent<Canvas>(); // 실제 키 설정 캔버스
            settingsCanvas.renderMode = RenderMode.ScreenSpaceOverlay; // 실제 화면 위 표시
            settingsCanvas.sortingOrder = 40; // 실제 메뉴 위 표시
            CanvasScaler settingsScaler = settingsRoot.GetComponent<CanvasScaler>(); // 실제 해상도 조정기
            settingsScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // 실제 화면 크기 대응
            settingsScaler.referenceResolution = new Vector2(1920f, 1080f); // 실제 기준 해상도
            settingsScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // 넓거나 좁은 화면의 하단 버튼 보호
            GameObject background = new GameObject("StandaloneInputPanel", typeof(RectTransform), typeof(Image)); // 실제 키 설정 배경
            background.transform.SetParent(settingsRoot.transform, false); // 실제 캔버스 연결
            RectTransform rect = background.GetComponent<RectTransform>(); // 실제 키 설정 영역
            rect.anchorMin = Vector2.zero; // 실제 화면 왼쪽 아래
            rect.anchorMax = Vector2.one; // 실제 화면 오른쪽 위
            rect.offsetMin = Vector2.zero; // 실제 화면 여백 제거
            rect.offsetMax = Vector2.zero; // 실제 화면 여백 제거
            background.GetComponent<Image>().color = new Color(0.025f, 0.05f, 0.085f, 0.98f); // 실제 설정 배경색
            CreateContentFrame(background.transform, new Vector2(1500f, 940f)); // 실제 키 설정 공통 프레임
            Label(background.transform, "InputTitle", "키 설정", new Vector2(0f, 350f), new Vector2(900f, 90f), 48); // 실제 키 설정 제목
            Button left = CreateButton(background.transform, "InputTurnLeft", "왼쪽 회전", new Vector2(-300f, 170f), new Vector2(380f, 75f), null); // 실제 왼쪽 키 변경
            Button right = CreateButton(background.transform, "InputTurnRight", "오른쪽 회전", new Vector2(-300f, 70f), new Vector2(380f, 75f), null); // 실제 오른쪽 키 변경
            Button boost = CreateButton(background.transform, "InputBoost", "가속", new Vector2(-300f, -30f), new Vector2(380f, 75f), null); // 실제 가속 키 변경
            Text leftText = Label(background.transform, "InputTurnLeftValue", "-", new Vector2(240f, 170f), new Vector2(500f, 70f), 28); // 실제 왼쪽 키 표시
            Text rightText = Label(background.transform, "InputTurnRightValue", "-", new Vector2(240f, 70f), new Vector2(500f, 70f), 28); // 실제 오른쪽 키 표시
            Text boostText = Label(background.transform, "InputBoostValue", "-", new Vector2(240f, -30f), new Vector2(500f, 70f), 28); // 실제 가속 키 표시
            Text status = Label(background.transform, "InputStatus", "", new Vector2(0f, -135f), new Vector2(1000f, 60f), 26); // 실제 설정 결과 안내
            Button reset = CreateButton(background.transform, "InputReset", "기본값 복원", new Vector2(-220f, -245f), new Vector2(380f, 75f), null); // 실제 기본 키 복원
            Button close = CreateButton(background.transform, "InputClose", "닫기", new Vector2(220f, -245f), new Vector2(380f, 75f), null); // 실제 키 설정 닫기
            inputSettings = gameObject.AddComponent<SettingsMenuController>(); // 실제 기존 키 설정 제어기
            inputSettings.Bind(background, null, close, reset, left, right, boost, leftText, rightText, boostText, status); // 실제 기존 키 설정 연결
            background.SetActive(false); // 실제 키 설정 초기 숨김
        } // 함수 종료
        private void BuildPause() // 실제 일시정지 화면 구성
        { // 함수 시작
            Title("일시정지", "게임 시간이 멈췄습니다"); // 실제 일시정지 안내
            CreateButton(panel, "FrontendResumeButton", "계속하기", new Vector2(0f, 140f), new Vector2(460f, 86f), Resume); // 실제 게임 재개
            CreateButton(panel, "FrontendPauseSettingsButton", "설정", new Vector2(0f, 35f), new Vector2(460f, 86f), () => OpenSettings(FrontendStage.Paused)); // 실제 정지 중 설정
            CreateButton(panel, "FrontendAbandonButton", "전투 포기", new Vector2(0f, -70f), new Vector2(460f, 86f), () => GameManager.Instance?.AbandonRun()); // 실제 런 종료와 보상
            CreateButton(panel, "FrontendPauseMainButton", "메인 메뉴", new Vector2(0f, -175f), new Vector2(460f, 86f), ReturnToMain); // 실제 성과 저장과 주 메뉴
        } // 함수 종료
        private void Resume() // 실제 수동 정지 해제
        { // 함수 시작
            GameManager.Instance?.ResumeGame(); // 실제 게임 시간 재개
            FindFirstObjectByType<SnakeWeaponMergeController>()?.ClearManualPause(); // 실제 ESC 정지 상태 정리
            Show(FrontendStage.Playing); // 실제 전투 화면 복귀
        } // 함수 종료
        private void OpenSettings(FrontendStage from) // 실제 설정 화면 진입
        { // 함수 시작
            settingsReturn = from; // 실제 복귀 화면 저장
            Show(FrontendStage.Settings); // 실제 설정 화면 표시
        } // 함수 종료
        private void BeginTutorial() // 첫 전투 안내 시작
        { // 함수 시작
            tutorialPage = 0; // 첫 안내 단계 설정
            tutorialOwnsPause = false; // 기존 정지 소유 초기화
            GameManager game = GameManager.Instance; // 현재 게임 관리자
            if (game != null && game.IsPlaying) // 자동 안내의 진행 상태 확인
            { // 조건 시작
                game.PauseGame(); // 안내 중 전투 일시정지
                tutorialOwnsPause = game.IsPaused; // 안내가 시작한 정지 기록
            } // 조건 종료
            Show(FrontendStage.Tutorial); // 실제 안내 화면 표시
        } // 함수 종료
        private static bool NeedsFirstTutorial() // 첫 안내 저장 상태 조회
        { // 함수 시작
            try // 저장 상태 읽기
            { // 조회 시작
                return PlayerPrefs.GetInt(TutorialCompletedKey, 0) == 0; // 미완료 여부 반환
            } // 조회 종료
            catch (Exception error) // 저장 상태 오류 확인
            { // 실패 시작
                Debug.LogWarning("[뱀 서바이벌] 안내 상태를 읽지 못했습니다: " + error.Message); // 저장 오류 기록
                return false; // 저장 오류 시 전투 차단 방지
            } // 실패 종료
        } // 함수 종료
        private void BuildTutorial() // 현재 안내 단계 구성
        { // 함수 시작
            string left = InputBindingManager.Instance == null ? "A" : InputBindingManager.Instance.GetBindingDisplayName(RebindableInput.TurnLeft); // 현재 왼쪽 회전 키
            string right = InputBindingManager.Instance == null ? "D" : InputBindingManager.Instance.GetBindingDisplayName(RebindableInput.TurnRight); // 현재 오른쪽 회전 키
            string boost = InputBindingManager.Instance == null ? "스페이스" : InputBindingManager.Instance.GetBindingDisplayName(RebindableInput.Boost); // 현재 가속 키
            string[] titles = { "자동 전진과 회전", "자기 몸 피하기", "몸통과 공용 체력", "자동 공격", "몸통의 포탑", "포탑 합성", "속성 시너지", "가속" }; // 기획서 안내 단계
            string[] pages = // 실제 조작과 성장 안내
            { // 목록 시작
                $"뱀은 자동으로 앞으로 이동합니다.\n{left} 또는 왼쪽 방향키와 {right} 또는 오른쪽 방향키로 회전하세요.", // 이동과 회전 안내
                "머리가 자기 몸에 부딪히지 않도록 넓게 회전하세요.\n자기 충돌 시 체력이 감소하고 잠시 무적이 됩니다.", // 자기 충돌 안내
                "몸통은 생명과 포탑 슬롯을 함께 담당합니다.\n공용 체력이 소진되면 몸통을 잃고, 몸통이 모두 사라지면 패배합니다.", // 공용 체력 안내
                "포탑은 자동으로 공격합니다.\n각 포탑은 장착된 몸통 위치에서 가장 가까운 적을 조준합니다.", // 자동 공격 안내
                "오른쪽 패널에서 머리 뒤 몸통 순서와 장착 포탑을 확인하세요.\n적을 처치해 경험치를 얻으면 몸통과 포탑을 성장시킬 수 있습니다.", // 몸통과 성장 안내
                "같은 포탑과 같은 등급이 두 개 있으면 E 키로 즉시 합성합니다.\n앞쪽 몸통부터 한 쌍이 합쳐지고 등급이 올라갑니다.", // 즉시 합성 안내
                "같은 속성의 포탑 수에 따라 시너지가 활성화됩니다.\n합성으로 포탑 수가 줄면 시너지 단계도 바로 바뀝니다.", // 속성 안내
                $"{boost} 키를 누르면 가속하며 스태미나가 줄어듭니다.\n20분을 생존한 뒤 최종 보스를 처치하면 승리합니다." // 가속과 승리 안내
            }; // 목록 종료
            int page = Mathf.Clamp(tutorialPage, 0, TutorialPageCount - 1); // 유효한 안내 단계
            Title(titles[page], $"첫 플레이 안내  {page + 1} / {TutorialPageCount}"); // 실제 안내 제목
            Sprite tutorialArt = ProjectUiSkin.TutorialIcon(page); // 실제 안내 단계의 그림
            if (tutorialArt != null) // 실제 안내 그림 확인
            { // 조건 시작
                Preview(panel, "FrontendTutorialArtwork", tutorialArt, new Vector2(0f, -75f), new Vector2(340f, 200f)); // 실제 안내 단계 이미지
            } // 조건 종료
            Label(panel, "FrontendTutorialBody", pages[page], tutorialArt != null ? new Vector2(0f, 165f) : new Vector2(0f, 70f), tutorialArt != null ? new Vector2(1450f, 180f) : new Vector2(1450f, 330f), 38); // 실제 그림 위 또는 기존 안내 내용
            Button previous = CreateButton(panel, "FrontendTutorialPreviousButton", "이전", new Vector2(-350f, -280f), new Vector2(300f, 80f), PreviousTutorialPage); // 이전 단계 버튼
            previous.interactable = page > 0; // 첫 단계 이전 이동 차단
            CreateButton(panel, "FrontendTutorialNextButton", page == TutorialPageCount - 1 ? "완료" : "다음", new Vector2(0f, -280f), new Vector2(300f, 80f), NextTutorialPage); // 다음 단계 또는 완료 버튼
            CreateButton(panel, "FrontendTutorialSkipButton", "건너뛰기", new Vector2(350f, -280f), new Vector2(300f, 80f), FinishTutorial); // 안내 건너뛰기 버튼
            Label(panel, "FrontendTutorialEscapeHelp", "ESC: 안내 닫기", new Vector2(0f, -390f), new Vector2(900f, 55f), 23); // 안내 취소 입력
        } // 함수 종료
        private void PreviousTutorialPage() // 이전 안내 단계
        { // 함수 시작
            tutorialPage = Mathf.Max(0, tutorialPage - 1); // 첫 단계 아래 이동 방지
            Show(FrontendStage.Tutorial); // 이전 안내 표시
        } // 함수 종료
        private void NextTutorialPage() // 다음 안내 단계
        { // 함수 시작
            if (tutorialPage >= TutorialPageCount - 1) // 마지막 단계 확인
            { // 조건 시작
                FinishTutorial(); // 안내 완료와 복귀
                return; // 추가 단계 이동 방지
            } // 조건 종료
            tutorialPage++; // 다음 안내 단계
            Show(FrontendStage.Tutorial); // 다음 안내 표시
        } // 함수 종료
        private void FinishTutorial() // 안내 완료와 이전 화면 복귀
        { // 함수 시작
            try // 안내 완료 저장
            { // 저장 시작
                PlayerPrefs.SetInt(TutorialCompletedKey, 1); // 완료 표식 저장
                PlayerPrefs.Save(); // 완료 표식 반영
            } // 저장 종료
            catch (Exception error) // 저장 실패 확인
            { // 실패 시작
                Debug.LogWarning("[뱀 서바이벌] 안내 완료를 저장하지 못했습니다: " + error.Message); // 저장 오류 기록
            } // 실패 종료
            GameManager game = GameManager.Instance; // 현재 게임 관리자
            if (tutorialOwnsPause && game != null && game.IsPaused) // 안내가 시작한 정지 확인
            { // 조건 시작
                game.ResumeGame(); // 안내가 정지한 전투만 재개
            } // 조건 종료
            tutorialOwnsPause = false; // 정지 소유 해제
            Show(FrontendStage.Playing); // 기존 전투 화면 복귀
        } // 함수 종료
        private void BuildSettings() // 실제 음량과 화면 설정 구성
        { // 함수 시작
            Title("설정", "화면, 소리와 조작"); // 실제 설정 제목
            Label(panel, "FrontendOptionsStatus", options.IsAvailable ? $"음량 {options.Volume}%   /   화면 흔들림 {options.Shake}%\n{options.ResolutionLabel}   /   {(options.Fullscreen ? "전체 화면" : "창 모드")}" : "설정을 불러오지 못해 원본을 보존했습니다", new Vector2(0f, 210f), new Vector2(1200f, 120f), 30); // 실제 저장 설정 표시
            Button volume = CreateButton(panel, "FrontendVolumeButton", "음량 +10%", new Vector2(-300f, 75f), new Vector2(480f, 80f), () => ChangeOptions(options.Volume >= 100 ? -100 : 10, 0, 0, false)); // 실제 음량 순환
            Button shake = CreateButton(panel, "FrontendShakeButton", "화면 흔들림 +10%", new Vector2(300f, 75f), new Vector2(480f, 80f), () => ChangeOptions(0, options.Shake >= 100 ? -100 : 10, 0, false)); // 실제 흔들림 설정 순환
            Button resolution = CreateButton(panel, "FrontendResolutionButton", "해상도 변경", new Vector2(-300f, -35f), new Vector2(480f, 80f), () => ChangeOptions(0, 0, 1, false)); // 실제 해상도 순환
            Button mode = CreateButton(panel, "FrontendScreenModeButton", "화면 모드 변경", new Vector2(300f, -35f), new Vector2(480f, 80f), () => ChangeOptions(0, 0, 0, true)); // 실제 화면 모드 변경
            volume.interactable = shake.interactable = resolution.interactable = mode.interactable = options.IsAvailable; // 실제 저장 오류 시 변경 차단
            CreateButton(panel, "FrontendInputSettingsButton", "키 설정", new Vector2(0f, -150f), new Vector2(500f, 80f), () => inputSettings?.OpenSettings()); // 실제 기존 키 설정 열기
            CreateButton(panel, "FrontendSettingsBackButton", "뒤로", new Vector2(0f, -280f), new Vector2(320f, 80f), () => Show(settingsReturn)); // 실제 이전 메뉴 복귀
            Label(panel, "FrontendShakeNote", "피격과 보스 등장 시 화면 흔들림을 조절합니다. 0%에서 꺼집니다.", new Vector2(0f, -350f), new Vector2(1200f, 40f), 20); // 실제 흔들림 기능 안내
            Label(panel, "FrontendDebugHelp", "전투 중 시험 조작\nN: 합성 재료  |  E: 합성  |  P: 피해  |  [: 몸통 손실\nH: 회복 보석  |  J: 복구 보석  |  Shift+3 / Shift+5: 포탑 등급", new Vector2(0f, -445f), new Vector2(1500f, 105f), 22); // 설정 화면의 실제 시험 조작 안내
        } // 함수 종료
        private void ChangeOptions(int volume, int shake, int resolution, bool fullscreen) // 실제 화면 설정 변경
        { // 함수 시작
            options.Change(volume, shake, resolution, fullscreen); // 실제 저장과 설정 적용
            Show(FrontendStage.Settings); // 실제 설정값 다시 표시
        } // 함수 종료
        private void BuildResults() // 실제 결과 화면 구성
        { // 함수 시작
            GameManager game = GameManager.Instance; // 실제 게임 관리자
            MetaProgressionController meta = MetaProgressionController.Instance; // 실제 진행 관리자
            Title(game != null && game.CurrentState == GameState.Victory ? "승리" : "패배", "전투 결과"); // 실제 승패 제목
            string unlocks = meta == null || string.IsNullOrEmpty(meta.LastUnlockNotice) ? "없음" : meta.LastUnlockNotice; // 실제 새 해금 내역
            string save = meta != null && meta.HasPendingSave ? "저장 실패 - 다시 시도하세요" : "저장됨"; // 실제 저장 상태
            double seconds = meta == null ? 0d : meta.LastRunSeconds; // 실제 생존 시간
            MetaProgressionService progress = meta?.Service; // 저장된 계정 진행 조회
            string levelGain = meta != null && meta.LastAccountLevelsGained > 0 ? $" (+{meta.LastAccountLevelsGained:N0})" : string.Empty; // 실제 계정 레벨 증가량
            string account = progress != null && progress.IsAvailable ? $"\n계정 레벨  {progress.AccountLevel:N0}{levelGain}\n다음 레벨  {progress.AccountScoreProgress:N0} / {progress.AccountScorePerLevel:N0}" : string.Empty; // 계정 레벨과 이월 점수
            string details = $"생존 시간  {(int)(seconds / 60d):00}:{(int)(seconds % 60d):00}\n처치  {(meta == null ? 0 : meta.Kills)}    정예  {(meta == null ? 0 : meta.Elites)}\n코어  +{(meta == null ? 0 : meta.LastAward)}{account}\n해금  {unlocks}\n{save}"; // 실제 런 성과와 계정 진행
            CharacterData resultCharacter = CharacterRunInitializer.ActiveCharacter != null ? CharacterRunInitializer.ActiveCharacter : CharacterRunInitializer.SelectedCharacter; // 실제 전투 캐릭터 또는 보존된 선택
            bool hasPortrait = resultCharacter != null && resultCharacter.Portrait != null; // 실제 캐릭터 초상화 확인
            if (hasPortrait) // 실제 초상화 표시 가능 확인
            { // 조건 시작
                Preview(panel, "FrontendResultPortrait", resultCharacter.Portrait, new Vector2(-570f, 100f), new Vector2(260f, 260f)); // 실제 선택 캐릭터의 결과 이미지
            } // 조건 종료
            Text resultDetails = Label(panel, "FrontendResultDetails", details, new Vector2(-230f, 100f), new Vector2(380f, 380f), 30); // 실제 전투 성과 표시
            resultDetails.resizeTextForBestFit = true; // 긴 해금 문구 자동 맞춤
            resultDetails.resizeTextMinSize = 20; // 전투 성과 최소 글자 크기
            resultDetails.resizeTextMaxSize = 30; // 전투 성과 최대 글자 크기
            string scoreDetails = FormatScoreDetails(meta); // 실제 항목별 점수 문구
            Text scoreLabel = Label(panel, "FrontendScoreDetails", scoreDetails, new Vector2(370f, 140f), new Vector2(760f, 280f), 29); // 아이템 항목을 포함한 점수 영역
            scoreLabel.alignment = TextAnchor.MiddleLeft; // 항목별 점수 왼쪽 정렬
            scoreLabel.resizeTextForBestFit = true; // 화면 크기에 맞는 글자 조정
            scoreLabel.resizeTextMinSize = 19; // 상세 점수 최소 글자 크기
            scoreLabel.resizeTextMaxSize = 29; // 상세 점수 최대 글자 크기
            if (meta != null && meta.ScoreFinalized) // 승패와 관계없이 확정 총점 확인
            { // 조건 시작
                Text totalLabel = Label(panel, "FrontendTotalScore", $"총점  {meta.CurrentScore:N0} / 100,000", new Vector2(370f, -85f), new Vector2(760f, 90f), scoreLabel.fontSize * 2); // 항목 아래 독립 총점 표시
                totalLabel.alignment = TextAnchor.MiddleLeft; // 점수 항목과 왼쪽 정렬
                totalLabel.resizeTextForBestFit = true; // 좁은 영역의 총점 잘림 방지
                totalLabel.resizeTextMinSize = 38; // 총점 최소 글자 크기
                totalLabel.resizeTextMaxSize = scoreLabel.fontSize * 2; // 항목의 두 배 글자 크기
                int best = meta.LastRunPersonalBest; // 방금 종료한 조합의 저장 최고점
                if (best > 0) // 저장된 최고점 존재 확인
                { // 조건 시작
                    Text record = Label(panel, "FrontendPersonalBest", $"개인 최고점  {best:N0}", new Vector2(370f, -150f), new Vector2(760f, 42f), 28); // 총점 아래 기록 표시
                    record.alignment = TextAnchor.MiddleLeft; // 총점과 왼쪽 정렬
                } // 조건 종료
            } // 조건 종료
            CreateButton(panel, "FrontendRetryButton", "재도전", new Vector2(-260f, -300f), new Vector2(430f, 90f), Retry); // 실제 재도전
            CreateButton(panel, "FrontendResultMainButton", "메인 메뉴", new Vector2(260f, -300f), new Vector2(430f, 90f), ReturnToMain); // 실제 주 메뉴 복귀
        } // 함수 종료
        private static string FormatScoreDetails(MetaProgressionController meta) // 실제 종료 점수 상세 구성
        { // 함수 시작
            if (meta == null || !meta.ScoreFinalized) // 종료 점수 미확정 확인
            { // 조건 시작
                return "점수 집계 중"; // 종료 점수 준비 상태 안내
            } // 조건 종료
            string experience = meta.ExperienceScoreTarget > 0 ? $"{meta.TotalExperience:N0} / {meta.ExperienceScoreTarget:N0}" : $"{meta.TotalExperience:N0} · 기준 미정"; // 실제 경험치와 점수 기준
            string normal = meta.NormalKillScoreTarget > 0 ? $"{meta.NormalKills:N0} / {meta.NormalKillScoreTarget:N0}" : $"{meta.NormalKills:N0} · 기준 미정"; // 실제 일반 적과 점수 기준
            return $"보스 처치  {meta.BossScore:N0} / 40,000\n" + // 실제 보스 처치 점수
                $"경험치  {meta.ExperienceScore:N0} / 20,000  ({experience})\n" + // 실제 경험치 점수와 기준
                $"일반 적  {meta.NormalKillScore:N0} / 10,000  ({normal})\n" + // 실제 일반 적 점수와 기준
                $"엘리트  {meta.EliteScore:N0} / 10,000  ({meta.Elites:N0}마리)\n" + // 실제 엘리트 점수와 처치 수
                $"남은 체력  {meta.HealthScore:N0} / 10,000\n" + // 실제 종료 시 체력 점수
                $"남은 몸통  {meta.BodyScore:N0} / 10,000\n" + // 실제 종료 시 몸통 점수
                $"아이템 보너스  {meta.PickupScore:N0}"; // 실제 상한 반영 아이템 점수
        } // 함수 종료
        private void Retry() // 실제 동일 캐릭터와 맵 재도전
        { // 함수 시작
            if (sceneContext != null && sceneContext.Kind == SceneFrontendKind.Results) // 실제 분리 결과 씬 확인
            { // 조건 시작
                SceneFrontendContext.PrepareRetry(); // 실제 포탑 재선택 예약
                if (GameManager.Instance == null || !GameManager.Instance.RestartToScene(SceneFrontendContext.GamePath)) // 실제 저장과 같은 맵 재도전 확인
                { // 조건 시작
                    SceneFrontendContext.CancelPendingStart(); // 실패한 재도전 예약 취소
                    Show(FrontendStage.Results); // 실제 저장 실패 상태 유지
                } // 조건 종료
                return; // 기존 단일 씬 재시작 생략
            } // 조건 종료
            retryMap = maps == null ? 0 : maps.SelectedIndex; // 실제 선택 맵 보존
            retryNext = true; // 실제 포탑 선택 재진입 예약
            if (GameManager.Instance == null || !GameManager.Instance.RestartRun()) // 실제 저장과 재시작 확인
            { // 조건 시작
                retryNext = false; // 실제 실패 예약 취소
                Show(FrontendStage.Results); // 실제 저장 실패 표시 갱신
            } // 조건 종료
        } // 함수 종료
        private void ReturnToMain() // 실제 보상 저장 후 주 메뉴 복귀
        { // 함수 시작
            GameManager game = GameManager.Instance; // 실제 게임 관리자
            if (game == null) // 실제 관리자 확인
            { // 조건 시작
                return; // 실제 전환 차단
            } // 조건 종료
            if (game.IsPlaying || game.IsPaused) // 실제 진행 중 런 확인
            { // 조건 시작
                game.AbandonRun(); // 실제 포기 성과 저장
            } // 조건 종료
            retryNext = false; // 실제 주 메뉴 진입 예약
            bool restarted = SceneFrontendContext.UsesSeparateScenes ? game.RestartToScene(SceneFrontendContext.MainMenuPath) : game.RestartRun(); // 실제 화면 방식별 저장과 복귀
            if (!restarted) // 실제 저장과 재시작 확인
            { // 조건 시작
                Show(FrontendStage.Results); // 실제 실패 상태 표시
            } // 조건 종료
        } // 함수 종료
        private void Title(string title, string subtitle) // 실제 화면 제목 구성
        { // 함수 시작
            Label(panel, "FrontendTitle", title, new Vector2(0f, 425f), new Vector2(1600f, 100f), 56); // 실제 화면 제목
            Label(panel, "FrontendSubtitle", subtitle, new Vector2(0f, 355f), new Vector2(1600f, 55f), 26); // 실제 화면 안내
        } // 함수 종료
        private Text Label(Transform parent, string name, string value, Vector2 position, Vector2 size, int fontSize) // 실제 글자 생성
        { // 함수 시작
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Text)); // 실제 글자 객체
            item.transform.SetParent(parent, false); // 실제 부모 화면 연결
            RectTransform rect = item.GetComponent<RectTransform>(); // 실제 글자 영역
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); // 실제 화면 중앙 기준
            rect.anchoredPosition = position; // 실제 화면 위치
            rect.sizeDelta = size; // 실제 글자 크기
            Text text = item.GetComponent<Text>(); // 실제 글자 컴포넌트
            text.font = font; // 실제 화면 글꼴
            text.fontSize = fontSize; // 실제 글자 크기
            text.alignment = TextAnchor.MiddleCenter; // 실제 가운데 정렬
            text.color = Color.white; // 실제 글자 색상
            text.text = value; // 실제 표시 문구
            text.raycastTarget = false; // 실제 아래 버튼 입력 허용
            return text; // 실제 글자 반환
        } // 함수 종료
        private void Preview(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size) // 실제 선택 대상 미리보기
        { // 함수 시작
            if (sprite == null) // 실제 이미지 연결 확인
            { // 조건 시작
                return; // 이미지 없는 미리보기 생략
            } // 조건 종료
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Image)); // 실제 미리보기 객체
            item.transform.SetParent(parent, false); // 실제 부모 화면 연결
            RectTransform rect = item.GetComponent<RectTransform>(); // 실제 이미지 영역
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); // 실제 화면 중앙 기준
            rect.anchoredPosition = position; // 실제 미리보기 위치
            rect.sizeDelta = size; // 실제 미리보기 크기
            Image image = item.GetComponent<Image>(); // 실제 이미지 컴포넌트
            image.sprite = sprite; // 실제 게임 스프라이트 적용
            image.preserveAspect = true; // 실제 이미지 비율 유지
            image.raycastTarget = false; // 실제 버튼 입력 방해 방지
        } // 함수 종료
        private Button CreateButton(Transform parent, string name, string value, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction action) // 실제 버튼 생성
        { // 함수 시작
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button)); // 실제 버튼 객체
            item.transform.SetParent(parent, false); // 실제 부모 화면 연결
            RectTransform rect = item.GetComponent<RectTransform>(); // 실제 버튼 영역
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); // 실제 화면 중앙 기준
            rect.anchoredPosition = position; // 실제 버튼 위치
            rect.sizeDelta = size; // 실제 버튼 크기
            item.GetComponent<Image>().color = new Color(0.12f, 0.34f, 0.43f, 1f); // 실제 버튼 배경색
            Button button = item.GetComponent<Button>(); // 실제 버튼 컴포넌트
            ProjectUiSkin.ApplyButton(button); // 공통 버튼 프레임 적용
            if (action != null) // 실제 버튼 동작 확인
            { // 조건 시작
                button.onClick.AddListener(action); // 실제 사용자 동작 연결
            } // 조건 종료
            Label(item.transform, name + "Label", value, Vector2.zero, size - new Vector2(20f, 10f), 25); // 실제 버튼 문구
            return button; // 실제 버튼 반환
        } // 함수 종료
    } // 형식 종료
} // 이름 공간 종료
