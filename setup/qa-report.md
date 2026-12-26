# H12 · 설치 도우미 검증 / Setup checks

Windows x64 · Steam Commander Pack · TA Reborn 1.1.6 Windows x64 · .NET Framework 4.8

1. 빈 입력 폴더와 바이트 수만 같은 손상 ZIP을 각각 거부하고 설치 폴더를 남기지 않았다.
2. 정상 ZIP 두 개로 새 폴더에 설치한 뒤 압축 안의 각 파일과 설치 파일의 SHA-256을 대조했다. 기존 경로에 다시 설치하면 중단한다.
3. TA 원본과 타이드폴, 합동 공격과 돌파 공격 훈련을 각각 두 언어에서 파일 검사했다. 실행 계획 16개는 설정만 검사했다.

The installer rejected missing and same-size damaged files, installed both verified archives offline, and refused to overwrite an existing folder. Every extracted file was compared with the original ZIP entry. Verify files ran in English and Korean for both modes and both drills. The sixteen additional launch plans check arguments and profile selection only.

These checks used one PC. No claim is made about separate hardware, physical LAN sessions, or other operating systems.
