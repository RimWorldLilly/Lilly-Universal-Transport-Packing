# AI 작업 가이드

## 프로젝트
- 모드: Lilly Universal Transport Packing
- 저장소: https://github.com/RimWorldLilly/Lilly-Universal-Transport-Packing
- PackageId / Harmony ID: lilly.universaltransportpacking
- 대상 게임: RimWorld 1.7
- 필수 의존성: Harmony
- About 버전은 GitHub Actions가 기본 브랜치 커밋 수에 따라 자동 갱신한다.

작업 시작 전 README.md와 RimWorldModBase의 README.MD 및 관련 작업 스킬을 읽는다.
공통 빌드·경로·버전·CHANGELOG 규칙은 https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD 를 따른다.

## 핵심 파일
- Source/Mod.cs: Mod 초기화, Mod Options 연결, Harmony 초기화.
- Source/Settings/UniversalTransportPackingSettings.cs: 자동 선택 인원수, 여유 질량, 정렬 설정 저장.
- Source/Utilities/TransferableSelectionUtility.cs: 정렬, 자동 선택, 물품 질량 채우기, 공통 버튼.
- Source/Patches/DialogLoadTransportersPatch.cs: 운송기 적재창 UI 및 질량 한도 처리.
- Source/Patches/DialogFormCaravanPatch.cs: 상단 구성창 UI 및 질량 한도 처리.
- Source/Patches/DialogEnterPortalPatch.cs: 고대 저장고 포탈 창. 질량 제한이 없으므로 물품 전체 선택만 표시하고 물품 채우기 버튼은 숨긴다.
- Languages/: 한국어·영어 번역.
- Build.bat / Source/Mod.csproj: .NET 10 빌드.

## UI/동작 확정 사항
- 기존 폰 전체 및 물품 전체 버튼을 유지한다.
- 하단 버튼 영역은 2열 2행으로 배치: 폰 전체/물품 전체, 인원수 선택/물품 채우기.
- 고대 저장고 포탈에서는 물품 전체 선택과 물품 채우기가 같은 동작이므로 물품 전체 선택만 표시한다. 폰 전체 및 인원수 선택은 유지한다.
- 수락 버튼 왼쪽에 설정 진입 버튼을 배치한다.
- 운반 목록 상단에 정렬 버튼을 둔다.
- 인원수 자동 선택은 현재 정렬된 Pawn 순서를 사용한다.
- Pawn 전투력 정렬은 PawnKindDef.combatPower 내림차순이며 동점은 이름순이다.
- 물품 채우기는 기존 선택 수량을 유지하면서 잔여 질량을 초과하지 않는 최대 수량을 추가한다.
- 상단 구성창에서 선택을 변경하면 자동 여행 보급품 선택을 끄고 바닐라 캐시 갱신 메서드를 호출한다.

## 주의사항
- 기존 Lilly Passenger Shuttle Packing 및 Lilly Ancient Hatch Packing과 중복 UI를 만들지 않는다.
- 빌드 전 실제 RimWorld 1.7 API와 참조 DLL에서 멤버 존재 여부를 확인한다.
- 기능 변경 시 README, About, 번역, CHANGELOG 및 이 문서를 함께 갱신한다.
- GitHub Actions는 Windows + .NET SDK 10으로 빌드하고 모드 DLL만 Assemblies에 반영한다.
- 빌드 성공과 인게임 테스트는 별도로 기록한다.
