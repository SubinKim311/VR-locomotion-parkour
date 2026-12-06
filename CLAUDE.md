# CLAUDE.md

TU Darmstadt IARVR (WS 2026/27) Lab 01 파쿠르 챌린지 프로젝트입니다. 컨셉은 "Drum Your Way"로, 드럼을 쳐서 이동하고 같은 스틱으로 물체를 조작합니다.
사용자는 VR/Unity 입문자입니다. 설명은 한국어로, 쉽게 해주세요.

## 설계 문서
설계의 기준은 아래 문서입니다. 설계가 바뀌면 이 문서를 먼저 고칩니다.

@docs/design.md

## 과제 규칙 (반드시 지킬 것)
- `Assets/Scripts/ParkourCounter.cs`는 **절대 수정하지 않는다.**
- 플레이어 충돌체(OVRCameraRigInteraction의 CapsuleCollider)는 **그대로 둔다.**
- 코인 자동 수집 기능을 만들지 않는다. 코인은 플레이어가 직접 닿아야 먹힌다.
- 플레이어는 현실에서 제자리에 있는다 (앉아서 플레이).

## 환경
- Unity **6000.3.26f1**, Android 빌드 타깃
- Meta XR SDK 78.0.0, Oculus XR Plugin 4.5.2, 입력은 `OVRInput`
- 헤드셋: **Meta Quest 3S** (눈 추적 없음, Touch Plus 컨트롤러)
- 에디터: VS Code + Unity 확장 (Visual Studio 없음)
- 메인 씬: `Assets/Scenes/ParkourChallenge.unity`

## 주요 파일
- `Assets/Scripts/LocomotionTechnique.cs`: 이동 방식. 코인, 배너, 노란 원 트리거 처리도 여기 있음
- `Assets/Scripts/MyGrab.cs`: 기존 물체 잡기 (그립으로 잡기, start/done 패널 터치)
- `Assets/Scripts/SelectionTaskMeasure.cs`: 조작 과제 생성과 시간, 오차 측정
- `Assets/Scripts/DataRecording.cs`: 과제 기록 (메모리에만 저장, 파일 저장 없음)
- `Assets/Prefabs/ObjectT.prefab`, `TargetT.prefab`: T자 모양 조작 물체와 목표

## Git
- 작업은 로컬 `dev` 브랜치에서 한다. `main`은 원본 템플릿이다.
- **origin(코스 저장소)에는 절대 push하지 않는다.**
- 커밋은 사용자가 요청할 때만 한다.
- Unity Version Control 모드는 "Visible Meta Files"를 유지한다. `com.unity.collab-proxy` 패키지는 일부러 제거했으니 다시 추가하지 않는다.

## 작업 방식
- 아이디어 논의 중에는 구현을 먼저 제안하지 않는다. 사용자가 시작하자고 할 때 구현한다.
- 구현은 작은 단계로 나누고, 단계마다 Unity에서 확인할 방법을 알려준다.
- Hugo 문서 사이트가 유일한 평가물이다. 중요한 프롬프트, 실패한 시도, 단계별 소요 시간을 기록할 수 있도록 단계가 끝날 때마다 짧게 요약해준다.
