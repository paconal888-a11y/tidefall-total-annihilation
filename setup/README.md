# Tidefall Setup · Beta 1.3

[Windows x64](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup.exe) · [SHA-256](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Setup-SHA256.txt) · [Source](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup-source.zip) · [설치 시험 기록](qa-report.md)

## 한국어

보유한 Total Annihilation과 확장 데이터를 먼저 설치하세요. 이 선택형 설치 도우미는 Windows x64와 .NET Framework 4.8이 필요합니다. 로컬 디스크의 여유 공간이 1.5 GiB 이상이어야 합니다. 원작 데이터는 포함하지 않습니다.

1. `Tidefall-Setup.exe`를 열어 설치할 새 폴더를 확인한 뒤 **설치**를 누르세요. 이 파일은 코드 서명이 없습니다. Windows가 실행을 차단하면 아래 두 ZIP을 수동으로 설치할 수 있습니다.
2. 설치가 끝나면 **폴더 열기**를 누르고 `Tidefall.exe`를 실행하세요. 이 도우미는 게임을 자동으로 실행하지 않습니다.
3. 원작 TA와 TA Reborn 폴더가 맞는지 확인하세요. 경로를 직접 지정할 때는 `totala1.hpi`와 `totala2.hpi`가 있는 원작 폴더와, 설치 위치의 `TA Reborn` 폴더를 고르세요. **파일 검사**를 마친 뒤 **합동 공격 훈련**을 누르세요.

기본 설치 위치는 `%LOCALAPPDATA%\Tidefall\Install\Beta13Public`입니다. 기존 폴더는 덮어쓰지 않습니다. 저장한 게임과 설정은 설치와 별개로 `%LOCALAPPDATA%\Tidefall\Beta13Public`에 남습니다. 이전 버전의 저장과 리플레이는 이전 실행기로 여세요. 베타 1.3에서는 새 게임으로 시작하세요. 협동전 참가자도 모두 같은 버전이 필요합니다.

도우미는 아래 두 ZIP에서 누락된 파일만 GitHub에서 내려받습니다. 이미 받은 파일은 공식 이름을 유지해 도우미와 같은 폴더에 두세요. 각 ZIP의 크기와 SHA-256이 맞아야 압축을 풉니다. 수동 설치 시 두 ZIP을 같은 새 폴더에 풀어 `Tidefall`과 `TA Reborn`이 나란히 놓이면 됩니다. `Tidefall\launch\Tidefall.exe`에서 시작하세요.

## English

Install your own copy of Total Annihilation with expansion data first. This optional helper requires Windows x64, .NET Framework 4.8 and 1.5 GiB free on a local disk. It does not include original game data.

1. Open `Tidefall-Setup.exe`, choose a new folder and select **Install**. The helper is unsigned. If Windows blocks it, use the manual ZIP option below.
2. Select **Open folder** and run `Tidefall.exe`. Setup does not launch either game.
3. Check the game paths. For TA, choose the folder with `totala1.hpi` and `totala2.hpi`. For Reborn, choose the newly installed `TA Reborn` folder. Select **Verify files**, then **Joint strike drill**.

The default folder is `%LOCALAPPDATA%\Tidefall\Install\Beta13Public`. Existing folders are never overwritten. Saves and settings remain in the separate `%LOCALAPPDATA%\Tidefall\Beta13Public` folder. Open older saves and replays with the old launcher. Start a new game in Beta 1.3. All LAN players need the same build.

Setup fetches only missing ZIPs from GitHub. To reuse downloads, keep their original names and place them next to the helper. It checks each file against its expected size and SHA-256 before extraction. To install manually, extract both into a new folder so that `Tidefall` and `TA Reborn` sit side by side. Open `Tidefall\launch\Tidefall.exe`.

## ZIP · SHA-256

- [Tidefall-Beta-1.3-Windows-x64.zip](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Beta-1.3-Windows-x64.zip) · 124,641,632 bytes
  `dfeade5d44c150b4e6d7f86bb82488942c6c07d90127b3823429b4ea0b188675`
- [TA-Reborn-1.1.4-windows-x64.zip](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip) · 302,446,211 bytes  
  `e8139872c293f350af3db12f54fa2bd97b60490132706b9c64627b66ff936d76`

## 소스 빌드 · Build

`Tidefall-Setup.cs`와 `build.cmd`를 같은 새 폴더에 넣고 Windows에서 `build.cmd`를 실행하세요. .NET Framework 4.8의 C# 컴파일러를 사용합니다. 빌드 시각 등의 차이로 새 실행 파일의 해시가 달라질 수 있습니다.

Place `Tidefall-Setup.cs` and `build.cmd` together in a fresh folder on Windows and run `build.cmd`. The script uses the C# compiler included with .NET Framework 4.8. Compiler timestamps can change the binary hash. The helper source is licensed under GPL-3.0-or-later.

## 자동화 · CLI

~~~text
Tidefall-Setup.exe --install [--destination DIR] [--zip-dir DIR] [--offline] [--lang en|ko]
~~~

창 없이 설치할 때는 `--install`을 명시하세요. `--destination`에는 새 폴더의 절대 경로를 사용하세요. `--offline`에서는 파일이 없으면 중단합니다. 종료 코드는 성공 0, 오류 2입니다.

Pass `--install` for unattended setup. Use a full path to a new folder for `--destination`. With `--offline`, a missing ZIP fails the installation without a download. Exit codes are 0 for success and 2 for failure.
