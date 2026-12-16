# 타이드폴 베타 1.1 설치 도우미 검증 기록

2026년 12월 17일 Windows x64에서 .NET Framework C# 컴파일러와 동봉한 빌드 스크립트로 설치 도우미를 만들었다. 아래 해시는 이번 배포용 파일에 대응한다. 실행 파일은 코드 서명을 하지 않았다.

| 파일 | 크기 | SHA-256 |
|---|---:|---|
| Tidefall-Setup.exe | 26,624 | `1285013e9b46c178dfcad631636e0a230bb36577533188ea58cb72e98de36125` |
| Tidefall-Setup.cs | 21,891 | `86d94d51e3b5cc12bf9ece6691bf0069d511f37e9e52da8d0c373fb6d2b2a507` |
| build.cmd | 479 | `02d352daa1673d4bc36fec895eaaa62954e3f4921031646ec5d6f0385ceedfc5` |

## 확인한 내용

시험 전용으로 LOCALAPPDATA, APPDATA, USERPROFILE, TEMP와 TMP를 분리했다. 한글과 공백이 있는 임시 사용자 경로에서 [설치 안내](README.md)에 명시한 ZIP 두 개를 사용했다.

1. 오프라인 모드에서 누락된 ZIP을 오류 코드 2로 거부했다.
2. 새 프로필에서 --install --offline --lang ko --zip-dir 옵션을 사용했다. 기본 설치 위치에 두 폴더가 나란히 생성됐다. 종료 코드는 0이었다.
3. 같은 경로에 설치를 재시도하면 오류 코드 2를 반환했다. 같은 크기에서 한 바이트만 바꾼 복사본도 SHA-256 검사에서 오류 코드 2로 거부했고 실패한 설치 폴더는 남지 않았다.
4. 설치된 실행기의 --check를 --mode sectors와 --mode base로 각각 실행했다. 원작 TA 경로만 지정해도 인접한 TA Reborn을 자동으로 찾았다. 양쪽 모두 종료 코드 0이었고 타이드폴은 전장 8개, 기함 2척, 전용 조선소 2개를 확인했다.
5. 설치한 파일 1,045개, 총 1,011,168,952바이트의 상대 경로·크기·SHA-256을 두 ZIP의 항목과 대조했다. 추가·누락·불일치가 없었다.

## 범위

실제 오프라인 명령줄 설치와 실행기 파일 검사 결과다. 이번 검증에는 GitHub 온라인 다운로드, GUI 버튼 조작, 보안 경고 화면, 게임 실행과 다른 PC에서의 설치가 포함되지 않았다.

The offline installation and both launcher checks passed. All 1,045 installed files matched the two ZIP archives. The live download and interactive setup window were not tested in this run.
