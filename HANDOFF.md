# Noel's Remains - Development Handoff Document

> **문서 버전**: v0.1.0  
> **기준 커밋**: `feat: add prototype arena enemy chase and player health` (`0e021b8`)  
> **엔진 버전**: Unity 6 (`6000.0.84f1`) / URP 2D  
> **마지막 업데이트 일자**: 2026-10-05  

---

## 1. 개요 (Overview)

본 문서는 **노엘의 유품 (Noel's Remains)** 프로토타입의 최소 전투 뼈대(Core Combat Skeleton) 구축 작업 결과를 정리하고, 향후 개발(디벨롭)을 이어가기 위한 인수인계 및 기술 사양 문서입니다.

오늘 목표였던 **노엘 마우스 조준 + 폐쇄형 아레나(벽 4개) + 적 1마리 추적 AI + 체력/접촉 피해 시스템 + 사망 시 씬 재시작 루프**가 모두 정상 구현 및 검증되었습니다.

```text
[플레이어 이동/조준] ──> [닫힌 방(벽 충돌)] ──> [적 추적 AI] ──> [접촉 피해(쿨다운)] ──> [체력 0 사망] ──> [씬 재시작]
```

---

## 2. 작업 완료 상세 (Completed Tasks)

### 2.1. 플레이어 조준 시스템 (`PlayerAim`)
- **Hierarchy 구조**:
  ```text
  Player
     AimPivot
         AimIndicator
  ```
- **동작 원리**:
  - `PlayerAim` 스크립트가 메인 카메라 기준 마우스 스크린 좌표를 월드 좌표로 변환 (`ScreenToWorldPoint`).
  - `AimPivot` 위치에서 마우스 월드 위치 방향 벡터의 각도(Mathf.Atan2)를 계산하여 `AimPivot`의 Z축 회전을 적용.
  - 플레이어 본체는 회전하지 않고, 자식인 `AimIndicator`만 마우스 방향을 부드럽게 지향.
  - 이동 중(WASD/방향키)에도 독립적으로 조준 방향 유지.

### 2.2. 프로토타입 아레나 벽 (`Arena`)
- 플레이어와 적이 화면 밖으로 이탈하지 않도록 상/하/좌/우 4개의 정적 벽 배치.
- 부모 빈 오브젝트 `Arena` (Pos: `0, 0, 0`) 하위에 4개 벽 자식 배치.
- 정적 장애물 동작을 위해 `Rigidbody2D`는 부착하지 않고, `BoxCollider2D`만 적용.

| 오브젝트 이름 | Position (X, Y, Z) | Scale (X, Y, Z) | Collider | Sprite / Material |
|---|---|---|---|---|
| `WallTop` | `(0, 5, 0)` | `(18, 0.5, 1)` | `BoxCollider2D` (1x1) | Square (회색) / URP Lit |
| `WallBottom` | `(0, -5, 0)` | `(18, 0.5, 1)` | `BoxCollider2D` (1x1) | Square (회색) / URP Lit |
| `WallLeft` | `(-9, 0, 0)` | `(0.5, 10, 1)` | `BoxCollider2D` (1x1) | Square (회색) / URP Lit |
| `WallRight` | `(9, 0, 0)` | `(0.5, 10, 1)` | `BoxCollider2D` (1x1) | Square (회색) / URP Lit |

### 2.3. 적 오브젝트 (`Enemy`)
- **기본 형태**: 빨간색 원형 스프라이트 (`Circle.png` 서브에셋).
- **Transform**: Pos `(3, 0, 0)`, Scale `(0.8, 0.8, 1)`.
- **물리 컴포넌트**:
  - `Rigidbody2D`: Body Type `Dynamic`, Gravity Scale `0`, Linear Damping `0`, Angular Damping `0`, Constraints `Freeze Rotation Z` 체크.
  - `CircleCollider2D`: Radius `0.5`, `isTrigger: false`.

### 2.4. 적 추적 AI (`EnemyChaser`)
- `Assets/_Project/Scripts/Enemies/EnemyChaser.cs`
- `FixedUpdate` 물리 주기에 맞춰 플레이어의 위치를 향해 방향 벡터 계산 후 이동.
- `distanceToTarget <= stopDistance` 도달 시 속도를 `Vector2.zero`로 감속하여 무한 밀어붙임 방지.
- **파라미터**:
  - `target`: Hierarchy 내 `Player` Transform 연결.
  - `moveSpeed`: `2.5f` (플레이어 기본 속도 5.0 대비 도망치기 적절한 속도).
  - `stopDistance`: `0.6f`.

### 2.5. 플레이어 체력 및 사망 루프 (`PlayerHealth`)
- `Assets/_Project/Scripts/Player/PlayerHealth.cs`
- `maxHealth: 5`로 시작.
- 피격 시마다 콘솔에 `Player Health: {currentHealth}/{maxHealth}` 로그 출력.
- `currentHealth <= 0`이 되면 `Die()` 실행 -> 콘솔에 `Noelle died.` 로그 출력 후 `SceneManager.LoadScene(SceneManager.GetActiveScene().name)`로 현재 씬 즉시 재시작.

### 2.6. 적 접촉 피해 시스템 (`EnemyContactDamage`)
- `Assets/_Project/Scripts/Enemies/EnemyContactDamage.cs`
- `OnCollisionStay2D` 이벤트를 사용하여 적과 플레이어가 충돌 중일 때 피해 전달.
- 충돌체의 태그가 `Player`인지 검증 (`collision.gameObject.CompareTag("Player")`).
- `damageCooldown: 1f`를 두어 충돌 중 매 프레임마다 체력이 깎이지 않고 1초당 1의 피해만 입도록 방어.

### 2.7. 씬 및 프로젝트 환경 구성
- **씬 파일**: `Assets/_Project/Scenes/PrototypeArena.unity` 내 모든 오브젝트 직렬화 완료.
- **Build Settings**: `ProjectSettings/EditorBuildSettings.asset`에 `PrototypeArena.unity`가 등록되어 씬 재시작 및 빌드 환경 완비.
- **에디터 툴**: `Assets/_Project/Editor/SetupPrototypeArena.cs` 메뉴 (`Tools > Setup Prototype Arena`)를 통해 필요 시 씬 구성을 원클릭 자동 복구 가능.

---

## 3. Hierarchy 구조 맵 (Scene Graph)

```text
PrototypeArena.unity
├── Main Camera                  (Camera, AudioListener, UniversalAdditionalCameraData)
├── Global Light 2D              (Light2D - Ambient)
├── Player                       (Tag: "Player", SpriteRenderer, Rigidbody2D, BoxCollider2D, PlayerMovement, PlayerAim, PlayerHealth)
│   └── AimPivot                 (Transform)
│       └── AimIndicator         (SpriteRenderer - 조준선)
├── Arena                        (Transform Root)
│   ├── WallTop                  (SpriteRenderer, BoxCollider2D)
│   ├── WallBottom               (SpriteRenderer, BoxCollider2D)
│   ├── WallLeft                 (SpriteRenderer, BoxCollider2D)
│   └── WallRight                (SpriteRenderer, BoxCollider2D)
└── Enemy                        (SpriteRenderer, Rigidbody2D, CircleCollider2D, EnemyChaser, EnemyContactDamage)
```

---

## 4. 파일 맵핑 및 주요 코드 위치

| 파일명 | 경로 | 주요 역할 |
|---|---|---|
| [`PlayerMovement.cs`](Assets/_Project/Scripts/Player/PlayerMovement.cs) | `Assets/_Project/Scripts/Player/` | WASD 및 방향키 입력 기반 Rigidbody2D 2D 평면 이동 |
| [`PlayerAim.cs`](Assets/_Project/Scripts/Player/PlayerAim.cs) | `Assets/_Project/Scripts/Player/` | 마우스 커서 월드 좌표 계산 및 `AimPivot` 회전 조준 |
| [`PlayerHealth.cs`](Assets/_Project/Scripts/Player/PlayerHealth.cs) | `Assets/_Project/Scripts/Player/` | 플레이어 체력 관리, 피격 처리, 사망 시 씬 리로드 |
| [`EnemyChaser.cs`](Assets/_Project/Scripts/Enemies/EnemyChaser.cs) | `Assets/_Project/Scripts/Enemies/` | 타겟(플레이어) 추적 및 근접 시 정지 물리 이동 |
| [`EnemyContactDamage.cs`](Assets/_Project/Scripts/Enemies/EnemyContactDamage.cs) | `Assets/_Project/Scripts/Enemies/` | 플레이어 접촉 감지, 쿨다운 기반 지속 피해 전달 |
| [`SetupPrototypeArena.cs`](Assets/_Project/Editor/SetupPrototypeArena.cs) | `Assets/_Project/Editor/` | 에디터 상단 메뉴 `Tools/Setup Prototype Arena` 자동 구성 툴 |
| [`PrototypeArena.unity`](Assets/_Project/Scenes/PrototypeArena.unity) | `Assets/_Project/Scenes/` | 전투 프로토타입 메인 씬 |

---

## 5. 파라미터 조정 가이드 (Tuning Reference)

전투 템포와 밸런스 변경 시 아래 인스펙터 수치를 조정하면 됩니다:

### 플레이어 파라미터 (`Player`)
- `moveSpeed`: 기본 `5.0`. 이동이 둔하면 `6.0`~`7.0`으로 증가.
- `maxHealth`: 기본 `5`. 테스트 루프를 길게 보려면 `10` 등으로 증가.

### 적 추적 파라미터 (`Enemy` - `EnemyChaser`)
- `moveSpeed`: 기본 `2.5`.
  - 너무 느려서 긴장감이 없으면: `3.0` ~ `3.5`
  - 너무 빨라서 컨트롤이 어려우면: `1.8` ~ `2.0`
- `stopDistance`: 기본 `0.6`.
  - 적이 플레이어에게 너무 바짝 붙으면: `0.8`
  - 적이 너무 멀리서 멈추면: `0.4`

### 적 피해 파라미터 (`Enemy` - `EnemyContactDamage`)
- `damage`: 기본 `1`.
- `damageCooldown`: 기본 `1.0` (초). 무적 시간이나 접촉 템포를 조절할 때 변경.

---

## 6. 테스트 및 검증 체크리스트 (Verification Checklist)

- [x] **C# 컴파일**: `dotnet build Assembly-CSharp.csproj`, `dotnet build Assembly-CSharp-Editor.csproj` 에러 0개 통과.
- [x] **플레이어 이동**: WASD 또는 방향키 입력 시 파란 사각형 이동 확인.
- [x] **마우스 조준**: 마우스 커서를 따라 `AimIndicator` 회전, 노엘 본체 회전 제약 확인.
- [x] **벽 충돌 판정**: 노엘과 적이 아레나 4개 벽을 뚫고 나가지 못함 확인.
- [x] **적 추적**: 빨간 적이 노엘을 일정 속도(`2.5`)로 추적하고 근접 시 정지거리 감속 확인.
- [x] **접촉 피해**: 적과 닿아있는 동안 1초 주기로 콘솔 로그에 체력 감소 출력 확인.
- [x] **사망 재시작**: 체력 0 도달 시 `Noelle died.` 콘솔 로그 출력과 함께 현재 방(`PrototypeArena`) 자동 재시작 확인.
- [x] **Git 커밋 완료**: `0e021b8` 커밋에 모든 스크립트, 씬, 프로젝트 세팅 반영.

---

## 7. 다음 개발 단계 계획 (Next Development Steps)

다음 작업 세션에서 진행할 **전투 루프 완성(공격 및 피격) 과제**:

### Step 1. 막대기 근접 공격 (`PlayerAttack` / Weapon)
- `AimPivot` 하위에 공격 판정용 콜라이더(Trigger) 또는 공격 영역 프리팹 생성.
- 마우스 좌클릭(또는 공격 키) 입력 시 조준 방향으로 휘두르기 모션 / 공격 판정 활성화.
- 공격 쿨다운 및 공격 지속 시간(Active Window) 로직 구성.

### Step 2. 적 피격 및 체력 시스템 (`EnemyHealth`)
- 적 전용 체력 스크립트 작성 (`maxHealth: 3` 등).
- 공격 판정에 닿았을 때 피격 이펙트(빨간색 깜빡임) 및 데미지 적용.
- 체력 0 도달 시 적 사망(Destroy 또는 비활성화) 처리.

### Step 3. 적 피격 넉백 (Knockback)
- 플레이어 공격 적중 시, 공격 방향(AimDirection)을 기준으로 적에게 순간적인 반발력(`AddForce` 또는 속도 변경) 부여.
- 넉백 중에는 `EnemyChaser`의 이동을 잠시 일시 정지(Stun 상태)시키는 FSM/상태 플래그 추가.

### Step 4. UI 캔버스 기본 연동
- 현재 Console 로그로만 표시되는 체력을 화면 좌측 상단 HUD(하트 또는 HP 바)로 연동.
- 씬 재시작 UI 또는 게임 오버 연출 보완.
