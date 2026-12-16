# 타이드폴 · 토탈 어나이얼레이션

**공개 시험판 5 · Windows x64 · 싱글 스커미시**　[English](README.md)

[Windows용 다운로드](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-Preview-5-win64.zip)　·　[전장과 설치 안내](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html)　·　[플레이 의견](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose)

[펠라고스와 데우스의 교전 영상 · 16초](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#watch)　·　[플레이 후기 남기기](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

[기함 비교](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#fleet)　·　[전장 여섯 곳 살펴보기](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#maps)

[![데우스의 함대 보호막 · 교전 영상 보기](docs/media/broadside.png)](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html#watch)

타이드폴은 **토탈 어나이얼레이션** 보유자를 위한 비공식 무료 모드입니다. [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/releases/tag/v1.1.4)를 수정한 엔진에서 실행합니다. 40 × 40 크기 전장 여섯 곳과 양 진영의 기함, 전용 도크를 추가했습니다. 컴퓨터 상대의 행동, 생산 상태 표시, 보호막과 전투 연출, 모델 재사용, 한국어 문구도 손봤습니다.

## 설치

1. [Steam](https://store.steampowered.com/app/298030/Total_Annihilation/) 또는 [GOG](https://www.gog.com/en/game/total_annihilation_commander_pack)에서 보유한 Total Annihilation을 설치하세요. 확장 데이터가 포함된 Commander Pack을 권장합니다. Steam판이 설치된 PC 한 대에서 시험했습니다.
2. [TA Reborn 1.1.4 Windows x64 공식 압축](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip)과 [타이드폴](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-Preview-5-win64.zip)을 **각각 다른 폴더**에 풀어 두세요. 실행기는 이 버전의 Reborn을 검사합니다.
3. 타이드폴 폴더에서 **launch\Tidefall.exe**를 열고 언어와 타이드폴 모드를 선택하세요. TA는 **totala1.hpi**, **totala2.hpi**가 함께 있는 폴더, Reborn은 **ta-reborn.exe**와 **assets**가 있는 폴더를 지정하세요.
4. **파일 검사** 후 **게임 시작**을 누르세요. 첫 판은 **Caldera Reach**에서 컴퓨터 한 명을 추가해 시작하는 걸 권장합니다. 처음에는 모델 준비에 몇 분이 걸릴 수 있습니다. 좌클릭은 선택, 우클릭은 명령입니다.

Windows x64, .NET Framework 4.8, TA Reborn을 구동할 수 있는 그래픽 카드가 필요합니다. 시험판에는 코드 서명이 없습니다. PowerShell에서 Get-FileHash로 압축 파일 값을 구해 [공개 SHA-256](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/SHA256SUMS.txt)과 비교할 수 있습니다. 관리자 권한은 필요 없습니다. TA와 Reborn 설치 폴더에 덮어쓰지 마세요.

## 기함 건조

**건설선** 또는 **고급 건설기**의 건설 목록에서 **기함 도크**를 찾으세요. 깊은 바다에 양쪽 출항로를 비워 두고 도크를 완성한 뒤 기함을 주문하세요. 도크 건설에는 양쪽 모두 메탈 6,800과 에너지 57,200이 듭니다.

| 진영 | 기함 | 내구도 | 보호막 | 메탈 | 에너지 |
|---|---|---:|---:|---:|---:|
| ARM | 펠라고스 | 241,000 | 121,000 | 44,500 | 795,000 |
| CORE | 데우스 | 320,000 | 96,000 | 48,000 | 820,000 |

펠라고스는 기동성과 방공에 강합니다. 데우스는 이온 주포와 넓은 보호막을 갖추고 주변 아군을 수리합니다. 공개판에서는 일반 TA의 자원 생산량에 맞춰 비용을 조정했습니다. 위 화면은 건조 시간을 줄인 시험 장면입니다.

전장은 Caldera Reach(4곳), Frostwake Strait(6곳), Vesper Sound(8곳), Ashen Caldera(8곳), Driftglass Sound(8곳), Viridian Cross(10곳)입니다. 괄호는 시작 지점 수입니다.

**Open Annihilation 사용자**는 [전장을 개별로 내려받고](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/maps-oa-1.0) [시작 위치에 대한 의견을 남길 수 있습니다](https://github.com/orgs/open-annihilation/discussions/103). 개별 파일에는 전장만 담았습니다. Windows용 타이드폴에는 전장 6개와 양 진영 기함이 들어 있습니다.

## 범위와 저장

- 이번 공개판은 정품 TA를 바탕으로 구성했습니다. Escalation은 필요하지 않습니다. 개인판의 이족 병기, 보급 은행과 전체 유닛 목록은 포함하지 않았습니다. 멀티플레이, GOG판, 이전 저장과 다른 모드 조합은 검증하지 않았습니다.
- 프로필은 **%LOCALAPPDATA%\Tidefall\Preview5** 아래에 저장합니다. 추가 모드 사용 시 **sectors**, 추가 모드를 끄면 **base**입니다. 종료 후 압축을 푼 타이드폴 폴더만 지우면 프로필은 남습니다. 업데이트 전 백업을 권장합니다.
- [버그와 밸런스 의견](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose)에는 전장, 진영, 난이도, 그래픽 카드와 재현 순서를 적어 주세요. 이름과 개인 경로를 가리고 게임 자료는 첨부하지 마세요.
- [배포 내역](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v0.1.0-preview.5) · [수정 엔진 소스와 의존성](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-engine-source.zip) · [실행기 소스](launch/Tidefall.cs) · [고지](NOTICE.md). 엔진 소스는 별도 ZIP에 담았습니다.
