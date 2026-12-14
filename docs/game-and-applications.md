# 게임 및 애플리케이션

[포트폴리오 홈](../README.md)

## TennisDraw (Private)

Unity 6.3 LTS 기반 Android 세로형 테니스 복식 대진표 앱.

| 기능 | 기술 및 설계 |
| --- | --- |
| 참가자 관리 | CSV 읽기, 데이터 모델, 그룹 및 선수 선택 |
| 대진 생성 | 그룹별 복식 대진 구성 |
| 경기 기록 | 점수 입력, 개인 순위 계산 |
| 데이터 지속성 | JSON 저장 및 불러오기 |
| 모바일 UI | 세로형 화면, Safe Area, Android 공유 |
| 인증 | Firebase 연계 및 역할별 기능 접근 |

공개 문서에는 개인 참가자 데이터, 인증 설정 및 배포 파일을 포함하지 않습니다.

## LectureNetwork (Private)

Unity 네트워크 및 인증 교육용 프로젝트. Firebase Authentication, Realtime Database 및 Security Rules를 사용하며 Windows Editor/Player와 Android의 인증 방식 차이를 다룹니다. UI 상태와 인증/데이터 접근을 분리하고 역할별 접근 제어를 교육하는 사례입니다. 실제 계정과 운영 환경 정보는 제외합니다.

## 3DShooting_Multi (Private)

Unity 6.3 LTS (6000.3.6f1) 기반 3인칭 슈팅 게임플레이 프로젝트. CharacterCoordinator 기반 컴포넌트 분리, Input System 및 CharacterController 이동, Cinemachine 카메라, Raycast 기반 가상 전투, 애니메이션 연계, Unity Behavior AI, 체력 UI, 차량 탑승 및 컷신 복구를 다룹니다.

네트워크 관련 클래스는 초기 골격으로, 실제 멀티플레이 연결·상태 동기화 완료는 확인되지 않았습니다.

**[상세 기술 문서 및 아키텍처](3d-shooting-multi.md)**

## KeyOfSecret_PSY (Public)

[원본 저장소](https://github.com/WySong11/KeyOfSecret_PSY) · Unity 2022.3.62f3 / C#

2D 오브젝트 상호작용과 열쇠 수집, 문 잠금 해제 및 인벤토리 관련 코드가 있는 프로젝트입니다.

| 원본 소스 | 역할 |
| --- | --- |
| [KeyController](https://github.com/WySong11/KeyOfSecret_PSY/blob/main/Assets/Scripts/KeyController.cs) | 열쇠 표시·수집 및 아이템 등록 |
| [DoorController](https://github.com/WySong11/KeyOfSecret_PSY/blob/main/Assets/Scripts/DoorController.cs) | 문 잠금 상태 관리 |
| [Inventory](https://github.com/WySong11/KeyOfSecret_PSY/tree/main/Assets/Scripts/Inventory) | 인벤토리 데이터 및 UI 클래스 |
| [SampleScene](https://github.com/WySong11/KeyOfSecret_PSY/tree/main/Assets/Scenes) | 실습 장면 |

Unity Hub에서 원본 프로젝트를 열 때 기록된 Editor 버전을 확인하세요.

## Test2006_2D (Private)

2D 게임 실습 코드로 캐릭터, 충돌, 지면 감지, 벽돌/패들, 투사체, 효과·사운드 및 UI 관련 스크립트가 포함되어 있습니다. 지면 감지 개념을 분리한 공개용 예제: [GroundSensor2D.cs](../samples/unity/GroundSensor2D.cs).

## 기타 게임 및 시스템 실습

- LectureInventory: 인벤토리 학습용 Unity 프로젝트. Data, Save, Scripts, UI 및 Tests 폴더가 존재합니다.
- LectureSqlLite: SQLite 관련 실습 프로젝트. Data, Save, Scripts, UI 및 Tests 폴더가 존재합니다.
- 3DShooting: 3D 슈팅 관련 프로젝트.
- Test2D / Test2DRpg / Test3D / 3DCharacter: 캐릭터 및 2D/3D 실습.

마지막 그룹은 저장소 이름을 기준으로 분류했으며 모든 구현 및 테스트 상태를 확인한 것은 아닙니다.
