# 구현 설계 가이드

- 작성일: 2026-12-11
- 상태: 큰 구조, M1(권총), M2(일반 드론 · 방패 · 체력, 2026-12-13) 확정. M3는 규칙에 따른 상태 · 이벤트 · Layer · 시간 기준을 보탰고(2026-12-14), 수치 파일 구성 등 세부 구조는 해당 이슈(VR-07 ~ 10, 28)에서 정합니다. M4(정보 표시 · 패널, 2026-12-15)는 표시 스크립트와 이벤트 연결을 보탰고, 재시작 방식은 VR-13에서 정했습니다 (7장).
- 이 문서는 **어떤 구조로 만드는지**와 그 이유를 정리합니다. 무엇을 만드는지는 `01_FunctionalSpec.md`, 규칙과 수치는 `GameDesign/`의 기획서를 봅니다.
- 판단 기준: **나중에 이것을 바꾸면 몇 군데를 고쳐야 하는가?** 적을수록 좋습니다.

## 1. 폴더

```
Assets/
├─ Scenes/        Main (단일 씬)
├─ Scripts/
│  ├─ Player/       권총, 그립건, 방패, 체력
│  ├─ Enemy/        일반 드론, 충전용 적
│  ├─ Projectiles/  총알, 적 탄환, 대형 투사체
│  ├─ GameFlow/     게임 진행, 웨이브, 불렛타임
│  └─ UI/           경고, 게이지, 패널
├─ Prefabs/       실행 중에 생성할 오브젝트
├─ Data/          수치 파일 (ScriptableObject)
├─ Input/         입력 에셋 (GameInput, XRI Default Input Actions)
├─ Materials/     직접 만든 머티리얼
└─ Imports/       외부 에셋 원본 (수정하지 않음, 커밋 제외)
```

- 종류별로 나눕니다. 기능별로 묶으면 총알처럼 함께 쓰는 파일의 위치가 애매합니다.
- 폴더는 필요한 이슈에서 만듭니다.
- `Imports/`는 커밋되지 않으므로 직접 만든 프리팹과 머티리얼을 그 안에 두지 않습니다.
- 권총의 코드 이름은 씬과 효과음에 맞춰 `HandGun`으로 합니다.

## 2. 씬

`(VR-nn)`은 해당 이슈에서 추가하고, 나머지는 이미 씬에 있습니다.

```
XR Interaction Manager
XR Origin (VR)
└─ Camera Offset
   ├─ Left Controller
   │  └─ ShieldVisual            (VR-05) 외형만. Prefabs/Shield 사용
   │     └─ ShieldGauge          (VR-12) 방패 가장자리 바 게이지. 씬에서만 추가 (프리팹에 Apply하지 않음)
   ├─ Right Controller
   │  ├─ PanelRayInteractor      (VR-13) 패널 전용 레이. 패널이 떠 있을 때만 켜짐
   │  ├─ Weapon
   │  │  ├─ HandGun
   │  │  │  ├─ Muzzle            총알이 나오는 위치와 방향
   │  │  │  └─ Gun_Rifle         모델
   │  │  └─ GripGun              (기능은 VR-10)
   │  ├─ HPText                  (VR-12) 체력 숫자
   │  └─ BulletTimeDisplay       (VR-08, P1)
   ├─ Main Camera
   │  └─ WarningCanvas           (VR-11)
   └─ PlayerBody                 (VR-04) 피격 캡슐
      └─ Shield                  (VR-05) Shield 스크립트, 몸 전체를 감싸는 구 판정
Game                             (VR-06부터) 게임 진행, 웨이브, 불렛타임
Volumes                          (VR-06) 체력 비네트(HealthVolume), 피격 효과(HitVolume), 발광 번짐(BloomVolume, VR-09)
Waypoints                        (VR-03)
PanelCanvas                      (VR-13) PanelUI. 시작, 안내 1 · 2, 결과 패널
Environment                      (VR-14) 바닥, 구조물. 배치는 GameDesign/05_InfoUIDesign.md 5장
Directional Light
```

- `HPText`와 `BulletTimeDisplay`는 무기를 바꿔도 유지되도록 `Weapon` 밖에 둡니다.
- `PlayerBody`는 고개를 숙여도 기울지 않도록 카메라의 자식으로 두지 않고 위치만 따라가게 합니다. `Position Constraint`(Source: Main Camera)를 쓰고, 캡슐은 콜라이더의 Center로 내립니다.
- 방패 판정은 왼손 위치와 관계없이 몸 전체를 막도록 `PlayerBody` 아래의 `Shield`에 둡니다. 탄환이 닿은 콜라이더에서 `Shield` 스크립트를 바로 찾을 수 있도록 스크립트와 콜라이더를 같은 오브젝트에 둡니다. 방패를 펼칠 때는 `ShieldVisual` 안의 `EnegyField`만 Inspector로 연결해 켜고 끕니다. `ShieldVisual` 루트와 `WallWindow_Straight`는 늘 켜져 있습니다.
- `ShieldGauge`는 `ShieldVisual` 루트에 둡니다. `WallWindow_Straight` 아래에 두면 그 오브젝트의 Scale 0.1과 회전이 곱해집니다 (VR-12).
- 방패를 접을 때는 `Shield` 오브젝트가 아니라 콜라이더만 끕니다. 오브젝트를 끄면 스크립트도 멈춰 입력과 게이지 처리가 끊깁니다.
- 씬의 `Enemy_EyeDrone`, `Enemy_QuadShell`은 크기 확인용입니다. VR-03과 VR-09에서 프리팹으로 만든 뒤 씬에서 제거합니다.
- 체력 비네트는 `HealthVolume`의 Weight를 1로 고정하고 Vignette의 Intensity를 바꿉니다. Weight를 바꾸면 Smoothness도 함께 섞여 1이 유지되지 않습니다. 스크립트에서는 `sharedProfile`이 아니라 `profile`로 읽어 원본 에셋을 바꾸지 않습니다 (VR-06).
- 피격 붉은 효과는 `HitVolume`의 Weight를 1에서 0으로 줄여 사라지게 합니다. 프로필 값은 고정합니다 (VR-06).

## 3. 프리팹

- 실행 중에 생성하는 것만 프리팹으로 만듭니다: 총알(VR-02), 일반 드론과 적 탄환(VR-03, 04), 충전용 적과 대형 투사체(VR-09), 이펙트(VR-15)
- 권총, 방패, 패널은 하나씩만 있으므로 씬 오브젝트로 둡니다.
- 부모에는 스크립트와 콜라이더를, 자식에는 모델만 둡니다. 모델을 바꿔도 기능과 판정이 유지됩니다.

## 4. 스크립트의 책임

바뀌는 이유와 존재하는 기간이 같으면 묶고, 다르면 나눕니다. 예를 들어 총알은 권총과 존재 기간이 달라 나누지만, 입력 · 연사 간격 · 진동은 "한 발 쏘기"로 함께 바뀌므로 `HandGun`에 둡니다.

| 폴더 | 스크립트 | 책임 | 이슈 |
| --- | --- | --- | --- |
| Player | `HandGun` | 트리거 입력, 연사 간격 확인, 총알 생성, 발사 진동 | VR-02 |
| | `WeaponDataSO` | 총알을 쏘는 무기의 수치 보관 (ScriptableObject). 권총은 `HandGunData` 파일을 사용 | VR-02 |
| | `Shield` | 펼치기(외형과 판정 켜고 끄기), 게이지, 전개 · 방어 진동 | VR-05 |
| | `ShieldDataSO` | 방패 수치 보관: 게이지 최대량, 소모 속도, 전개 · 방어 진동 | VR-05 |
| | `PlayerHP` | 체력 감소, 피격 진동 | VR-06 |
| | `PlayerHPDataSO` | 체력 수치 보관: 최대 체력, 피격 진동 | VR-06 |
| | `WeaponSwitcher` | 무기 전환, 전환 진동. 수치가 적어 수치 파일 없이 직렬화 필드로 둠 | VR-10 |
| | `GripGun` | 잡기, 방패 충전, 잡기 · 흡수 진동. `NearFarInteractor`의 Select 이벤트로 잡은 적을 알아냄 | VR-10 |
| | `GripGunDataSO` | 그립건 수치 보관: 충전 인식 거리, 충전량, 잡기 · 흡수 진동 | VR-10 |
| Projectiles | `Bullet` | 이동, 유지 시간 뒤 제거, 드론에 명중 | VR-02, 03 |
| | `EnemyProjectile` | 이동, 방패나 플레이어에 명중. 일반 탄환과 대형 투사체가 함께 사용. 일반 드론의 탄환 프리팹은 `DroneProjectile`, 대형 투사체 프리팹은 `ChargeEffect`. 피해량은 쏘는 쪽이 `Launch`로 넘겨줌 | VR-04, 09 |
| Enemy | `Drone` | 이동, 발사 예고, 발사, 파괴 | VR-03, 04 |
| | `DroneDataSO` | 일반 드론과 충전용 적의 수치 보관: 이동 속도, 예고 시간, 충전 시간, 탄환 속도 · 유지 시간 · 피해량, 흡수 후 사라지는 시간 · 내려가는 속도, 던지기 기준 속도 · 던진 적 유지 시간. 에셋은 적마다 하나씩(`DroneData`, `ChargeDroneData`). 발사 간격은 웨이브마다 달라 `WaveManager`가 생성할 때 넘겨줌 | VR-03, 04, 07, 09, 10, 28 |
| | `ChargeDrone` | 이동, 공격 충전, 잡힌 상태, 흡수(잡기 해제, 내려가며 사라짐, 처치 알림), 던져짐(놓기 판정, 접촉 피해, 유지 시간 뒤 제거) | VR-09, 10, 28 |
| GameFlow | `GameManager` | 시작, 승리, 패배 상태 관리 | VR-06, 13 |
| | `WaveManager` | 적 생성, 웨이브 진행 | VR-07 |
| | `WaveDataSO` | 웨이브 수치 보관: 쉬는 시간, 웨이브 번호 표시 시간, 웨이브 목록(배열 순서 = 웨이브 순서). 웨이브 한 칸은 `[Serializable]` 클래스 `WaveInfo`(일반 드론 수, 동시 등장 수, 등장 시간차, 발사 간격) | VR-07 |
| | `BulletTime` | 시간 배율, 지속 시간, 쿨타임 (P1) | VR-08 |
| | `InputModeSwitcher` | 게임 상태에 따라 전투 입력과 패널 입력을 켜고 끔 | VR-13 |
| UI | `HPVignette` | 체력 단계 비네트, 1칸 박동, 피격 붉은 효과. 받은 상태를 표시만 함 | VR-06 |
| | `HPVignetteDataSO` | 비네트 수치 보관: 칸별 세기, 박동 주기 · 최저값, 붉은 효과 사라지는 시간 | VR-06 |
| | `WaveText` | "WAVE N"을 표시 시간 동안 켰다 끔. 받은 상태를 표시만 함. 항상 켜져 있는 `WaveCanvas`에 붙이고 자식 텍스트만 켜고 끔 | VR-07 |
| | `WarningUI` | 시야 판정, 경고 대상 관리, 좌 · 우 아이콘 깜빡임. `WaveManager`의 적 생성 이벤트로 받은 적의 이벤트를 구독 | VR-11 |
| | `ShieldGauge` | 방패 게이지 바 길이 갱신. 받은 상태를 표시만 함 | VR-12 |
| | `HPText` | 체력 숫자 갱신. 받은 상태를 표시만 함 | VR-12 |
| | `PanelUI` | 게임 상태에 맞는 패널 표시, 버튼으로 패널 사이 이동 | VR-13 |

**권총의 흐름 (VR-02)**

```
트리거 누름 ➔ HandGun: 연사 간격이 지났나?
                 ├─ 아니요 ➔ 무시
                 └─ 예 ➔ Muzzle 위치에 Bullet 생성 (속도, 유지 시간 전달)
                        ➔ 오른손 진동
```

`Bullet`은 `WeaponDataSO`를 모릅니다. 수치는 `HandGun`이 읽어 넘겨줍니다.

방패를 펼친 동안에는 `HandGun`이 발사 조건을 확인할 때 `Shield`가 펼쳐져 있는지 함께 읽고, 펼쳐져 있으면 무시합니다 (VR-05).

**일반 드론의 흐름 (VR-03, 04)**

```
이동 ➔ 발사 간격이 지났나?
         ├─ 아니요 ➔ 이동 계속
         └─ 예 ➔ 그 자리에서 멈추고 예고 (눈 앞의 발광 구 켜기. 예고 시작 이벤트는 VR-11)
                ➔ 예고 시간이 지나면 FirePoint를 피격 캡슐 중심으로 돌려 EnemyProjectile 생성 (속도, 유지 시간 전달)
                ➔ 원래 향하던 웨이포인트로 이동
```

- `EnemyProjectile`은 `DroneDataSO`를 모릅니다. 수치는 `Drone`이 읽어 넘겨줍니다.
- VR-07 전까지는 드론 프리팹을 씬에 직접 놓고 `Waypoints`와 `PlayerBody`를 Inspector로 연결합니다. VR-07부터는 `WaveManager`가 생성하면서 넘겨줍니다.

## 5. 참조 방향

참조는 한 방향으로만 합니다. 서로 참조하면 하나를 고칠 때 다른 쪽도 깨집니다.

```
HandGun ➔ Bullet ➔ Drone ➔ EnemyProjectile ➔ Shield, PlayerHP
HandGun ➔ Shield (펼쳐져 있는지 확인)
WeaponSwitcher ➔ HandGun, GripGun
GripGun ➔ ChargeDrone, Shield
ChargeDrone ➔ Drone (던져서 명중)
GameManager ➔ WaveManager, PlayerHP
WaveManager ➔ Drone, ChargeDrone
Shield, GripGun, BulletTime, InputModeSwitcher ➔ GameManager (상태 변경 이벤트 구독)
UI ➔ PlayerHP, Shield, BulletTime, GameManager, WaveManager
WarningUI ➔ Drone, ChargeDrone (생성 이벤트로 받은 적 구독)
```

- **명중은 공격하는 쪽이 알립니다.** 드론은 "맞았다"만 처리하므로, 던지기(VR-28)가 추가되어도 같은 메서드를 씁니다.
- **씬 오브젝트끼리는 Inspector로 연결합니다.** 무엇이 필요한지 컴포넌트에서 보입니다.
- **프리팹에 필요한 씬 오브젝트는 생성하는 쪽이 넘겨줍니다.** 프리팹에는 씬 오브젝트를 미리 연결할 수 없습니다.

## 6. 이벤트

**명령은 직접 호출하고, 소식은 C# `event`로 알립니다.** 알리는 쪽은 누가 듣는지 몰라도 됩니다. `UnityEvent`는 연결이 씬에 숨어 추적하기 어려워 쓰지 않습니다.

| 일어난 일 | 알리는 쪽 | 받는 쪽 ➔ 하는 일 | 이슈 |
| --- | --- | --- | --- |
| 체력 변경 | `PlayerHP` | 비네트 ➔ 짙어짐, `HPText` ➔ 숫자 갱신 | VR-06, 12 |
| 체력 0 | `PlayerHP` | `GameManager` ➔ 패배 | VR-06 |
| 적 생성 (생성된 적) | `WaveManager` | `WarningUI` ➔ 그 적의 이벤트 구독 | VR-11 |
| 드론 파괴 | `Drone` | `WaveManager` ➔ 남은 적 확인, `WarningUI` ➔ 경고 대상에서 제거 | VR-07, 11 |
| 충전용 적 처치 | `ChargeDrone` | `WaveManager` ➔ 남은 적 확인, `WarningUI` ➔ 경고 대상에서 제거 | VR-10, 11 |
| 모든 웨이브 완료 | `WaveManager` | `GameManager` ➔ 승리 | VR-07 |
| 쉬는 시간 시작 (다음 웨이브 번호) | `WaveManager` | `WaveText` ➔ "WAVE N" 표시 | VR-07 |
| 발사 예고 시작 | `Drone` | `WarningUI` ➔ 시야 밖이면 경고 대상으로 등록 | VR-11 |
| 방패 게이지 변경 | `Shield` | `ShieldGauge` ➔ 갱신 | VR-05, 12 |
| 불렛타임 상태 변경 (P1) | `BulletTime` | 오른손 표시 ➔ 갱신 | VR-08 |
| 게임 상태 변경 | `GameManager` | 패널 ➔ 표시 전환, `InputModeSwitcher` ➔ 입력 전환 | VR-13 |
| | | `BulletTime` ➔ 끄기, `Shield` ➔ 접기, `GripGun` ➔ 적 놓기 | VR-05, 08, 10, 31 |

- **플레이 종료 시 정리는 각 장비가 스스로 합니다.** 정리할 것이 늘어도 `GameManager`를 고치지 않습니다. 받는 순서에 의존하는 처리는 넣지 않습니다.
- `OnEnable`에서 구독하고 `OnDisable`에서 해제합니다.
- 방패 게이지 변경은 남은 비율(0~1)을 알립니다. 표시 쪽은 처음 켜질 때 `Shield.GaugeRatio`로 현재 값을 읽고, 이후에는 이벤트로 받습니다 (VR-05). `HPText`도 처음 켜질 때 `PlayerHP.CurrentHP`를 읽습니다 (VR-12).
- 듣는 쪽이 생길 때 이벤트를 만듭니다. VR-02의 권총에는 이벤트가 없습니다.
- **실행 중에 생성된 적의 이벤트는 `WaveManager`의 적 생성 이벤트로 받은 뒤 구독합니다.** 적이 파괴 · 처치되면 해제합니다. 프리팹에는 씬의 경고 UI를 연결할 수 없고, `WaveManager`가 UI를 알면 참조 방향(UI ➔ WaveManager)이 뒤집히기 때문입니다. `static event`는 씬을 다시 불러올 때 해제하지 않은 구독이 남을 수 있어 쓰지 않습니다 (VR-27).

## 7. 상태

동시에 참일 수 없고 순서대로 바뀌는 것만 `enum` + `switch`로 관리합니다.

| 대상 | 상태 |
| --- | --- |
| 게임 | 시작 전 ➔ 플레이 중 ➔ 승리 / 패배 ➔ (재시작) 플레이 중 |
| 일반 드론 | 이동 ➔ 발사 예고 ➔ 발사 ➔ 이동 |
| 충전용 적 | 이동(충전) ➔ 발사 ➔ 이동, 잡힘, 흡수, 던져짐. 전환은 `GameDesign/04_GameRuleDesign.md` 2.3 |
| 불렛타임 | 사용 가능 ➔ 발동 중 ➔ 쿨타임 |
| 체력 비네트 박동 | 꺼짐 ➔ (1칸) 진함 ↔ 옅음 ➔ (0칸) 꺼짐 |

- **플레이어 전체를 묶는 상태는 만들지 않습니다.** 방패, 사격, 불렛타임이 동시에 가능해 조합마다 상태가 필요해집니다. 장비마다 자기 상태만 관리합니다.
- Play하면 "시작 전"으로 시작합니다. 재시작으로 씬을 다시 불러오면 바로 "플레이 중"으로 시작합니다. 재시작 여부는 씬을 다시 불러와도 남는 `static` 값으로 넘깁니다 (VR-13).
- 패널 사이 이동(시작 ➔ 안내 1 ➔ 안내 2)은 게임 상태가 아니라 패널 쪽에서 관리합니다. 모두 "시작 전" 안의 화면 전환입니다.

## 8. 디자인 패턴

문제가 먼저 있고, 그 문제보다 비용이 작을 때만 패턴을 씁니다.

| 패턴 | 판단 | 이유 |
| --- | --- | --- |
| 옵저버 (이벤트) | 사용 | 소식을 여러 곳에 전달 |
| 상태 머신 (`enum`) | 사용 | 있을 수 없는 상태 조합을 막음 |
| 데이터 분리 (ScriptableObject) | 사용 | 코드를 고치지 않고 수치 조정 |
| 오브젝트 풀 | VR-16에서 사용 | 총알과 적 탄환은 생성과 제거가 잦음 |
| 싱글톤 | 쓰지 않음 | 씬이 하나라 Inspector 연결로 충분 |
| 상태 패턴 (상태마다 클래스) | 쓰지 않음 | 상태가 3~4개라 파일만 늘어남. 보스는 VR-22에서 판단 |
| 무기 공통 인터페이스 | 쓰지 않음 | 쏘기와 잡기는 공통점이 적고, 오브젝트를 켜고 끄면 전환됨 |

- **드론은 풀링하지 않습니다.** 총알보다 생성이 드물고, 재사용할 때 초기화할 것이 많습니다. 웨이브를 시작할 때는 동시 등장 수만큼만 한꺼번에 만들고, 나머지는 시간차를 둡니다 (`GameDesign/04_GameRuleDesign.md` 1.2).
- **수치 파일은 기능별로 하나씩** 만듭니다. 변하지 않는 설정값만 두고, 현재 체력이나 남은 게이지는 컴포넌트가 가집니다.
- 수치 파일의 클래스 이름은 끝에 `SO`를 붙입니다. 예: `WeaponDataSO`

## 9. 입력

버튼 배치와 조작 규칙은 `GameDesign/06_InputControlDesign.md`를 따릅니다. 입력은 세 가지 일로 나눕니다.

| 일 | 담당 | 이유 |
| --- | --- | --- |
| 연결: 어떤 버튼이 어떤 동작인가 | `GameInput` (Input Actions 에셋) | 버튼을 바꿔도 코드를 고치지 않음 |
| 반응: 눌렀을 때 무엇을 하는가 | 각 장비 | 한 장비의 동작이 한 파일에 있고, 스스로 입력을 읽는 XRI Interactor와 방식이 같음 |
| 허용: 지금 받아도 되는가 | `InputModeSwitcher` | 장비마다 게임 상태를 확인하지 않아도 됨 |

```
GameInput (연결) ➔ HandGun, GripGun, Shield, BulletTime, WeaponSwitcher (반응)
        ▲
        └ InputModeSwitcher (허용) ⇠ GameManager의 상태 변경 이벤트
```

**`GameInput` 구성**

| Action Map | 동작 | 입력 | 추가 |
| --- | --- | --- | --- |
| `Combat` | `UseWeapon` | 오른손 트리거 | VR-02 |
| | `Shield` | 왼손 트리거 | VR-05 |
| | `BulletTime` | 왼손 X | VR-08 |
| | `SelectWeapon` | 오른손 스틱 | VR-10 |
| `Panel` | `Press` | 오른손 A | VR-13 |

- **양손 추적과 진동은 `XRI Default Input Actions`를 그대로 씁니다.** 추적은 거의 바뀌지 않고 항상 켜져 있지만, 게임 조작은 이슈마다 늘고 상태에 따라 꺼지므로 파일을 나눕니다. 머리 추적은 Main Camera의 `Tracked Pose Driver`에 직접 저장되어 있습니다.
- **두 입력 에셋은 `Assets/Input/`에서 함께 관리합니다.** `XRI Default Input Actions`는 Starter Assets 샘플에서 옮긴 것이며 내용은 수정하지 않습니다. 샘플을 다시 가져오면 같은 에셋이 하나 더 생길 수 있으므로, `Assets/Input/`의 것을 계속 쓰는지 확인합니다.
- 에셋은 Unity의 Project 창에서만 옮깁니다. 파일 탐색기에서 옮겨 `.meta` 파일이 빠지면 연결이 끊어집니다.
- 게임이 쓰는 입력 에셋은 XR Origin의 `Input Action Manager`에 있는 `Action Assets` 목록에서 확인합니다.
- 스크립트는 `InputActionReference`로 동작을 연결합니다.
- `GameInput`은 XR Origin의 `Input Action Manager`에 등록합니다. 등록하지 않으면 입력이 켜지지 않습니다.
- `Input Action Manager`는 등록된 에셋의 모든 Action Map을 켭니다. VR-13에서는 그 뒤에 `InputModeSwitcher`가 `Combat`을 꺼야 합니다.
- `WeaponSwitcher`는 무기를 켜고 끄기만 하고 트리거 입력을 전달하지 않습니다. 권총과 그립건이 같은 `UseWeapon`을 쓰며, 꺼진 무기는 구독을 해제합니다.
- 무기 전환 뒤에는 트리거를 다시 눌러야 작동합니다 (VR-10 확인). 권총은 `Button` 타입의 `performed`가 누르는 순간에만 불리고, 그립건은 Near-Far Interactor의 `Select Action Trigger`를 `State Change`로 둡니다.
- 그립건의 잡기 입력은 Near-Far Interactor의 `Select Input`에 `UseWeapon`을 연결합니다. 잡은 적을 스틱으로 움직이지 않도록 `Interaction Attach Controller`의 `Use Manipulation Input`을 끕니다.

## 10. 공통 기술 기준

### 시간

| 대상 | 시계 |
| --- | --- |
| 이동, 연사 간격, 총알 유지 시간, 발사 예고, 드론 발사 간격, 방패 게이지 소모, 충전용 적 충전, 적 등장 시간차, 쉬는 시간 | `Time.time`, `Time.deltaTime` (불렛타임에 함께 느려짐) |
| 불렛타임 지속 시간, 쿨타임 | `Time.unscaledDeltaTime` |

- `Time.timeScale`은 `BulletTime`만 바꿉니다.
- 감속할 때 `Time.fixedDeltaTime`에도 같은 배율을 곱합니다. 그대로 두면 실제 1초당 물리 계산 횟수가 줄어 움직임이 끊겨 보일 수 있습니다.

### 투사체

- Rigidbody로 움직이고 연속 충돌 감지를 씁니다. 초속 20m 총알은 물리 계산 한 번에 0.4m를 이동해, 기본 감지 방식(Discrete)으로는 물체를 통과할 수 있습니다. 감지 옵션은 VR-02에서 정합니다.
- VR-16 전까지는 `Instantiate`와 `Destroy`를 씁니다.

### Layer (VR-03부터)

부딪히지 않아야 할 대상은 Layer로 거르고, 맞은 뒤의 처리만 코드로 합니다.

| | Enemy | Shield | PlayerBody |
| --- | --- | --- | --- |
| PlayerBullet | 충돌 | - | - |
| EnemyProjectile | - | 충돌 | 충돌 |
| ChargeProjectile | - | 통과 | 충돌 |
| Enemy | 충돌 | - | - |

- 충전용 적도 Enemy 레이어입니다. 총알은 충전용 적에 맞으면 제거되지만 피해는 없습니다 (VR-09).
- Enemy끼리 충돌을 켭니다. 피해는 던져진 충전용 적이 닿았을 때만 코드로 처리합니다 (VR-28).
- 던져진 충전용 적만 kinematic을 끄고 물리로 날아갑니다. 놓을 때 XRI가 kinematic으로 되돌린 직후(`selectExited`) 끄면 Throw On Detach의 속도가 들어갑니다. Collision Detection은 Discrete (VR-28 확인).
- Enemy와 Shield · PlayerBody는 충돌하지 않게 둡니다. 끌어오는 충전용 적이 몸을 감싼 방패 판정에 막히지 않게 하기 위해서입니다 (VR-10 확인).
- 잡기 대상은 Physics Layer와 별개인 Interaction Layer로 거릅니다. 충전용 적의 `XR Grab Interactable`과 그립건의 Near-Far Interactor만 `ChargeDrone` Interaction Layer를 씁니다 (VR-10).

### 진동

- 각 장비가 해당 손의 `HapticImpulsePlayer`에 직접 요청합니다. Inspector로 연결합니다.
- 세기와 시간은 각 기능의 수치 파일에 둡니다. 예외: `WeaponSwitcher`는 수치가 적어 직렬화 필드로 둡니다.
- XRI 샘플 프리팹의 `Simple Haptic Feedback`은 끕니다. 진동을 한 곳에서 관리하기 위해서입니다.

## 근거

- [Time.timeScale](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/timescale)
- [Discrete collision detection](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collision-detection/discrete)
- [Layer-based collision detection](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collision-detection/layer-based-collision)
- XRI 3.3.2 패키지 매뉴얼: Haptic Impulse Player, Near-Far Interactor, Input Readers
- Input System 1.18.0 패키지 매뉴얼: Action Assets, Responding to Actions
