# VR SUPERMARKET

> 흩어진 상품을 카트로 옮겨 알맞은 진열대에 정리하는 VR 마트 시뮬레이션

<!-- 대표 이미지 또는 플레이 GIF를 이 줄 아래에 드래그해서 넣어 주세요 -->

## 프로젝트 정보

| 항목 | 내용 |
| --- | --- |
| 개발 기간 | 2026.12.08 ~ 2026.12.15 |
| 개발 인원 | 1인 (메타플밍 15기 5차 정규평가) |
| 장르 | VR 시뮬레이션 |
| 개발 엔진 | Unity 6 (6000.3.9f1), URP |
| 개발 언어 | C# |
| XR | XR Interaction Toolkit 3.3.2, OpenXR |
| 플랫폼 | PC VR |
| 버전 관리 | Git / GitHub |

<!-- 플레이 영상이 있으면 여기에 추가해 주세요
- [플레이 영상](링크)
-->

## 게임 플레이

**상품 찾기 → 카트로 운반 → 진열대에 정리 → 퇴근**

1. 매장 바닥에 흩어진 상품을 컨트롤러로 집습니다.
2. 양손으로 카트를 잡고 밀어 상품을 운반합니다.
3. 음식, 음료, 생활용품 중 알맞은 진열대에 상품을 놓습니다.
4. 진열대 한 칸을 같은 상품으로 모두 채우면 정리가 완료됩니다.
5. 목표를 달성하면 출구가 열리고 퇴근할 수 있습니다.

진행 상황은 왼손에 부착된 휴대폰 UI에서 확인합니다.

<!-- 추천 이미지: 카트 밀기 / 진열대에 상품 놓기 / 휴대폰 UI -->

## 핵심 구현

### 1. 소켓 기반 상품 진열

`XRSocketInteractor`를 사용해 상품이 진열대의 정해진 자리에 놓이도록 구현했습니다. 빈자리 중 가장 앞의 소켓 하나만 활성화해, 상품이 앞에서부터 차례대로 채워집니다.

```mermaid
flowchart LR
    A[상품을 소켓에 배치] --> B{진열대와<br/>카테고리가 같은가?}
    B -- 아니오 --> C[상품을 빨간색으로 표시]
    B -- 예 --> D[정리 수량 증가<br/>휴대폰 UI 갱신]
```

상품을 놓을 때마다 같은 상품으로 모두 채워졌는지도 확인해 정리 완료를 판정합니다.

### 2. 양손 카트 조작

- 두 손으로 모두 잡았을 때만 카트가 움직이고, 한 손이라도 놓으면 정지
- 플레이어의 위치와 바라보는 방향을 따라 `Rigidbody`로 이동
- 이동 속도와 회전 속도를 제한해 급격한 움직임 방지

### 3. 상품 데이터와 스폰

- 상품의 ID, 이름, 카테고리, 생성 수량을 `ScriptableObject`로 관리
- 지정한 영역 안의 무작위 위치에 상품 생성
- 스폰 영역을 Gizmo로 표시해 에디터에서 범위를 바로 확인

### 4. 상호작용 피드백

- 컨트롤러로 상품을 가리키면 아웃라인 표시
- 잘못된 진열대에 놓으면 상품을 빨간색으로 변경하고, 빼면 원래 색으로 복구
- `MaterialPropertyBlock`을 사용해 같은 머티리얼을 쓰는 다른 상품에는 영향을 주지 않고 해당 상품의 색상만 변경

## 문제 해결

### 1. 중간의 상품을 빼면 빈자리를 다시 채울 수 없는 문제

**문제**
진열된 상품 중 하나를 빼도 그 빈자리에 다시 상품을 놓을 수 없었습니다.

**원인**
상품을 놓을 때마다 인덱스를 1씩 늘려 다음 소켓을 활성화했습니다. 인덱스가 앞으로만 진행되어, 이미 지나간 자리가 비어도 확인하지 않았습니다.

**해결**
순서를 기억하는 대신 모든 소켓의 실제 점유 상태를 확인하고, 처음 발견한 빈 소켓만 활성화하도록 변경했습니다.

```csharp
bool foundEmptySocket = false;

foreach (var socket in _sockets)
{
    if (socket.hasSelection)
    {
        socket.socketActive = true;
        continue;
    }

    // 처음 발견한 빈 소켓만 활성화
    socket.socketActive = !foundEmptySocket;
    foundEmptySocket = true;
}
```

**결과**
어느 위치의 상품을 빼더라도 가장 앞의 빈자리부터 다시 채울 수 있습니다.

### 2. 진열된 상품에 다른 소켓이 반응하는 문제

**문제**
소켓이 가까이 붙어 있어, 이미 진열된 상품을 옆 소켓도 배치 대상으로 인식했습니다.

**원인**
기본 `XRSocketInteractor`는 상품이 다른 소켓에 이미 놓여 있는지 구분하지 않았습니다.

**해결**
`XRSocketInteractor`를 상속한 `ExclusiveSocketInteractor`를 만들고, `CanHover`와 `CanSelect`에 다른 소켓의 점유 여부를 확인하는 조건을 추가했습니다. 손으로 잡고 있는 상품은 그대로 배치할 수 있도록 소켓이 점유한 경우만 제외했습니다.

```csharp
public override bool CanSelect(IXRSelectInteractable interactable)
{
    return base.CanSelect(interactable) && !IsAlreadySelectedElsewhere(interactable);
}
```

### 3. 카트가 물리 충돌을 무시하고 움직이는 문제

**문제**
카트를 밀 때 벽이나 진열대와의 충돌이 자연스럽게 처리되지 않았습니다.

**원인**
카트를 플레이어의 자식으로 만들어 함께 움직이게 했기 때문에, 물리 엔진을 거치지 않고 위치가 바로 바뀌었습니다.

**해결**
`SetParent()`를 제거하고, `FixedUpdate()`에서 `Rigidbody`의 `MovePosition()`과 `MoveRotation()`으로 플레이어 앞의 목표 위치를 따라가도록 변경했습니다.

```csharp
_body.MovePosition(Vector3.MoveTowards(
    _body.position, targetPosition, _moveSpeed * Time.fixedDeltaTime));
_body.MoveRotation(Quaternion.RotateTowards(
    _body.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime));
```

## 개선할 점

- **스폰 최적화:** 많은 상품을 시작할 때 한 번에 생성하므로, 나누어 생성하면 시작 시 부하를 줄일 수 있습니다.
- **목표 데이터 분리:** 목표 수량이 코드에 상수로 고정되어 있어, 데이터로 분리하면 난이도와 스테이지를 쉽게 추가할 수 있습니다.
- **완료 피드백:** 진열대를 완성했을 때 효과음과 이펙트를 더해 성취감을 높일 수 있습니다.

## 주요 스크립트

| 스크립트 | 역할 |
| --- | --- |
| `ProductShelf` | 소켓 활성화와 정리 완료 판정 |
| `ExclusiveSocketInteractor` | 다른 소켓에 놓인 상품 제외 |
| `SocketEventHandler` | 카테고리 검사와 정리 수량 갱신 |
| `CartController` | 양손 카트 이동 |
| `ProductSpawner` / `SpawnArea` | 상품 무작위 생성 |
| `PhoneText` / `PlayManager` | 휴대폰 UI와 게임 진행 |

## 참고 사항

외부 에셋이 들어 있는 `Assets/Imports`는 저장소에 포함하지 않았습니다. 프로젝트를 Clone하면 일부 모델과 프리팹이 누락되어 정상적으로 실행되지 않을 수 있습니다.
