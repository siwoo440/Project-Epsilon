using UnityEngine; // Unity 데이터 기능

namespace ProjectEpsilon.Progression // 성장 영역
{ // 이름 공간 시작
    [CreateAssetMenu(fileName = "ExperiencePickupSettings", menuName = "Project Epsilon/Experience Pickup Settings")] // 설정 에셋 생성 메뉴
    public sealed class ExperiencePickupSettings : ScriptableObject // 경험치 보석 임시 설정
    { // 형식 시작
        [Min(0.1f)] [SerializeField] private float attractionRange = 2.6f; // 보석 흡수 범위
        [Min(0.1f)] [SerializeField] private float attractionSpeed = 6f; // 보석 흡수 속도
        [Min(0.01f)] [SerializeField] private float collectDistance = 0.22f; // 보석 획득 거리
        [Min(0f)] [SerializeField] private float fieldDropInterval; // 정기 필드 보석 간격이며 0이면 비활성
        [Min(1)] [SerializeField] private int fieldDropExperience = 10; // 필드 보석 한 개의 경험치

        public float AttractionRange => Mathf.Max(0.1f, attractionRange); // 안전한 흡수 범위
        public float AttractionSpeed => Mathf.Max(0.1f, attractionSpeed); // 안전한 흡수 속도
        public float CollectDistance => Mathf.Max(0.01f, collectDistance); // 안전한 획득 거리
        public float FieldDropInterval => Mathf.Max(0f, fieldDropInterval); // 정기 필드 보석의 안전한 전투 시간 간격
        public int FieldDropExperience => Mathf.Max(1, fieldDropExperience); // 필드 보석의 안전한 경험치
    } // 형식 종료
} // 이름 공간 종료
