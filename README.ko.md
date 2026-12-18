# 타이드폴 · 3D로 즐기는 토탈 어나이얼레이션

**베타 1.3 · Windows x64 · 한국어와 영어**　[English](README.md)

익숙한 전장에서 다시 ARM과 CORE를 지휘하세요. 상공에서 전선을 살피다가 시점을 수면까지 낮추면 해안을 따라 진격하는 전차와 그 곁을 지키는 구축함이 보입니다. 타이드폴은 [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/releases/tag/v1.1.4)를 바탕으로 만든 무료 비공식 프로젝트입니다. Reborn의 3D 엔진이 **직접 설치한 토탈 어나이얼레이션 원작과 확장팩**에서 유닛과 전장, 캠페인을 읽어 옵니다.

[**Windows 설치 도우미**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup.exe) · [**수동 설치 안내**](#수동-설치) · [배포 내역](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v0.2.0-beta.1.3) · [협동전 안내](LAN.ko.md) · [플레이 후기](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

설치 도우미는 타이드폴과 TA Reborn을 함께 내려받습니다. 다운로드는 약 407 MiB이며 빈 공간 1.5 GiB가 필요합니다. 직접 설치할 때도 ZIP 두 개가 필요합니다. Escalation은 설치하지 않아도 됩니다.

## 육해공 첫 사격을 5초 안에 맞춰 보세요

블랙워터 디바이드 해안에 스텀피 전차 3대, 브롤러 건십 2기, 구축함 1척이 대기하고 있습니다. 표적은 CORE 핵융합 발전소입니다. 건십부터 보내 먼저 한 방을 날릴까요? 아니면 전차가 사거리에 들어올 때까지 기다렸다가 세 방향에서 화력을 집중할까요?

[![베타 1.3 훈련장에서 전차, 건십, 구축함이 CORE 발전소를 겨냥하는 장면](docs/media/joint-plan.png)](docs/media/joint-contact.png)

1. 실행기에서 **합동 공격 훈련**을 여세요. 아군 6기가 이미 선택돼 있습니다. 오른쪽의 적 발전소에 커서를 올리세요.
2. **Shift + Alt + J**로 출발 순서를 확인하세요. 전차가 즉시 출발하면 구축함은 11초 뒤, 건십은 12초 뒤에 움직일 계획입니다.
3. **Alt + J**를 누르면 공격이 시작됩니다. 세 병종이 각각 첫 발을 쏜 시간 차이가 화면에 뜹니다. 훈련을 다시 열고 이번에는 발전소를 오른쪽 클릭해 비교해 보세요.

같은 배치에서 명령을 내리는 시점을 네 번 달리했을 때 첫 사격 간격은 일반 공격에서 **13.27~13.60초**, 합동 공격에서 **1.17초**였습니다. [게임 결과 화면 보기](docs/media/joint-contact.png). 실제 교전에서는 선회와 지형, 표적 이동에 따라 발사와 명중 시점이 달라집니다.

**타이드폴 1인 스커미시**에서도 같은 단축키를 쓸 수 있습니다. 기동 전투 유닛을 2기 이상 선택하고 시야 안의 적을 가리키세요. 참가하는 병력은 이전 명령을 취소하고 최대 20초까지 기다립니다. 이동이나 공격을 새로 지시하면 대기가 풀립니다.

## 타이드폴에서 달라지는 것

- 타이드폴 구성에서 대형 전장 8개와 양 진영의 기함, 전용 도크가 추가됩니다.
- 공장에서 대기 유닛을 왼쪽 클릭하면 한 기를 먼저 만들고, 오른쪽 클릭하면 한 기를 뺍니다. 조립 중인 유닛은 그대로 완성합니다.
- 보호막 잔량과 복구 상태가 보입니다. 대공포 폭발과 수중 피격 효과가 달라지고, 여러 유닛을 한 번에 수리할 수 있습니다.

[**첫 합동 공격 후기 남기기**](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1) · [설치 안내](#설치) · [게임 화면](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#shots)

## 이전 버전 전투 영상

[![Caldera Reach에서 이온 주포를 발사하는 데우스와 두 함대](docs/media/breakwater.jpg)](https://youtu.be/cXgJt7OKyD4)

**Breakwater · 베타 1.1 트레일러 · 1분 24초** · [YouTube에서 보기](https://youtu.be/cXgJt7OKyD4) · [한국어 자막으로 바로 보기](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#gameplay) · [게임 화면](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#shots)

- [00:22 · 지상전](https://youtu.be/cXgJt7OKyD4?t=22) — Painted Desert에 집결한 528기
- [00:36 · 공중전](https://youtu.be/cXgJt7OKyD4?t=36) — Greenhaven 숲 위를 낮게 나는 건십 편대
- [00:49 · 함대전](https://youtu.be/cXgJt7OKyD4?t=49) — Caldera Reach에서 맞붙은 함선 100척과 항공기 52대
- [01:08 · 이온포](https://youtu.be/cXgJt7OKyD4?t=68) — 데우스의 이온포가 펠라고스의 보호막을 강타하는 순간

**강한 섬광에 주의하세요.** 베타 1.1에서 병력 배치와 카메라 동선을 연출했습니다. 게임이 표적을 선택하고 피해를 계산합니다. 일부 장면은 건설 속도를 높이거나 자원 제한을 풀고 촬영했습니다. 편집 과정에서 색을 보정하고 음악과 효과음을 더했습니다.

[베타 1.1 AI 대전 결과](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#lab) · [공개 시험판 5와 TA Reborn 화면 비교](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#compare)

**테스트 참여** [첫 판 후기](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=first-game.yml) · [두 PC 협동전](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=lan-test.yml) · [버그 신고](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=playtest.md)

첫 판 후기와 협동전 결과는 각각 두 항목만 고르면 됩니다. 설치가 막힌 경우에도 알려 주세요. GitHub에 공개되는 글이므로 이름, IP 주소, 파일 경로와 로그는 빼 주세요.

## 첫 전투

**TA 원본**으로 익숙한 유닛과 전장을 불러오거나, **타이드폴**로 전장 8개와 양 진영의 기함·전용 도크를 추가하세요. 해전을 원한다면 첫 전장 Caldera Reach에서 시작해 보세요. 육상전은 좁은 길목을 지키는 **Blackwater Divide**나 호수 사이로 전선이 길게 펼쳐지는 **Copper Meridian**을 추천합니다. 두 전장 모두 시작 지점이 8곳입니다.

- 왼쪽 클릭으로 선택하고 오른쪽 클릭으로 명령합니다. 휠로 확대·축소하고, 가운데 버튼을 누른 채 끌어 시점을 이동합니다. 오른쪽 버튼을 누른 채 끌면 시점이 회전합니다. F5로 자유 시점과 고전 시점을 전환합니다.
- 공장을 선택하면 생산 대기열과 자원 소모량, 남은 시간이 보입니다. 자원 막대에 마우스를 올리면 수입과 지출을 비교할 수 있습니다.
- 손상된 유닛과 대기 중인 기동 건설 유닛을 함께 선택하고 화면 하단의 부대 상태창을 오른쪽 클릭하면 최대 16기의 수리를 맡깁니다.
- **정복전**에서는 영토를 골라 여러 전투를 이어갑니다. **캠페인**에서는 설치된 원작의 임무를 엽니다.

## 설치

Windows x64, .NET Framework 4.8, TA Reborn을 구동할 수 있는 그래픽 카드와 확장 데이터가 포함된 원작 TA가 필요합니다. [Steam Commander Pack](https://store.steampowered.com/app/298030/Total_Annihilation/)이 설치된 PC 한 대에서 시험했습니다. [GOG판](https://www.gog.com/en/game/total_annihilation_commander_pack)은 아직 검증하지 않았습니다.

[Windows 설치 도우미](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup.exe)를 이용하면 필요한 ZIP 두 개를 받아 SHA-256을 확인한 뒤 새 폴더에 압축을 풉니다. 설치가 끝나면 **폴더 열기**를 누르고 `Tidefall\launch\Tidefall.exe`를 실행하세요. 두 경로를 확인한 뒤 **파일 검사**를 누른 뒤 **합동 공격 훈련**이나 **스커미시 → 스커미시 시작**을 선택하세요. 실행 파일에는 코드 서명이 없습니다. Windows가 도우미 실행을 막으면 아래 순서대로 수동 설치하세요.

[설치 도우미 해시](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Setup-SHA256.txt) · [도우미 소스](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup-source.zip) · [빌드 방법](setup/README.md)

### 수동 설치

1. [TA Reborn 1.1.4 Windows x64](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip)와 [타이드폴 베타 1.3](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Beta-1.3-Windows-x64.zip)을 각각 별도 폴더에 풀어 두세요. 원작과 이전 타이드폴 설치 폴더는 그대로 보관하세요.
2. `Tidefall\launch\Tidefall.exe`를 실행하세요. 원작은 `totala1.hpi`와 `totala2.hpi`가 있는 폴더, Reborn은 `ta-reborn.exe`와 `assets`가 있는 폴더를 지정합니다.
3. **파일 검사** 후 **타이드폴 → 스커미시 → 스커미시 시작**을 선택하세요. 처음에는 모델을 준비하는 데 몇 분이 걸릴 수 있습니다. 실행기에서 이번에만 그래픽 품질을 낮출 수도 있습니다.

PowerShell의 `Get-FileHash`로 타이드폴 ZIP의 해시를 구해 [SHA256SUMS.txt](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/SHA256SUMS.txt)와 비교할 수 있습니다.

## LAN 협동전

**시험 중인 기능입니다.** 한 PC에서 TCP로 연결한 두 참가자가 자동으로 명령을 내리는 3판을 시험했습니다. 게임 상태 비교 1,920회가 모두 일치했습니다. 두 대의 PC 사이 연결과 인터넷 플레이는 아직 검증하지 않았습니다.

두 PC에서 같은 베타 1.3과 원작 데이터, 게임 구성을 준비하고 **협동 · 대전**을 여세요. 서로 다른 이름을 입력한 뒤 한 사람이 방을 만들고 다른 사람이 참가합니다. 시작 지점이 4개 이상인 전장에서 두 사람이 자리에 앉으면 호스트가 **2인 협동 · AI 2명**을 선택할 수 있습니다. 설정을 바꾼 뒤에는 다시 준비 완료를 눌러 주세요.

[협동전 안내](LAN.ko.md) · [전투 기록 비교 도구](Tidefall-LAN.ps1)

<details>
<summary>선택 콘텐츠 · 추가 전장과 기함 건조</summary>

[맵 미리보기](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#maps) · [기함 비교](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#fleet) · [함대전 영상](https://youtu.be/cXgJt7OKyD4?t=49)

**건설선** 또는 **고급 건설 항공기**의 건설 목록에서 **기함 도크**를 찾으세요. 깊은 바다에 양쪽 출항로를 비워 두고 도크를 완성한 뒤 생산 목록 첫 페이지에서 기함을 주문하세요. 도크 건설에는 양쪽 모두 메탈 6,800과 에너지 57,200이 듭니다.

| 진영 | 기함 | 내구도 | 보호막 | 메탈 | 에너지 |
|---|---|---:|---:|---:|---:|
| ARM | 펠라고스 | 241,000 | 121,000 | 44,500 | 795,000 |
| CORE | 데우스 | 320,000 | 96,000 | 48,000 | 820,000 |

펠라고스는 기동성과 방공에 강합니다. 데우스는 이온 주포와 넓은 보호막을 갖추고 주변 아군을 수리합니다. 공개판에서는 일반 TA의 자원 생산량에 맞춰 비용을 조정했습니다.

기존 섬 전장은 Caldera Reach(4곳), Frostwake Strait(6곳), Vesper Sound(8곳), Ashen Caldera(8곳), Driftglass Sound(8곳), Viridian Cross(10곳)입니다. 괄호는 시작 지점 수입니다.

**Open Annihilation 사용자**는 [전장을 개별로 내려받고](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/maps-oa-1.0) [시작 위치에 대한 의견을 남길 수 있습니다](https://github.com/orgs/open-annihilation/discussions/103). 개별 파일에는 전장만 담았습니다. Windows용 베타 1.3에는 전장 여덟 곳이 모두 들어 있습니다.

</details>

## 저장과 의견 보내기

베타 1.3에서는 새 판으로 시작하세요. 기존 저장과 리플레이는 해당 버전의 실행기에서 여세요. `%LOCALAPPDATA%\Tidefall\Beta13Public` 아래에 TA 원본은 `base`, 타이드폴은 `sectors`, 훈련은 `drill` 폴더를 사용합니다. 원작과 Reborn 원본 자료, Escalation, 개인판 전용 콘텐츠는 배포 파일에서 제외했습니다.

[문제나 개선 의견을 보낼 때](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose)는 전장, 진영, 난이도, 게임 모드와 재현 순서를 적어 주세요. 이름과 개인 경로를 가리고 원작 파일과 저장 기록은 올리지 마세요.

[수정 엔진 소스, 빌드 스크립트와 의존성](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Beta-1.3-engine-source.zip) · [실행기 소스](launch/Tidefall.cs) · [고지](NOTICE.md). 수정 엔진 소스는 배포 페이지의 별도 ZIP에 들어 있습니다. GitHub에서 자동으로 만든 소스 압축에는 이 저장소의 파일만 들어 있습니다.

개발과 테스트, 소개 글 작성에 AI 도구를 사용했습니다. 원작의 권리는 각 권리자에게 있으며 이 프로젝트는 TA Reborn과 원작 제작진의 공식 배포판이 아닙니다.
