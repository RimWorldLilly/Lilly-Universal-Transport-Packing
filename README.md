[AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

# Lilly Universal Transport Packing

RimWorld 1.7 운반 대상 지정 창의 일괄 선택·정렬·적재 보조 모드입니다.

## 기능
- 폰 전체 선택 및 물품 전체 선택
- 설정된 인원수만큼 정렬 순서대로 폰 자동 선택
- 잔여 수용 가능 질량을 계산한 물품 채우기 및 여유 질량 설정
- 거래/운반 목록 상단 정렬 버튼
- 인원 정렬: 전투력, 이름, 건강, 이동 속도
- 물품 정렬: 이름, 질량, 시장 가치
- 수락 버튼 왼쪽 설정 버튼을 통한 Mod Options 접근

## 적용 창
- 운송기 적재 창
- Odyssey 고대 저장고 포탈 창
- 상단 구성 및 재편 창

고대 저장고 포탈에는 질량 제한이 없으므로 **물품 전체 선택**만 표시하고, 중복 동작인 **물품 채우기** 버튼은 표시하지 않습니다. 운송기/상단 구성 창에서는 여유 질량을 반영해 수용량 내에서 채웁니다.

## 빌드
Windows에서 루트의 Build.bat을 실행합니다. GitHub Actions는 .NET SDK 10 및 RimWorldModBase 참조 DLL을 사용해 빌드하고 변경된 모드 DLL을 Assemblies에 커밋합니다.
