#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR) // Windows에서 실행 중인 제품 한정
using System; // 문자열과 예외 처리
using System.Runtime.InteropServices; // Windows 레지스트리 읽기 연결
using System.Text; // 레지스트리의 UTF-8 문자열 해석
using UnityEngine; // 게임 초기화와 현재 설정 저장

namespace ProjectEpsilon.Core // 게임 공용 초기화 영역
{ // 영역 시작
    internal static class LegacyWindowsPreferences // 이전 제품 이름의 저장값 복원
    { // 형식 시작
        private const string PreviousProductName = "Project-Epsilon"; // 이전 Windows 저장 폴더 이름
        private const string CurrentProductName = "뱀 서바이벌"; // 새 Windows 제품 이름
        private const string ImportCompletedKey = "SnakeSurvival.LegacyWindowsPrefs.v1"; // 이전 설정 복원 완료 표식
        private const int QueryValue = 1; // 레지스트리 읽기 권한
        private const int MoreData = 234; // 이름 버퍼보다 긴 레지스트리 항목
        private const int StringBinaryOrDword = 0x1a; // 문자열·바이너리·정수 값 허용
        private static readonly IntPtr CurrentUser = new IntPtr(unchecked((int)0x80000001)); // 현재 Windows 사용자의 저장소
        private static readonly string[] SavedKeys = // 이전 버전에서 사용하는 게임 저장 키
        { // 목록 시작
            "ProjectEpsilon.MetaProgress.v1", // 계정 레벨과 성장 저장
            "ProjectEpsilon.FrontendOptions.v1", // 화면과 소리 옵션
            "ProjectEpsilon.InputBindings", // 사용자 지정 조작 키
            "ProjectEpsilon.TutorialCompleted.v1" // 조작 안내 완료 상태
        }; // 목록 종료

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] // 메뉴와 성장 초기화 전 실행
        private static void Import() // 현재 게임의 누락된 설정만 복원
        { // 함수 시작
            if (!string.Equals(Application.productName, CurrentProductName, StringComparison.Ordinal) || PlayerPrefs.HasKey(ImportCompletedKey)) // 다른 제품과 완료된 복원 제외
            { // 조건 시작
                return; // 실제 제품에서만 복원
            } // 조건 종료

            string root = Application.isEditor ? @"Software\Unity\UnityEditor" : @"Software"; // 에디터와 Windows 빌드의 저장 위치
            string path = $@"{root}\{Application.companyName}\{PreviousProductName}"; // 같은 회사의 이전 제품 저장 경로
            if (RegOpenKeyExW(CurrentUser, path, 0, QueryValue, out IntPtr previous) != 0) // 이전 저장소 읽기 전용 열기
            { // 조건 시작
                return; // 이전 저장소가 없는 설치의 기본값 유지
            } // 조건 종료

            try // 이전 저장소 핸들 종료 보호
            { // 예외 처리 시작
                var nameBuffer = new StringBuilder(256); // 저장된 게임 키 이름 버퍼
                for (int index = 0; ; index++) // 오래된 제품의 실제 저장 키 순회
                { // 반복 시작
                    int length = nameBuffer.Capacity; // 현재 읽을 키 이름 길이
                    int status = RegEnumValueW(previous, index, nameBuffer, ref length, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero); // 일반 키와 해시 접미사가 붙은 키 조회
                    if (status == MoreData) // 게임 키 최대 길이를 넘는 항목 확인
                    { // 조건 시작
                        continue; // 관련 없는 긴 이름 생략
                    } // 조건 종료
                    if (status != 0) // 항목 순회 종료 또는 읽기 실패 확인
                    { // 조건 시작
                        break; // 레지스트리 순회 종료
                    } // 조건 종료
                    string storedName = nameBuffer.ToString(); // 실제 저장 이름
                    string key = Array.Find(SavedKeys, candidate => storedName == candidate || storedName.StartsWith(candidate + "_h", StringComparison.Ordinal)); // 제품 저장 키만 선별
                    if (key != null && !PlayerPrefs.HasKey(key)) // 새 제품에서 이미 저장한 값 보존
                    { // 조건 시작
                        RestoreValue(previous, storedName, key); // 이전 값의 자료형에 맞춰 복원
                    } // 조건 종료
                } // 반복 종료

                PlayerPrefs.SetInt(ImportCompletedKey, 1); // 재실행과 초기화 후 반복 복원 방지
                PlayerPrefs.Save(); // 현재 제품 저장소에 한 번 저장
            } // 예외 보호 종료
            catch (PlayerPrefsException error) // 현재 제품의 저장 실패 처리
            { // 오류 처리 시작
                Debug.LogWarning($"[뱀 서바이벌] 이전 설정을 불러오지 못했습니다. {error.Message}"); // 기존 저장소 복원 오류 안내
            } // 오류 처리 종료
            finally // 열린 Windows 키 정리
            { // 정리 시작
                RegCloseKey(previous); // 읽기 전용 레지스트리 핸들 반환
            } // 정리 종료
        } // 함수 종료

        private static void RestoreValue(IntPtr previous, string storedName, string key) // 이전 저장 값의 실제 자료형 복원
        { // 함수 시작
            int size = 0; // 저장 값 읽기 버퍼 크기
            if (RegGetValueW(previous, null, storedName, StringBinaryOrDword, out int type, null, ref size) != 0 || size <= 0 || size > 8 * 1024 * 1024) // 읽기 가능한 설정 크기 확인
            { // 조건 시작
                return; // 누락 값과 비정상 크기 제외
            } // 조건 종료
            var bytes = new byte[size]; // 실제 저장 값 크기의 배열
            if (RegGetValueW(previous, null, storedName, StringBinaryOrDword, out type, bytes, ref size) != 0) // 실제 저장 값 읽기
            { // 조건 시작
                return; // 읽을 수 없는 설정 제외
            } // 조건 종료
            if (type == 4 && size == sizeof(int)) // DWORD 정수값 확인
            { // 조건 시작
                PlayerPrefs.SetInt(key, BitConverter.ToInt32(bytes, 0)); // 조작 안내 완료값 복원
            } // 조건 종료
            else if (type == 1 || type == 3) // Windows 문자열 또는 Unity UTF-8 바이트 확인
            { // 조건 시작
                Encoding encoding = type == 1 ? Encoding.Unicode : Encoding.UTF8; // 원본 저장 형식의 문자 인코딩
                PlayerPrefs.SetString(key, encoding.GetString(bytes, 0, size).TrimEnd('\0')); // 성장·화면·조작 설정 복원
            } // 조건 종료
        } // 함수 종료

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)] // Windows 레지스트리 키 열기 연결
        private static extern int RegOpenKeyExW(IntPtr key, string subKey, int options, int access, out IntPtr result); // 읽기 전용 키 핸들 요청
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)] // Windows 레지스트리 값 이름 열거 연결
        private static extern int RegEnumValueW(IntPtr key, int index, StringBuilder name, ref int length, IntPtr reserved, IntPtr type, IntPtr data, IntPtr size); // 번호에 해당하는 값 이름 조회
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)] // Windows 레지스트리 값 읽기 연결
        private static extern int RegGetValueW(IntPtr key, string subKey, string name, int flags, out int type, [Out] byte[] data, ref int size); // 저장 값의 자료형과 바이트 조회
        [DllImport("advapi32.dll", ExactSpelling = true)] // Windows 레지스트리 키 닫기 연결
        private static extern int RegCloseKey(IntPtr key); // 열린 레지스트리 핸들 반환
    } // 형식 종료
} // 영역 종료
#endif // 다른 플랫폼의 Windows 저장소 접근 제외
