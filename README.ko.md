# 토탈 어나이얼레이션 타이드폴 3.0

**Windows x64 · 한국어 및 영어**　[English](README.md) · [게임 소개](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html) · [ModDB](https://www.moddb.com/mods/tidefall)

[**타이드폴 3.0 Windows판 다운로드**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.0.0/Tidefall-3.0-Windows-x64.zip) · [설치 방법](#설치) · [변경점](변경점.md) · [SHA-256](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.0.0/SHA256SUMS.txt)

타이드폴은 보유한 **토탈 어나이얼레이션**의 유닛과 전장을 3D로 불러와 자유롭게 시점을 바꾸며 전투를 지휘하는 비공식 팬 프로젝트입니다. 원작 유닛만으로 새 전투 규칙을 경험하거나 전장 16개와 양 진영의 기함, 광역 방어막을 함께 즐길 수 있습니다. 원작 자료를 읽는 3D 엔진과 자유 시점은 [TA Reborn 개발진](https://github.com/Jared-woodruff/TA-Reborn)이 만들었습니다. 타이드폴은 이 엔진을 바탕으로 전투 규칙과 작전 명령, 스커미시 AI를 개발했습니다.

## 3.0에서 달라진 전투

체력이 충분한 중전차가 갑자기 사격을 멈춘다면 어느 부위에 피격됐는지 살펴보세요.

- **전면 장갑을 적 쪽으로 돌리세요.** 방향 장갑이 있는 중장비는 포탄이 어느 쪽에서 날아왔는지에 따라 피해가 달라집니다. 무장이나 감지 장치, 추진계가 고장 난 유닛은 뒤로 빼서 수리하세요.
- **진영에 맞게 사격하세요.** ARM은 기동 사격에, CORE는 정지 사격에 유리합니다. 유닛을 선택하고 **F1**을 누르면 해당 유닛의 보너스와 발동 여부를 확인할 수 있습니다.
- **수면 아래를 살펴보세요.** 물이 있는 전장에서 **Ctrl + Shift + U**를 누르면 해저 전술 보기로 전환합니다. 다시 누르면 기존 시점으로 돌아옵니다. 탐지 규칙은 그대로입니다.

[![타이드폴 3.0 한국어판 돌파 공격 훈련 화면](docs/media/breach-30-ko.png)](#첫-작전)

*돌파 공격 훈련 · TA Reborn 1.1.6 자료를 사용한 타이드폴 3.0 공개판 화면.*

## 설치

Windows x64, .NET Framework 4.8, TA Reborn을 구동할 수 있는 그래픽 카드와 **토탈 어나이얼레이션 원작 및 확장팩 두 편**이 필요합니다. 원작과 Reborn, 타이드폴은 각각 다른 폴더에 설치하세요. 기존 Escalation 설치는 그대로 두셔도 됩니다.

1. 원작과 확장팩을 설치합니다. 실행기가 경로를 물으면 `totala1.hpi`와 `totala2.hpi`가 있는 원작 폴더를 선택하세요.
2. [공식 TA Reborn 1.1.6 Windows판](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.6/TA-Reborn-1.1.6-windows-x64.zip)을 별도 폴더에 풉니다. `ta-reborn.exe`와 `assets`가 들어 있는 폴더를 유지하세요. 기존에 공식 1.1.4를 설치했다면 그 폴더도 쓸 수 있습니다.
3. [Tidefall-3.0-Windows-x64.zip](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.0.0/Tidefall-3.0-Windows-x64.zip)을 쓰기 권한이 있는 새 폴더에 풉니다. `Tidefall\launch\Tidefall.exe`를 열고 경로가 비어 있으면 위의 두 폴더를 지정합니다.
4. **파일 검사**를 누른 뒤 원하는 모드를 고르고 **스커미시**를 엽니다. 첫 실행 때 그래픽 드라이버가 셰이더를 준비하는 데 몇 분이 걸릴 수 있습니다.

이 배포본은 코드 서명이 없으며 관리자 권한 없이 실행할 수 있습니다. 기존 설치 도우미 **Tidefall-Setup.exe**는 구버전 전용입니다. 3.0은 위의 Windows용 ZIP으로 설치하세요.

| 실행기에서 선택 | 유닛과 전장 | 전투 규칙 |
| --- | --- | --- |
| **원본 유닛** | 원작 유닛과 전장 | 타이드폴 3.0 |
| **타이드폴** | 전장 16개와 기함, 도크, 광역 방어막 각 2종 추가 | 타이드폴 3.0 |
| **TA 원본** | 원작 유닛과 전장 | 같은 엔진에서 추가 모드 없이 실행 |

새 스커미시로 시작하세요. 설정과 저장은 `%LOCALAPPDATA%\Tidefall\Public30` 아래에 모드별로 나뉩니다. 구버전에서 저장한 게임과 리플레이는 해당 버전으로 여세요.

## 첫 작전

**돌파 공격 훈련**을 열고 기동 병력을 선택한 뒤 오른쪽에 있는 적 핵융합 발전소를 가리켜 보세요. **Shift + Alt + B**로 먼저 제거할 방어 시설을 확인하고 **Alt + B**를 눌러 방어탑부터 공격하세요. 훈련을 다시 열고 같은 발전소에 **Alt + G**를 지시하면 공격 후 복귀하는 병력을 비교할 수 있습니다.

타이드폴 싱글 스커미시에서 좌클릭으로 선택하고 우클릭으로 명령합니다. 아래 단축키에 **Shift**를 더하면 작전 계획을 미리 볼 수 있습니다.

| 명령 | 사용법 |
| --- | --- |
| **Alt + J** · 합동 공격 | 전차, 건십, 구축함에 같은 표적을 지정하세요. 느린 병력이 먼저 출발합니다. 합동 공격 훈련에서 연습할 수 있습니다. |
| **Alt + B** · 돌파 공격 | 표적 주변의 방어 시설부터 제거합니다. 항공기는 대공 방어 시설을 우선합니다. |
| **Alt + G** · 타격 후 복귀 | 공격을 마친 병력이 각자의 출발점으로 돌아옵니다. 새 명령을 내리면 복귀가 취소됩니다. |
| **Alt + E** · 함대 호위 | 함선과 항공기를 선택하고 호위할 아군 수상 전투함을 가리키세요. |

### 전장 고르기

지상군으로 **Kiln Pass**의 길목을 돌파하거나 해군과 공군을 동원해 **Broken Halo**의 석호를 차지해 보세요. 해안 방어선을 강화하면 적 수송선이 어느 쪽으로 우회하는지 지켜보세요. 메탈이 풍부한 60 × 60 전장을 원한다면 **Anvil Zero**를 추천합니다. 급한 증원이 필요할 때는 공장 대기열의 유닛을 좌클릭하세요. 생산 중인 유닛을 마친 뒤 바로 그 유닛을 만듭니다.

타이드폴 모드에서는 고급 건설기와 고급 건설 로봇, 고급 건설 차량이 육지에 광역 방어막을, 깊은 바다에 기함 도크를 건설합니다. 건설함도 도크를 지을 수 있습니다. ARM은 **펠라고스**와 **오로라**, CORE는 **데우스**와 **엄브라**를 운용합니다. 방어막의 최대 내구도는 12만이며 초당 전력이 유지에 3천, 재구성에 6천 필요합니다. 수중 무기와 전략 미사일은 방어막을 통과합니다.

## 시험 범위와 의견 보내기

Windows PC 한 대에서 공식 1.1.6 자료로 세 가지 모드와 두 가지 훈련을 확인했습니다. 공식 1.1.4 자료로는 원본 유닛에 타이드폴 규칙을 적용한 교전 한 장면을 확인했습니다. **LAN은 실험 기능입니다.** 서로 다른 PC 사이의 경기는 검증하지 못했습니다. 게임 버전, 설치 자료, 전장과 설정을 맞춰 주세요. 협동전은 시작 위치가 네 곳 이상인 전장을 선택하세요.

[문제 제보](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues) · [플레이 후기](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1). 전장 이름과 진영, 모드, 언어, 문제가 발생한 순서를 남겨 주세요. 공개 게시판에는 개인 경로와 로그, 게임 파일을 올리지 마세요.

## 이전 버전 영상

[![이전 개발판에서 촬영한 합동 공격 소개 영상](docs/media/trailer27.jpg)](https://youtu.be/4ypNZr_lU6g)

[On My Mark · 1분 8초](https://youtu.be/4ypNZr_lU6g)는 H16 개발판에서 촬영했습니다. 촬영용으로 부대를 배치하고 전장 전체 시야와 무제한 자원을 사용했습니다. 에이스가 상대하는 폭격기는 이미 피해를 입은 상태입니다. 음악과 무전 대사는 편집 과정에서 추가했습니다. **강한 섬광이 있습니다.** [Breakwater · 베타 1.1](https://youtu.be/cXgJt7OKyD4) · [2.8H12 안내 기록](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/6e9d84c7c1aa2e3b8947105105adbaa55f628360/README.ko.md)

## 소스와 출처

[엔진 소스 및 빌드 안내](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.0.0/Tidefall-3.0-engine-source.zip) · [라이선스](LICENSE) · [출처와 배포 고지](NOTICE.md)

엔진을 다시 빌드하려면 의존성이 포함된 별도 엔진 소스 ZIP을 받으세요. 실행기 소스는 Windows ZIP의 `Tidefall\launch`에 있습니다. GitHub 자동 생성 소스 압축에는 이 저장소의 파일만 들어 있습니다.

원작 자료와 공식 Reborn 자산, Escalation은 각 권리자가 별도로 배포합니다. 개발과 시험, 소개 글 작성에 AI 도구를 사용했습니다.
