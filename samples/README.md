# 공개용 소스 코드 예제

[포트폴리오 홈](../README.md)

원본 비공개 실습 코드의 핵심 개념을 발췌하여 독립 예제로 재작성했습니다. 원본 파일 전체나 프로젝트의 인증정보, 에셋을 복제하지 않습니다.

| 예제 | 원본 주제 | 사용 방법 |
| --- | --- | --- |
| [NumberBaseball.cs](csharp/NumberBaseball.cs) | C_Class 숫자 야구 | 일반 C# 프로젝트에 추가하고 Compare를 호출합니다. |
| [GroundSensor2D.cs](unity/GroundSensor2D.cs) | Test2006_2D 지면 감지 | Unity 프로젝트에 스크립트를 추가하고 캐릭터 하단 Sensor 오브젝트에 연결합니다. |

## 확인할 사례

숫자 야구: Compare("123", "132") → (1, 2), Compare("123", "456") → (0, 0), Compare("123", "123") → (3, 0). 중복 숫자 또는 세 자리 숫자가 아닌 입력은 예외 처리합니다.

지면 감지: Ground 레이어를 만든 뒤 바닥 Collider2D에 지정합니다. Sensor의 Ground Layer에 해당 레이어만 설정하고 Raycast 또는 OverlapCircle을 선택합니다. Play Mode에서 캐릭터가 바닥에 접근하거나 떨어질 때 IsGrounded를 확인합니다. 자기 Collider는 Ground 레이어에서 제외하세요.

예제는 검토용 코드이며 이번 포트폴리오 개편 과정에서 C# 컴파일 및 Unity Play Mode 테스트를 실행하지 않았습니다.
