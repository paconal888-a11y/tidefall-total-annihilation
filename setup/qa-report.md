# 설치 도우미 오프라인 검사 절차 / Offline setup checks

이 절차는 해당 버전의 플레이 ZIP과 공식 TA Reborn 1.1.4 ZIP이 있는 Windows x64 PC에서 진행합니다. 온라인 다운로드, 게임 실행 및 두 PC의 LAN 플레이는 이 검사의 범위에 포함되지 않습니다.

1. 임시 사용자 경로에서 도우미를 빌드하고 `--install --offline`으로 시작합니다.
2. ZIP이 비어 있는 폴더와 정상 파일의 길이만 맞춘 손상본을 각각 지정합니다. 오류로 중단되고 설치 대상이 생기지 않아야 합니다.
3. 원래 이름의 ZIP 두 개로 새 폴더에 설치합니다. 같은 폴더로 다시 설치하면 중단되어야 합니다.
4. 설치 폴더의 모든 파일을 각 ZIP의 원본과 SHA-256으로 대조합니다.
5. 설치된 실행기의 `--check`로 원본, 타이드폴, 합동 공격 훈련, 돌파 공격 훈련을 검사합니다.

Use a new local profile and the two original ZIPs. Exercise the missing and corrupted ZIP cases with `--install --offline`, then install valid archives and check that an existing destination is refused. Compare every extracted file with its archive by SHA-256. Run the installed launcher with `--check` for both modes and both drills. This procedure does not test online downloads, gameplay or LAN connectivity.

