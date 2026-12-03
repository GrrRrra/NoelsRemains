# Noel's Remains 작업 체크포인트 (CHECKPOINT)

> 이 문서는 AI 및 개발자가 프로젝트의 **분기, 합의, 변경 이력, 검증 결과, 미확인 이슈**를 추적하기 위한 레거시 히스토리 문서다.  
> **규칙**: 최신 항목을 항상 **최상단**에 추가하며, 과거 기록을 삭제·변조하지 않는다. 코드·씬·Git에서 직접 확인된 사실만 기록하고, 확인되지 않은 사항이나 판단이 필요한 이슈는 임의로 결정하지 않고 `USER-PENDING`으로 남긴다.

---

#### 2026-12-01 게임 제작·법률·Steam 출시/유지보수 상시 규약(`GAME_DEV_RULES.md`) 도입 및 `AGENTS.md` 연동

- **요청 / 출처**: 현재 대화 사용자 요청 (법률·규제, Steam 출시 및 출시 후 업데이트·유지보수, 게임 디자인 핵심 법칙, UI/UX·접근성 규약, 개발·아키텍처·프로덕션 규약을 단일 MD 문서로 정리하고 `NoelsRemains` 제작 rules에 상시 반영되도록 구성). 기준 커밋 `c560fca` (`레거시 문서 규정`).
- **변경 내용**:
  - `GAME_DEV_RULES.md` 신규 생성:
    - 1절: 법률·규제(GRAC 등급분류, 폰트/에셋/오픈소스/엔진 라이선스, 상표권 및 적십자 표장 금지, 개인정보처리방침/ToS, 확률형 아이템 규제).
    - 2절: Steam 출시 규약(AI Disclosure, 상점 정직성, PC 디스플레이/Alt+Tab/Overlay, Steam Cloud/Input/도전과제) 및 출시 후 유지보수 규약(SemVer, `saveVersion` 세이브 하위 호환·Atomic Write, `beta`→`default` 브랜치 배포, 로그/핫픽스, 현지화 구조).
    - 3절: 게임 디자인 핵심 법칙(코어 루프, 3C, 게임 필/주스, 플로우·기승전결, 어포던스/시그니파이어, 리스크·리턴, Show Don't Tell).
    - 4절: UI/UX 및 접근성 규약(피츠/힉의 법칙, 16:9·16:10 Steam Deck·21:9 대응, 입력 장치 전환, 색각 이상·볼륨 분리·키 리바인딩·화면 흔들림 끄기).
    - 5절: Unity 6 개발·아키텍처·프로덕션 규약(YAGNI/버티컬 슬라이스, 데이터·로직 분리, SRP/이벤트 디커플링, 프레임 독립성, 오브젝트 풀링/GC 방지, `Assets/_Project/` 폴더·프리팹·Git LFS·네이밍).
    - 6절: 단계별 상시 자가 점검표(기능 구현 / 에셋·UI / Steam 배포).
  - `AGENTS.md` 수정: 2절(문서 역할과 우선순위) 및 3절(작업 시작 절차)에 `GAME_DEV_RULES.md`를 정식 등록해 모든 제작 작업에서 상시 참조·반영되도록 연결.
  - C# 스크립트(`Assets/_Project/Scripts/`, `Assets/_Project/Editor/`), 씬(`PrototypeArena.unity`), `ProjectSettings/`, `HANDOFF.md`는 변경 없음.
- **검증 결과**:
  - `git status --short --branch`, `git log -n 1 --oneline` (`c560fca`) 및 기존 `AGENTS.md`, `CHECKPOINT.md`, `CHECKLIST.md` 직접 열람 대조 완료.
  - C# 컴파일 / Unity 에디터 실행: `미실행 — 문서(MD) 추가 및 규칙 연동 작업으로 코드·씬 변경 없음`.
- **미확인 / 보류 이슈 (`USER-PENDING`)**:
  - `GAME_DEV_RULES.md`의 세부 기준(특히 Steam 출시 타겟 기능 범위: Steam Deck/컨트롤러 지원, 현지화 언어 범위, 유료 DLC/수익화 여부, 한국 GRAC 심의 진행 시점)이 사용자 계획과 일치하는지 확인 필요.

---

#### 2026-12-01 레거시 문서 체계(`AGENTS.md`, `CHECKPOINT.md`, `CHECKLIST.md`) 도입

- **요청 / 출처**: 현재 대화 사용자 요청 (`METIS_ANAN`의 체크포인트·체크리스트·에이전트 메모리 운영 방식을 참고해 `NoelsRemains`에 사실 기반 레거시 히스토리 문서 체계 도입, 허위 기록 금지 및 이슈 임의 처리 금지 원칙 명시). 기준 커밋 `0d95296` (`docs: add development handoff document`).
- **변경 내용**:
  - `AGENTS.md` 신규 생성: 사실 우선(Fact-Only), 문제 이슈 임의 처리 금지, 레거시 히스토리 보존, 작업 시작/종료 시 `CHECKPOINT.md`·`CHECKLIST.md` 갱신 규약 정의.
  - `CHECKPOINT.md` 신규 생성: Git 이력(`4a0e1fb`~`0d95296`)과 실제 소스 파일 6종·`ProjectSettings`를 대조해 초기 기준선 체크포인트 기록.
  - `CHECKLIST.md` 신규 생성: 현재 기준선 사실(`[x]`)과 사용자 확인 대기(`[ ]`, `USER-PENDING`) 분리 체크리스트 구축.
  - C# 스크립트(`Assets/_Project/Scripts/`, `Assets/_Project/Editor/`), 씬(`PrototypeArena.unity`), `ProjectSettings/`, `HANDOFF.md`는 변경 없음.
- **검증 결과**:
  - `git log --stat --reverse`로 전체 커밋 5건(`4a0e1fb`, `0093982`, `53b0a68`, `0e021b8`, `0d95296`) 및 파일 변경 이력 확인 완료.
  - `Assets/_Project/` 내 실제 스크립트 6개(`PlayerMovement.cs`, `PlayerAim.cs`, `PlayerHealth.cs`, `EnemyChaser.cs`, `EnemyContactDamage.cs`, `SetupPrototypeArena.cs`), `ProjectSettings/ProjectVersion.txt`, `ProjectSettings/EditorBuildSettings.asset`, `HANDOFF.md` 원문 직접 열람 대조 완료.
  - C# 컴파일 / Unity 에디터 실행: `미실행 — 문서 파일만 추가한 작업으로 코드·씬 변경 없음`.
- **미확인 / 보류 이슈 (`USER-PENDING`)**:
  - 도입된 `AGENTS.md` / `CHECKPOINT.md` / `CHECKLIST.md` 형식과 운영 규칙이 사용자 의도에 맞는지 확인 필요.
  - (코드 관찰 메모 — 임의 수정 안 함) `Assets/_Project/Scripts/Player/PlayerAim.cs` 17~32행에서 `Mouse.current`와 `mainCamera`는 null 체크가 있으나 `aimPivot`은 인스펙터 미연결 시 null 가드가 없음. 수정 여부는 사용자 판단 전까지 보류.

---

#### 2026-10-05 프로토타입 전투 뼈대 구축 및 초기 인수인계 기준선 (`0e021b8`, `0d95296`)

- **요청 / 출처**: Git 커밋 이력 기반 기준선 복원 (`4a0e1fb` → `0093982` → `53b0a68` → `0e021b8` → `0d95296`).
- **변경 내용** (실제 저장소 파일 대조 확인):
  - **엔진 / 빌드 설정**:
    - `ProjectSettings/ProjectVersion.txt`: Unity `6000.0.84f1 (78ab6fc243d5)`.
    - `ProjectSettings/EditorBuildSettings.asset`: `Assets/_Project/Scenes/PrototypeArena.unity` (enabled: 1), `Assets/Scenes/SampleScene.unity` (enabled: 1).
  - **플레이어 스크립트** (`Assets/_Project/Scripts/Player/`):
    - `PlayerMovement.cs`: `[RequireComponent(typeof(Rigidbody2D))]`, `moveSpeed = 5f`, Unity Input System(`Keyboard.current`) WASD/방향키 입력, `FixedUpdate`에서 `rb.linearVelocity = moveInput * moveSpeed`.
    - `PlayerAim.cs`: `aimPivot`, `Mouse.current.position`, `Camera.main.ScreenToWorldPoint`, `Mathf.Atan2` 기반 Z축 회전.
    - `PlayerHealth.cs`: `maxHealth = 5`, `TakeDamage(int)` 시 체력 차감 및 `Debug.Log`, `currentHealth <= 0` 시 `Die()` 호출로 `Noelle died.` 출력 후 현재 활성 씬 재로드(`SceneManager.LoadScene`).
  - **적 스크립트** (`Assets/_Project/Scripts/Enemies/`):
    - `EnemyChaser.cs`: `[RequireComponent(typeof(Rigidbody2D))]`, `target`, `moveSpeed = 2.5f`, `stopDistance = 0.6f`, `FixedUpdate`에서 타겟 방향 추적 및 `stopDistance` 이내 정지.
    - `EnemyContactDamage.cs`: `damage = 1`, `damageCooldown = 1f`, `OnCollisionStay2D`에서 `"Player"` 태그 확인 후 쿨다운 주기로 `PlayerHealth.TakeDamage` 호출.
  - **에디터 자동화 및 씬**:
    - `Assets/_Project/Editor/SetupPrototypeArena.cs`: 메뉴 `Tools/Setup Prototype Arena`로 `PrototypeArena.unity`의 `Player`·`AimPivot`·`AimIndicator`·`Arena`(4면 벽)·`Enemy` 및 Build Settings 구성.
    - `Assets/_Project/Scenes/PrototypeArena.unity`: 프로토타입 전투 씬.
  - **초기 문서**:
    - `HANDOFF.md` (`0d95296`): v0.1.0 초기 인수인계 문서 보존.
- **검증 결과**:
  - 본 세션(2026-12-01)에서는 Git 이력 및 소스 파일 원문 정적 대조만 수행함.
  - Unity 에디터 런타임 / `dotnet build` 재검증: `미실행 — 과거 커밋 기준선 정리 작업`. (`HANDOFF.md` 6절에 과거 커밋 시점 검증 기록이 남아 있으나 본 세션에서 재실행하지 않았음.)
- **미확인 / 보류 이슈 (`USER-PENDING`)**:
  - `HANDOFF.md` 7절에 기재된 후속 개발 단계(근접 공격 `PlayerAttack`, 적 체력 `EnemyHealth`, 넉백, 체력 HUD UI)는 모두 미구현 상태이며, 착수 여부와 순서·스펙은 사용자 요청 시 확정.
