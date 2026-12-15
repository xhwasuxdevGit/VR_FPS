# 에셋 계획

- 작성일: 2026-12-10
- 상태: 에셋 확정. 배경음은 P1(VR-30)에서 선정
- 이 문서의 목록과 개수 안에서만 에셋을 사용합니다. 새 에셋이 필요하면 상한 안에서 바꿉니다.

## 1. 선정 기준

- **톤:** 무기, 적, 구조물은 Quaternius의 Sci-Fi 킷 2종으로 통일합니다. 단순한 로우폴리 툰은 VR에서 몰입감이 떨어진다고 판단해 쓰지 않습니다.
- **이펙트:** 파티클 제작은 학습 목표가 아니므로, 완성된 이미지를 재생하는 방식으로 씁니다.

## 2. 사용할 에셋 팩

| 에셋 팩 | 용도 | 무료 범위 |
| --- | --- | --- |
| [Sci-Fi Essentials Kit](https://quaternius.com/packs/scifiessentialskit.html) | 무기, 적, 소품 | Standard 39개 (전체 60개 이상) |
| [Modular Sci-Fi Megakit](https://quaternius.com/packs/modularscifimegakit.html) | 구조물 | Standard 190개 (전체 270개 이상) |
| [Skybox Series Free](https://assetstore.unity.com/packages/2d/textures-materials/sky/skybox-series-free-103633) | 전투 배경 | 274.9MB 중 1종만 임포트 |
| [Smoke Particles](https://kenney.nl/assets/smoke-particles) | 이펙트 | 70개 전체 |
| [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds) | 효과음 | 70개 전체 |
| [Digital Audio](https://kenney.nl/assets/digital-audio) | 효과음 | 60개 전체 |
| [NEXON Football Gothic](http://levelup.nexon.com/font/index.aspx?page=4) | 패널 글꼴 | Bold 1종만 임포트 |

- 개수는 2026-12-10에 배포 페이지에서 확인한 값입니다.
- 제작자와 라이선스는 저장소 최상위의 `CREDITS.md`에서 관리합니다.
- Quaternius 킷은 무료인 Standard만 사용합니다. URP용으로 설정된 Unity 프로젝트는 유료 Source에만 있으므로, 머티리얼은 직접 점검합니다.
- Skybox Series Free는 원본 재배포가 제한되므로 `Assets/Imports/`에 두고 커밋하지 않습니다. 다른 PC에서는 다시 받습니다.

## 3. 종류별 사용 방법과 상한

| 구분 | 항목 | 방법 | 상한 |
| --- | --- | --- | --- |
| 모델 | 권총, 그립건 | Sci-Fi Essentials Kit | 2 |
| | 일반 드론, 충전용 적 | Sci-Fi Essentials Kit | 2 |
| | 방패 | `WallWindow_Straight` 틀 + 기본 도형과 파란 반투명 발광 머티리얼 | 1 |
| | 총알, 적 탄환, 대형 투사체 | 기본 도형 + 발광 머티리얼 | 3 |
| | 구조물 | Modular Sci-Fi Megakit, Sci-Fi Essentials Kit 소품 | 6 |
| 배경 | 스카이박스 | Skybox Series Free | 1 |
| 이펙트 | 드론 파괴, 방어, 던지기 폭발 | Smoke Particles | 3 |
| 효과음 | 비행음, 예고음, 적 발사음, 충전용 적 차지음, 폭발음, 권총 발사음, 방패 유지음, 방어음, 흡수음, 피격음 | Sci-fi Sounds, Digital Audio | 10 |
| 배경음 | 플레이 중 배경음 | P1(VR-30)에서 선정 | 1 |
| 글꼴 | 패널 문구 | NEXON Football Gothic | 1 |

- 적이 나오는 정면 120°는 스카이박스로 비워 두고, 그 밖의 영역은 벽과 같은 구조물을 두어 공간감을 만듭니다. 세부 배치와 크기는 VR-14에서 조정합니다.
- 구조물의 상한은 서로 다른 조각의 종류 수입니다. 같은 조각은 여러 번 배치할 수 있습니다.
- 알맞은 모델이 없으면 기본 도형으로 대신합니다.
- 손 모델은 표시하지 않습니다. 양손에 항상 장비를 들고 있고, 손가락 리깅은 제외 항목입니다.

## 4. 확인할 것

- [x] Standard에 권총과 그립건으로 쓸 총 2종이 있는지
- [x] Standard에 적 2종이 있는지, 떠다니는 적으로 써도 어색하지 않은지
- [x] Smoke Particles의 이미지에 원하는 색이 들어 있는지
- [x] 효과음 10개가 모두 있는지 (Sci-fi Sounds, Digital Audio)
- [x] URP에서 머티리얼이 정상으로 보이는지

## 5. 선정 결과

임포트하면서 파일 이름을 적습니다.

| 항목 | 파일 | 비고 |
| --- | --- | --- |
| 권총 | `Gun_Rifle` | 권총과 리볼버 모델이 구분되지 않아 라이플 모델 사용. 무기 이름과 발사 규칙은 그대로. Scale 0.5 |
| 그립건 | `Gun_Revolver` | Scale 0.6 |
| 일반 드론 | `Enemy_EyeDrone` | Scale 1 |
| 충전용 적 | `Enemy_QuadShell` | `QuadShell_Legs` 비활성화. Scale 1 |
| 방패 | `WallWindow_Straight` | 구조물 조각을 다시 씀. Scale 0.1 |
| 구조물 | `Platform_Metal`, `Platform_Window_Wide`, `WallWindow_Straight`, `WallAstra_Corner_Square_Inner`, `Prop_Light_Wide`, `Prop_Crate` | 바닥, 천장, 벽, 벽 모서리, 조명, 상자 |
| 스카이박스 | `UnearthlyRed` | 머티리얼과 `UnearthlyRed4k.hdr`이 함께 있어야 함 |
| 이펙트 | `Explosion`, `Flash`, `Black smoke` 폴더의 이미지 | 드론 파괴와 던지기 폭발은 `Explosion`, 방어는 `Flash`, 폭발 뒤 연기는 `Black smoke`. 크기와 시간은 VR-15에서 조정 |
| 효과음 | 아래 표 참고 | `Assets/Imports/SFX/`. 음량과 Pitch는 VR-15에서 조정 |
| 글꼴 | `NEXONFootballGothic-Bold.otf` | `Assets/Imports/Fonts/`. TMP Dynamic Font Asset(Atlas 1024, Multi Atlas)으로 사용. `Assets/Imports/`는 커밋하지 않으므로, 다른 PC에서는 Font Asset을 다시 만들어 패널 텍스트에 연결 |

### 효과음

| 용도 | 파일 | 원본 |
| --- | --- | --- |
| 비행음 | `Enemy/Drone_Flying` | Sci-fi Sounds `spaceEngine_003` |
| 예고음 | `Enemy/FireAlert` | Digital Audio `zap1` |
| 적 발사음 | `Enemy/Fire` | Sci-fi Sounds `laserLarge_000` |
| 충전용 적 차지음 | `Enemy/GripDrone_Charge` | Sci-fi Sounds `engineCircular_002` |
| 폭발음 | `Enemy/Destroyed` | Sci-fi Sounds `explosionCrunch_000` |
| 권총 발사음 | `Player/HandGun_Fire` | Sci-fi Sounds `laserSmall_000` |
| 방패 유지음 | `Player/Barrier_Active` | Sci-fi Sounds `spaceEngine_002` |
| 방어음 | `Player/Barrier_Block` | Digital Audio `zap2` |
| 흡수음 | `Player/Barrier_Charge` | Sci-fi Sounds `spaceEngine_000` |
| 피격음 | `Player/Hit` | Digital Audio `laser1` |
