# AI 작업 가이드

## 프로젝트
- 모드: Lilly Universal Transport Packing
- 저장소: https://github.com/RimWorldLilly/Lilly-Universal-Transport-Packing
- PackageId: lilly.universaltransportpacking
- Harmony ID: lilly.universaltransportpacking
- 대상 게임: RimWorld 1.7
- 필수 의존성: Harmony
- 현재 About 버전: 1.1.2 (기본 브랜치 커밋 수 2)

작업을 시작하기 전에 이 문서와 RimWorldModBase의 README.MD를 함께 읽는다.
공통 빌드·경로·버전·CHANGELOG 규칙은 다음 문서를 기준으로 한다.
https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD

## 구현 범위
바닐라의 다음 세 운반 대상 지정 창에 같은 두 버튼을 추가한다.

1. Dialog_LoadTransporters
   - 여객 왕복선과 일반 수송 포드 등 이 창을 사용하는 운송기를 대상으로 한다.
   - 물품 최대 선택: ThingCategory.Pawn이 아닌 TransferableOneWay 항목.
   - 사람·동물 최대: ThingCategory.Pawn인 TransferableOneWay 항목.
   - 선택 후 CountToTransferChanged()를 호출해 적재/질량 관련 캐시를 갱신한다.
2. Dialog_EnterPortal
   - Odyssey의 고대 저장고 포탈 운반 창을 대상으로 한다.
   - transferables 목록의 각 항목에 AdjustTo(GetMaximumToTransfer())를 적용한다.
3. Dialog_FormCaravan
   - 상단 구성과 상단 재편 창을 대상으로 한다.
   - 현재 탭과 무관하게 전체 transferables 목록에서 선택한다.
   - 자동 여행 보급품 선택을 끄고 travelSuppliesTransfer.readOnly를 false로 설정한 뒤 Notify_TransferablesChanged()를 호출한다.
   - 자동 선택이 켜진 채 알림 메서드를 호출하면 물품 분류의 선택량이 다시 계산될 수 있으므로, 두 버튼 모두 수동 선택으로 전환한다.

## 주요 파일
- Source/Mod.cs: Harmony 초기화.
- Source/Utilities/TransferableSelectionUtility.cs: 공통 버튼 렌더링, TransferableOneWay 분류 및 최대 수량 선택, 기존 모드 로드 여부 확인.
- Source/Patches/DialogLoadTransportersPatch.cs: 운송기 창 패치 및 기존 Passenger Shuttle Packing과 중복 방지.
- Source/Patches/DialogEnterPortalPatch.cs: 고대 저장고 창 패치 및 기존 Ancient Hatch Packing과 중복 방지.
- Source/Patches/DialogFormCaravanPatch.cs: 상단 구성창 버튼 배치와 자동 보급품 선택/캐시 갱신.
- Languages/Korean/Keyed/LillyUniversalTransportPacking.xml: 한국어 버튼 텍스트.
- Languages/English/Keyed/LillyUniversalTransportPacking.xml: 영어 버튼 텍스트.
- About/About.xml: 모드 메타데이터 및 기능 설명.
- Build.bat / Source/Mod.csproj: net10.0 빌드.

## UI 배치
- Dialog_LoadTransporters와 Dialog_EnterPortal은 바닐라 Reset과 Accept 사이의 빈 공간에 버튼 두 개를 배치한다. 필요한 폭이 확보되지 않으면 두 버튼을 표시하지 않는다.
- Dialog_FormCaravan은 Cancel과 Reset 사이, 그리고 Change Route와 Send 사이의 빈 공간에 버튼을 하나씩 배치한다. 두 버튼의 폭은 사용 가능한 두 공간 중 좁은 쪽에 맞추며 폭이 부족하면 표시하지 않는다.
- 버튼 높이는 40px이며 하단 버튼 기준 위치를 유지한다.
- 바닐라 버튼을 대체하거나 가리지 않는다.

## 이전 개별 모드와 공존
- 이전 Passenger Shuttle Packing의 PackageId는 lilly.passengershuttlepacking이다. 해당 모드가 활성화되어 있고 현재 transporters 목록이 CompShuttle을 포함하면 새 패치는 버튼을 표시하지 않는다. 일반 수송기에는 새 패치가 계속 적용된다.
- 이전 Ancient Hatch Packing의 PackageId는 lilly.ancienthatchpacking이다. 해당 모드가 활성화되어 있으면 Dialog_EnterPortal에서 새 패치는 버튼을 표시하지 않는다.
- 두 모드는 선택적 호환 대상이며 필수 의존성이 아니다. 새 모드의 버튼을 모든 대상 창에서 사용하려면 이전 개별 모드를 비활성화한다.
- About.xml의 loadAfter에도 이전 PackageId를 등록해 로드 순서를 명확히 한다.

## 유지 원칙
- 사람·동물 구분은 Pawn 종류를 일일이 나열하지 않고 ThingCategory.Pawn으로 처리한다.
- 대상 분류 외의 CountToTransfer를 직접 변경하지 않는다.
- 기존 Reset / Accept / Cancel / Send 동작을 대체하지 않는다.
- 자동 적재, 자동 출발, 저장된 규칙, 설정 메뉴 등 요청받지 않은 기능을 추가하지 않는다.
- 현재 지원 범위는 위 세 바닐라 창이다. 다른 모드가 독립적으로 구현한 운반 창까지 무차별 패치하지 않는다.
- 모드 옵션 메뉴를 추가하지 않았으므로 Lilly_64 옵션 아이콘은 필요하지 않다.

## 검증 상태
- 소스는 RimWorldLib의 RimWorld 1.7 구현을 기준으로 작성했다.
- GitHub 저장소 파일 반영은 완료하되, 이 실행 환경에는 사용자의 게임 설치 DLL과 Windows 빌드 환경이 연결되어 있지 않으므로 실제 dotnet 빌드 및 인게임 테스트는 수행하지 않았다.
- 실제 빌드/인게임 검증 후 이 항목을 갱신한다.
