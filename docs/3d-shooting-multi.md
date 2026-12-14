# 3DShooting_Multi | Unity 3D TPS 프로젝트

[포트폴리오 홈](../README.md) · [게임 및 애플리케이션](game-and-applications.md)

Unity 기반 3인칭 슈팅(TPS) 게임플레이와 멀티플레이 확장을 위한 실습 프로젝트입니다. 입력, 이동, 카메라, 전투, AI, UI, 차량 및 컷신을 분리된 컴포넌트로 구성합니다.

## 1. 개발 환경

원본 main 브랜치의 ProjectVersion.txt 및 Packages/manifest.json 기준입니다.

| 기술 | 프로젝트 버전 | 활용 |
| --- | --- | --- |
| Unity | 6000.3.6f1 (Unity 6.3 LTS) | 게임 엔진 |
| C# | Unity 스크립팅 | 컴포넌트 및 시스템 구현 |
| URP | 17.3.0 | 렌더링 및 피격 데칼 |
| Input System | 1.18.0 | 입력 및 액션 관리 |
| Cinemachine | 3.1.6 | 추적 카메라 관리 |
| AI Navigation | 2.0.9 | AI 이동 기반 패키지 |
| Unity Behavior | 1.0.15 | AI Behavior Graph |
| Timeline | 1.8.10 | 컷신 |
| uGUI | 2.0.0 | 게임 UI |

위 버전은 원본의 고정 버전이며 최신 출시 버전을 의미하지 않습니다.

## 2. 핵심 시스템

| 시스템 | 확인된 구현 및 기술 |
| --- | --- |
| 캐릭터 입력 | InputActionProperty, 이동 벡터, 데드존, 점프·공격 입력 소비, 달리기·구르기·대시 상태 |
| 캐릭터 이동 | CharacterController 기반 카메라 상대 이동, 방향 회전, 점프·중력 및 지면 검사, 락 상태 처리 |
| 카메라 | Cinemachine 추적 대상 변경, 별도 TPS 카메라의 회전·줌 및 SphereCast 충돌 보정 |
| 슈팅 | Raycast 기반 가상 공격 판정, 공격 쿨다운, 애니메이션과 발사 타이밍 연계, 총구·피격 효과와 데칼 |
| 캐릭터 스탯 | HP·탄약·이동/공격 관련 데이터 및 체력 변경·사망 UnityEvent |
| AI | Behavior Graph 기반 순찰·추격·공격·복귀·피격·사망 단계의 에셋, Blackboard 동기화 및 커스텀 Action |
| UI | 체력 게이지, 월드 공간 캐릭터 UI, 화면 공간 타깃 UI, Billboard 관련 컴포넌트 |
| 차량 | Input System을 통한 차량 이동·회전, 접근 상호작용 및 탑승/하차 시 조작 전환 |
| 컷신 | PlayableDirector 종료 이벤트를 통한 게임플레이 Animator 복구 |
| 네트워크 | NetworkLauncher 및 NetworkManager 초기 골격, Launcher/Loading/Multi 명칭의 씬 |

## 3. 캐릭터 아키텍처

다음은 원본 클래스의 역할을 요약한 개념도입니다. 전체 호출 관계나 씬 연결을 보증하지 않습니다.

```mermaid
flowchart TD
    I["CharacterInputController"] --> M["TPS_MoveController"]
    I --> A["TPS_AttackController"]
    C["CharacterCoordinator"] --- I
    C --- M
    C --- A
    C --- S["CharacterStats"]
    C --- AN["CharacterAnimationController"]
    A --> AN
    AN --> R["Animation Relay / StateMachineBehaviour"]
    R --> A
    A --> H["가상 피격 판정"]
    H --> S
    S --> U["체력 변경 / 사망 이벤트"]
    U --> UI["UI 및 캐릭터 상태 처리"]
```

CharacterCoordinator는 Inspector 참조와 컴포넌트 탐색을 통해 입력, 이동, 공격, 스탯, 애니메이션, 월드 UI를 연결합니다. 사망 이벤트 발생 시 입력/이동/공격 컴포넌트 비활성화, 사망 애니메이션 및 UI 숨김을 처리합니다.

## 4. 대표 클래스

| 클래스 | 책임 |
| --- | --- |
| CharacterCoordinator | 캐릭터 구성 요소 연결 및 사망 처리 |
| CharacterInputController | Input System 입력 수집과 단발 입력 소비 |
| TPS_MoveController_V5 | 카메라 기준 이동 및 회전, 점프·중력 처리 |
| TPS_AttackController_Bullet_V5 | 공격 상태, 쿨다운, 애니메이션 연동, 가상 Hitscan 및 효과 처리 |
| CharacterStats | HP·탄약 관리 및 상태 변경 이벤트 |
| CameraManager / CameraTPSFollow | 추적 대상 변경 및 TPS 카메라 보정 |
| ShotAction / CharacterStatsToBlackboardSync | Behavior Graph 커스텀 동작 및 상태 연계 |
| FireAtFrame_SMB / FireAtTime_SMB / AttackAnimationRelay | 애니메이션 기반 발사 시점 연계 관련 구성 |
| CharacterHP_UI / ScreenSpaceTarget_UI | 체력 표시 및 화면 공간 타깃 표시 |
| CarController_V3 / VehicleEnterKeyController | 차량 조작과 탑승·하차 |
| CutsceneEndPlayerRestore | 컷신 종료 후 Animator 복구 |

V1~V5 형태의 여러 구현이 함께 존재합니다. 위 표의 V5는 분석한 소스 버전이며 실제 모든 씬에서 사용 중인지까지 검증한 것은 아닙니다.

## 5. AI 및 씬 구성

Behavior 에셋 이름에서 순찰, 추격, 공격, 복귀, 피격, 사망까지 단계적으로 확장한 그래프 구성을 확인했습니다. ShotAction의 공격 호출과 Blackboard 관련 스크립트도 존재합니다. 실제 그래프 실행, NavMesh 베이크 및 AI 동작은 Editor 테스트가 필요합니다.

원본 씬 목록에는 PrototypeMap_Shooting, ItHappy, ItHappy_CutScene, ItHappy_CutScene_Car, ItHappy_CutScene_Car_Multi, LauncherScene, LoadingScene이 포함됩니다. 씬 이름은 존재를 확인한 것이며 각 씬의 완성 상태나 시작 순서를 확정하지 않습니다.

## 6. 멀티플레이 개발 상태

**네트워크 확장을 위한 초기 구조가 존재하지만, 실제 멀티플레이 구현 완료는 확인되지 않았습니다.**

- NetworkLauncher: 게임 버전 필드 보유.
- NetworkManager: Start/Update 초기 골격.
- 멀티플레이 관련 명칭의 씬 및 Unity Multiplayer Center 패키지 존재.
- 현재 검토한 main의 코드 및 패키지 구성에서 Photon PUN/Fusion 연결, 룸 생성·참가, 플레이어 스폰·동기화 구현은 확인되지 않았습니다.

향후 확장 과제로 세션 연결, 소유권 및 입력 권한, 플레이어 생성, 상태/애니메이션 동기화, 연결 해제 처리와 다중 클라이언트 통합 검증을 분리하여 다룰 수 있습니다.

## 7. 검증 및 공개 범위

원본 Private 저장소의 main 파일 구조, 패키지 선언 및 대표 C# 스크립트를 검토해 작성한 기술 요약입니다. 빌드, Play Mode, 실제 멀티플레이 연결 및 성능 검증은 실행하지 않았습니다. 원본 소스 전체, 외부 에셋, 인증정보 및 내부 환경 설정은 게시하지 않습니다.

검토일: 2026-12-14
