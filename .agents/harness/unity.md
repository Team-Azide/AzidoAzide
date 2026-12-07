# Unity 작업

## 작업 전 확인

- 현재 Editor 상태가 필요한 조회나 변경에는 Unity MCP를 우선 사용합니다. 프로젝트 경로가 일치하는 인스턴스를 확인해 활성 대상으로 지정합니다. Unity 버전과 활성 Scene 또는 Prefab은 요청에 필요한 범위에서 확인합니다.
- Scene, GameObject, Component, Prefab과 Inspector 변경은 가능한 경우 Unity MCP로 수행합니다. `.unity`, `.prefab` 직렬화 파일을 직접 수정하지 않습니다. 일반 C#처럼 파일 편집으로 충분한 작업은 파일에서 진행합니다. 관련 에셋의 `.meta` 파일도 함께 확인합니다.
- Unity MCP 연결에는 구성된 stdio를 사용합니다. MCP가 필요한 작업에서 연결할 수 없다면 막힌 범위를 알리고 해당 Editor 작업은 연결이 복구될 때까지 보류합니다.

## 저장과 검증

- 기존 미저장 작업을 보존하고, 요청에 따라 변경한 에셋, Scene 또는 Prefab을 저장해 의도한 대상에 반영됐는지 확인합니다.
- 변경에 필요한 Edit Mode 또는 Play Mode 검증을 수행하고 Console 오류와 미검증 항목을 기록합니다. 화면 변경은 필요한 경우 대표 화면을 남깁니다.
