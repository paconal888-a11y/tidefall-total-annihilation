> Archived setup helper. For 3.1, use the launcher in the [Windows ZIP](../README.md#install).

# Tidefall Setup · Windows x64 · 2.8H12

[한국어 설치 안내](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/v2.8.0-h12/README.ko.md#설치) · [English instructions](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/v2.8.0-h12/README.md#install) · [오프라인 검사 절차 / Offline checks](qa-report.md)

## 한국어

토탈 어나이얼레이션 원작과 확장팩, .NET Framework 4.8을 먼저 준비하세요. 설치 도우미는 타이드폴과 공식 TA Reborn 1.1.6 ZIP을 받아 새 폴더에 나란히 풉니다. 원작 게임 파일을 받거나 변경하지 않습니다.

1. 선택한 드라이브에 2 GiB 이상을 확보합니다. 이미 받은 ZIP은 이름을 그대로 두고 설치 도우미 옆에 두세요.
2. **설치**를 누릅니다. 없는 ZIP만 GitHub에서 받고, 각 파일의 크기와 SHA-256을 검사한 뒤 압축을 풉니다.
3. **폴더 열기**를 선택하고 `Tidefall.exe`를 엽니다. 원작과 Reborn 경로를 확인한 뒤 **파일 검사**와 **돌파 공격 훈련**을 차례로 누르세요.

기본 설치 폴더는 `%LOCALAPPDATA%\Tidefall\Install\Public28H12`이고 설정과 저장은 `%LOCALAPPDATA%\Tidefall\Public28H12`에 따로 보관합니다. 이미 존재하는 설치 폴더는 덮어쓰지 않습니다. 이 도우미에는 코드 서명이 없습니다. 실행이 제한되면 [수동 설치](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/v2.8.0-h12/README.ko.md#수동-설치)를 이용하세요.

## English

Install Total Annihilation with its expansions and .NET Framework 4.8 first. Setup puts Tidefall and the official TA Reborn 1.1.6 package side by side. It leaves the original game alone.

1. Allow 2 GiB free space on your chosen drive. If you already have either ZIP, keep its original name and place it beside the helper.
2. Select **Install**. Setup fetches missing ZIPs from GitHub and checks the size and SHA-256 of each one before extracting it.
3. Select **Open folder** and run `Tidefall.exe`. Check the TA and Reborn paths, choose **Verify files**, then open **Breach drill**.

The default destination is `%LOCALAPPDATA%\Tidefall\Install\Public28H12`. The game keeps settings and saves separately under `%LOCALAPPDATA%\Tidefall\Public28H12`. Setup refuses existing destinations. These binaries are unsigned. If setup is blocked, use [manual installation](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/v2.8.0-h12/README.md#manual-installation).

## ZIP · SHA-256

- [Tidefall 2.8H12](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-2.8H12-Windows-x64.zip) · 191,080,625 bytes · `fd6c4fc5ed9868b8170420c2cb19bb53b45095cf610f09844e42f1d22b9c67ea`
- [TA Reborn 1.1.6](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.6/TA-Reborn-1.1.6-windows-x64.zip) · 317,084,209 bytes · `8673f2ab8b2748e7554e1211cfe3c8b106073af99245b85d78f903087589bc95`

## 소스 빌드 / Build

Windows x64에서 .NET Framework 4.8을 설치하고 `Tidefall-Setup.cs`와 `build.cmd`가 있는 새 폴더에서 `build.cmd`를 실행합니다. 빌드 시각에 따라 출력 파일의 해시는 달라질 수 있습니다.

On Windows x64 with .NET Framework 4.8, place `Tidefall-Setup.cs` and `build.cmd` together in a fresh folder and run `build.cmd`. Compiler timestamps can change the output hash. The source is licensed under GPL-3.0-or-later.

## 명령줄 / CLI

~~~text
Tidefall-Setup.exe --install [--destination DIR] [--zip-dir DIR] [--offline] [--lang en|ko]
~~~

`--install`은 창 없이 설치합니다. `--destination`에는 새 폴더의 절대 경로를 지정하세요. `--offline`은 ZIP이 없으면 중단합니다. 종료 코드는 성공 0, 오류 2입니다.

Use `--install` for unattended setup and a full path to a new folder for `--destination`. With `--offline`, a missing ZIP stops installation without a download. Exit codes are 0 for success and 2 for failure.

