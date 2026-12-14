# AI 개발 도구 및 Unity 패키지

[포트폴리오 홈](../README.md)

## Unity-Codex-Harness (Private)

Unity 프로젝트의 개발 규칙과 검증 흐름을 자동화하는 공통 Harness. 확인한 원본 README 기준 V2.1.8 Core Only 설계입니다.

- 공통 규칙과 프로젝트별 규칙 분리
- 정적 검증 및 아키텍처 검사 → Unity 컴파일/Console → 필요한 테스트와 빌드
- 로컬 및 CI 회귀 검증, 이력 기록, 안전한 Git 전달
- 중앙 템플릿 배포 시 변경 파일 충돌 보호
- Codex 전용 Hook/Plugin 의존성을 제거한 핵심 검증 중심 구조

```text
요청 확인 → 규칙 확인 → 구현 → 정적 검사
                               ↓
                       필요 시 Unity 검증
                               ↓
                       결과 및 이력 기록
```

## Unity-Codex-TemplateMD (Private)

Unity/Codex 공통 개발 규칙과 개발 환경 관리 자료를 분리한 기술 저장소. AGENTS.md 기반 작업 진입, C# 및 에셋 규칙, Git/History/Build 정책, Codex·Unity CLI 환경 점검 및 갱신 도구를 포함합니다. 실제 도구 버전과 PC별 설정은 변경될 수 있습니다.

## Unity-Codex-Guide (Public)

[원본 HTML 가이드](https://github.com/WySong11/Unity-Codex-Guide/blob/main/index.html)

Unity 프로젝트에 규칙 템플릿을 배치하는 절차, 파일별 역할, 작업 순서와 Git 변경 관리를 시각적으로 설명하는 안내서입니다.

## Unity-Package-Library (Private)

Unity 6용 GitHub 기반 패키지 관리 스타터. UPM 패키지와 .unitypackage 자료를 카탈로그로 관리하며 UI Toolkit 기반 Editor 설치 도구를 제공합니다. 패키지별 버전/태그, 매니페스트 및 GUID 보존 정책을 다룹니다. 외부 설치와 Unity 컴파일은 별도 검증이 필요합니다.

## UniversalBootstrapFlow (Private)

Unity 프로젝트에서 Bootstrap → Login → Lobby → Loading 흐름을 재사용하기 위한 UPM 패키지입니다.

| 모듈 | 역할 |
| --- | --- |
| Core | 영구 Runtime Root, Scene 전환 계약, 흐름 검증 |
| PhotonAuth | 인증 세션 및 로그인 계약 |
| Firebase | 선택형 인증 어댑터 |
| Fusion | 선택형 네트워크 Scene 전환 및 복구 계약 |

핵심 모듈과 선택형 SDK 의존성을 분리하여 프로젝트별 UI/Scene 디자인을 유지하는 구조입니다.

## StreamDownloader (Private)

Windows용 .NET 10/C# 14/WPF 애플리케이션. WebView2 탐색, 허가된 미디어의 분석 및 다운로드 큐, 취소·재시도·기록 관리, MP4/WebM 및 제한된 비보호 HLS/DASH VOD 저장을 다룹니다. 원본 README 기준 DRM, 실시간 스트림 및 일부 복합 스트림은 지원 범위 밖입니다. 공개용 원본이나 실행 파일은 제공하지 않습니다.

*이 문서는 원본 README의 설계·지원 범위를 요약한 것이며 현재 실행 결과를 독립 검증한 것은 아닙니다.*
