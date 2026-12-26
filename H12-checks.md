# 2.8H12 · Verification / 검증 기록

Windows x64 · Intel Arc 140V · Steam Commander Pack · TA Reborn 1.1.6 Windows x64

The installer fetched the official Reborn ZIP with a local H12 ZIP. All 84 Tidefall files and 1,001 Reborn files matched the archive entries. The launcher also accepted an existing official 1.1.4 installation. See [offline setup checks](setup/qa-report.md).

- The installed package ran nine short smoke checks including the original roster, the optional mod, the two drills in both languages, low graphics, fixed resolution and a Direct3D 12 launch. The other launches used Vulkan. On this PC the first Direct3D 12 renderer build took about 149 seconds while other tests were running.
- Two public skirmish saves on Block Wars restored to matching ticks, unit counts and state hashes. No general compatibility is claimed for saves from older builds.
- Two local TCP sessions ran independent simulations in one process. Both rejoin cases matched at all 72 checkpoints, including a guest temporarily missing the map. A match on physically separate PCs has not been verified.
- Across the development test suite, 2,582 engine checks passed. One optional skin-editor image comparison failed. Resetting the paint did not fully restore the metallic finish in that preview. The game client does not expose this editor. The packaging and development tools passed 402 checks. These include diagnostics and fixtures as well as gameplay tests.
- Large stress scenes still showed some stalled units. The AI is sensitive to starting positions and terrain. We have not played through every campaign or run full battles on every map. Other hardware, GOG and other operating systems remain unverified.

## 한국어

이번 판은 Windows PC 한 대에서 시험했습니다. 새 설치 도우미가 공식 Reborn 1.1.6 파일을 직접 받아 설치한 뒤 양쪽 ZIP과 설치 파일 1,085개를 대조했습니다. 원작 구성과 추가 구성, 한영 훈련, 낮은 그래픽, 해상도 고정 등을 포함해 아홉 번 실행했습니다. Vulkan과 Direct3D 12를 사용했습니다. 다른 검사도 함께 돌아가던 중 Direct3D 12의 첫 렌더러 준비에 약 149초가 걸렸습니다.

공개판 스커미시의 두 저장 지점에서 상태가 일치했습니다. 같은 PC의 TCP 세션 두 개를 끊었다 복구하는 시험에서 72개 지점이 일치했습니다. 실제 두 PC에서의 LAN 경기는 아직 확인하지 못했습니다.

엔진 시험 2,582건이 통과했습니다. 게임에서 열리지 않는 스킨 편집기에서 도색을 초기화한 뒤 금속 광택이 달라지는 비교 시험 한 건이 실패했습니다. 제작 도구 시험은 402건이 통과했습니다. 대규모 부하 시험에서 일부 병력의 정체가 남았습니다. 모든 전장의 실전, 전체 캠페인, GOG 설치본과 다른 기종에 대한 검증을 마쳤다는 뜻은 아닙니다.

## After publication / 게시 후 확인

The new setup executable was downloaded from this release into an empty test folder. It retrieved both archives online, extracted 1,085 matching files and passed the launcher's file check with automatic Reborn detection.

For engine developers, the [one-line preview fix](fixes/H12-skin-preview.patch) passed the unchanged GPU comparison on a separate build with two models and 19 built-in paint schemes. The fix is optional, applies to the extracted H12 engine source tree, and is **not included in the release ZIP**. No player action is needed.

배포 주소에서 새 설치 도우미를 직접 받아 미리 준비한 ZIP 없이 설치했습니다. 두 압축 파일을 내려받아 1,085개 파일 대조와 Reborn 자동 인식 검사를 통과했습니다. 편집기 비교 오류는 별도 빌드에서 셰이더 한 줄을 수정해 모델 2개와 기본 도색 19종으로 다시 검사했습니다. 배포 ZIP은 유지했습니다. 일반 플레이에 패치를 적용할 필요가 없습니다.
