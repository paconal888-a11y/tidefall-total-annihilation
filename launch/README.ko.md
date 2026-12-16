# Tidefall 공개판 실행기

## 플레이

Windows x64와 .NET Framework 4.8에서 사용한다. 본인이 보유한 [Steam](https://store.steampowered.com/app/298030/) 또는 [GOG](https://www.gog.com/en/game/total_annihilation_commander_pack)판 Total Annihilation을 설치한다. [TA Reborn 1.1.4 Windows x64](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip)도 별도 폴더에 한 번 풀어 둔다.

1. Tidefall 압축을 별도 폴더에 풀고 launch\Tidefall.exe를 연다.
2. 원본의 totala1.hpi와 totala2.hpi가 들어 있는 폴더, TA Reborn의 ta-reborn.exe와 assets가 들어 있는 폴더를 확인한다. 자동 검색에 실패하면 각 필드의 ‘찾기’를 누른다.
3. ‘파일 검사’를 누른 뒤 ‘게임 시작’을 누른다. 기본 구성에는 전장 6개와 양 진영 기함, 전용 조선소가 들어 있다. ‘TA 원본’은 같은 개조 엔진에서 추가 모드를 끈다.

저장 및 설정은 %LOCALAPPDATA%\Tidefall\Preview5 아래에서 원본은 base, 확장은 sectors에 따로 둔다. 같은 구성에서 언어를 바꿔도 기존 저장과 설정을 이어서 쓴다. 실행기에서 고른 언어가 TA_LANG으로 전달되어 이번 실행의 UI 언어를 결정한다. 선택한 두 폴더 및 언어는 ‘게임 시작’을 누르면 로컬에 저장한다. 파일 검사와 자동 시험은 이 선택을 변경하지 않는다.

## 소스에서 빌드

Windows에서 .NET Framework 4.x의 64비트 C# 컴파일러를 사용한다. UTF-8 소스 파일 Tidefall.cs와 build.cmd가 있는 디렉터리에서 아래 명령을 실행한다.

~~~powershell
.\build.cmd
.\Tidefall.exe --help
~~~

성공하면 같은 폴더의 Tidefall.exe를 교체한다. 실행기 옆에는 defaults.toml을 두고, launch의 상위 폴더에는 release\tidefall-review.exe, release\lang\ko.toml 및 content\sectors, content\armada를 둔다. 이 빌드는 실행기만 컴파일한다.

## 사전 검사와 자동 시험

~~~powershell
.\Tidefall.exe --check --mode sectors --lang ko
.\Tidefall.exe --check --mode base --lang en
.\Tidefall.exe --prepare --mode sectors
.\Tidefall.exe --smoke --mode sectors
.\Tidefall.exe --smoke --mode sectors --stage .\scene.toml
~~~

- 설치를 자동으로 찾지 못할 때는 --ta 및 --reborn 뒤에 각 설치 폴더를 큰따옴표로 감싸서 넣는다.
- --check는 프로필 생성이나 게임 실행 없이 TA 아카이브 헤더, 공식 Reborn 바이너리 3개의 SHA256, 런타임 자료와 선택한 모드의 필수 파일을 검사한다. 모든 자료의 무결성이나 실제 게임 구동을 보증하지는 않는다.
- --prepare는 검사 후 해당 구성의 기본 설정을 처음 한 번 만든다. 이미 있는 설정은 덮어쓰지 않는다.
- --smoke는 QA 폴더의 새 프로필에서만 창 모드로 로비를 실행하고 75프레임 후 캡처하여 종료한다. --stage는 이때만 허용하며 지정한 시험 장면을 로비 대신 실행한다. 출력된 경로의 lobby.log와 lobby.png를 확인한다.
- --play는 선택한 설정으로 일반 스커미시를 시작한다. 검사, 준비, 자동 시험, 일반 실행 중 한 번에 한 가지 동작만 지정할 수 있다.
