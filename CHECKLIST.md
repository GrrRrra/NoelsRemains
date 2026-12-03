# Noel's Remains 검증 및 설정 체크리스트 (CHECKLIST)

> 이 문서는 업데이트마다 **직접 확인된 사실(`[x]`)**과 **사용자 확인·결정 대기 항목(`[ ]`, `USER-PENDING`)**을 명확히 분리해 누적 기록한다.  
> **규칙**: 최신 항목을 **최상단**에 추가한다. AI는 사용자가 직접 확인했다고 명시하기 전에 `USER-PENDING` 항목을 `[x]`로 변경하지 않는다.

---

## 2026-12-01 게임 제작·Steam 출시/유지보수 규약 (`GAME_DEV_RULES.md`) 도입

- [x] 루트에 `GAME_DEV_RULES.md` 신규 생성 완료 (법률·저작권, Steam 출시 및 유지보수, 게임 디자인 법칙, UI/UX·접근성, Unity 6 개발·아키텍처 규약, 단계별 점검표 포함).
- [x] `AGENTS.md` 2절(문서 역할·우선순위)과 3절(작업 시작 절차)에 `GAME_DEV_RULES.md` 상시 참조 규칙 연동 완료.
- [x] 기존 C# 스크립트·씬·`ProjectSettings/`·`HANDOFF.md` 변경 없음 확인.
- [ ] (USER-PENDING) `GAME_DEV_RULES.md`의 법률·Steam 출시·디자인·UI/UX·개발 규약 내용 검토 및 프로젝트 방향과 다른 항목 보완 여부 확인.
- [ ] (USER-PENDING) 출시 세부 정책 확정(지원 언어, 컨트롤러/Steam Deck 필수 지원 여부, 한국 GRAC 심의 시점, AI 생성 에셋 사용 여부).

---

## 2026-12-01 레거시 문서 체계 도입 (`AGENTS.md`, `CHECKPOINT.md`, `CHECKLIST.md`)

- [x] 루트에 `AGENTS.md`, `CHECKPOINT.md`, `CHECKLIST.md` 생성 완료 (기존 `HANDOFF.md` 원문 보존).
- [x] 사실 우선(Fact-Only), 문제 이슈 임의 처리 금지, 레거시 히스토리 보존(Append-Only), `USER-PENDING` 분리 원칙을 `AGENTS.md`에 명시.
- [x] Git 커밋 5건(`4a0e1fb`~`0d95296`), `Assets/_Project/` 소스 6종, `ProjectSettings/ProjectVersion.txt`, `ProjectSettings/EditorBuildSettings.asset` 원문 대조 완료.
- [x] 기존 C# 스크립트·씬·`ProjectSettings/` 변경 없음 확인.
- [ ] (USER-PENDING) `AGENTS.md`, `CHECKPOINT.md`, `CHECKLIST.md`의 기록 형식·운영 규칙이 의도와 일치하는지 사용자 확인.
- [ ] (USER-PENDING) `PlayerAim.cs`의 `aimPivot == null` 가드 미존재 건을 추후 보강할지 여부 사용자 판단 (임의 수정 보류).

---

## 2026-10-05 프로토타입 전투 뼈대 기준선 (`0e021b8`, `0d95296`)

- [x] 엔진 버전 확인: `ProjectSettings/ProjectVersion.txt` = Unity `6000.0.84f1 (78ab6fc243d5)`.
- [x] Build Settings 씬 등록 확인: `Assets/_Project/Scenes/PrototypeArena.unity` (enabled: 1), `Assets/Scenes/SampleScene.unity` (enabled: 1).
- [x] 플레이어 스크립트 존재 및 구현 확인: `PlayerMovement.cs` (`moveSpeed = 5f`), `PlayerAim.cs` (`aimPivot` Z축 회전), `PlayerHealth.cs` (`maxHealth = 5`, 사망 시 현재 씬 재로드).
- [x] 적 스크립트 존재 및 구현 확인: `EnemyChaser.cs` (`moveSpeed = 2.5f`, `stopDistance = 0.6f`), `EnemyContactDamage.cs` (`damage = 1`, `damageCooldown = 1f`).
- [x] 에디터 씬 세팅 스크립트 존재 확인: `Assets/_Project/Editor/SetupPrototypeArena.cs` (`Tools/Setup Prototype Arena`).
- [ ] (USER-PENDING) 현재 작업 환경에서 Unity 에디터 오픈 및 `PrototypeArena.unity` 플레이 동작 재확인 (본 세션 미실행).
- [ ] (USER-PENDING) `HANDOFF.md` 7절 후속 개발 과제 착수 범위 및 우선순위 확정 (미구현: 근접 공격 `PlayerAttack`, 적 체력 `EnemyHealth`, 넉백, HUD UI).
