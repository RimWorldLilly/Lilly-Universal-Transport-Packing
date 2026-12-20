# Lilly Universal Transport Packing

RimWorld 1.7에서 여러 운반 대상 지정 창에 동일한 두 개의 최대 선택 버튼을 추가하는 독립 편의 모드입니다.

## 주요 기능

### 공통 버튼

- **물품 최대 선택**: Pawn 범주가 아닌 전송 항목을 최대 전송 가능 수량으로 설정합니다.
- **사람·동물 최대**: Pawn 범주 항목을 최대 전송 가능 수량으로 설정합니다.
- 사람, 동물, 메카노이드 등은 ThingCategory.Pawn 기준으로 분류합니다.
- 한 버튼을 눌러도 반대쪽 분류의 선택량은 변경하지 않습니다.
- 바닐라 초기화, 적재, 수락, 전송, 출발, 취소 버튼은 그대로 유지합니다.

### 적용 창

| 바닐라 창 | 적용 범위 |
| --- | --- |
| Dialog_LoadTransporters | 여객 왕복선 및 일반 수송 포드 등 모든 바닐라 운송기 적재창 |
| Dialog_EnterPortal | Odyssey 고대 저장고 포탈 운반창 |
| Dialog_FormCaravan | 신규 상단 구성 및 기존 상단 재편 |

### 상단 구성창의 자동 여행 보급품

상단 구성창은 자동 여행 보급품 선택이 켜져 있으면 전송 목록 변경 후 바닐라가 식량·의약품·침대 등 여행 보급품을 다시 계산할 수 있습니다. 이 계산은 사용자가 누른 버튼의 반대 분류 선택량에도 영향을 줄 수 있습니다.

따라서 두 버튼 중 하나를 누르면 자동 여행 보급품 선택을 해제하고 수동 선택으로 전환합니다. 선택 후에는 바닐라의 Notify_TransferablesChanged()를 호출해 질량, 수용량, 이동 속도, 식량 관련 계산 및 Biotech 메카노이드 동반 규칙을 갱신합니다.

### 버튼 배치

- 운송기/고대 저장고 창: Reset과 Accept 사이의 공간에 두 버튼을 배치합니다.
- 상단 구성창: Cancel과 Reset 사이에 물품 버튼, Change Route와 Send 사이에 Pawn 버튼을 배치합니다.
- 버튼을 표시할 충분한 공간이 없는 경우 바닐라 버튼과 겹치지 않도록 추가 버튼을 숨깁니다.

## 이전 개별 모드와 함께 사용할 때

이 모드는 다음 두 기존 모드를 필수로 요구하지 않습니다.

- [Lilly Passenger Shuttle Packing](https://github.com/RimWorldLilly/Lilly-Passenger-Shuttle-Packing)
- [Lilly Ancient Hatch Packing](https://github.com/RimWorldLilly/Lilly-Ancient-Hatch-Packing)

중복 버튼을 방지하기 위해 기존 Passenger Shuttle Packing이 활성화되어 있고 현재 창이 CompShuttle을 사용하는 여객 왕복선 창이면 새 모드는 해당 창에 버튼을 추가하지 않습니다. 일반 수송 포드에는 새 모드의 버튼이 계속 적용됩니다.

기존 Ancient Hatch Packing이 활성화되어 있으면 Dialog_EnterPortal에 새 모드의 버튼을 추가하지 않습니다.

새 모드 하나로 모든 세 창을 통일하려면 두 기존 개별 모드를 비활성화하세요. 개별 모드를 활성화한 상태에서는 해당 개별 모드가 기존 창의 버튼을 담당합니다.

## 설치

1. Harmony를 설치하고 활성화합니다.
2. 이 저장소를 RimWorld의 Mods 폴더 아래에 둡니다.
3. 모드 목록에서 Lilly Universal Transport Packing을 활성화합니다.
4. 기존 두 개별 모드의 버튼까지 새 모드로 통일하려면 해당 개별 모드를 비활성화합니다.

## 빌드

Windows에서 모드 루트의 Build.bat을 실행합니다.

- 대상 프레임워크: net10.0
- 지원 SDK: .NET SDK 10 또는 11
- 게임 참조: RimWorld 설치 루트의 Assembly-CSharp.dll 및 UnityStubs.dll
- Harmony 참조: Steam Workshop 2009463077의 1.7/Assemblies/0Harmony.dll
- 출력: Assemblies/LillyUniversalTransportPacking.dll

경로는 모드 폴더 구조를 기준으로 계산하며 드라이브 문자나 사용자별 절대경로를 소스에 기록하지 않습니다.

## 개발 범위 및 제한

현재는 아래 세 바닐라 창을 대상으로 구현했습니다. 다른 모드가 자체적으로 별도의 운반 창을 구현한 경우 해당 창까지 자동으로 적용되는 것은 아닙니다. 새 대상을 추가할 때는 해당 창의 실제 TransferableOneWay 목록, UI 버튼 레이아웃, 선택 변경 후 캐시 갱신 메서드를 확인한 뒤 별도 Harmony 패치를 추가해야 합니다.

모드 옵션이나 저장형 규칙은 제공하지 않습니다.

## 의존성 및 버전

- RimWorld 1.7
- Harmony
- PackageId: lilly.universaltransportpacking
- Harmony ID: lilly.universaltransportpacking
