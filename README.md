# Artea Launcher

알테어 Windows 런처는 이미 가지고 있는 본편을 확인하고, 실행 전에 변경분을 받습니다. 이 저장소는 런처만 MIT 라이선스로 공개합니다. 게임 본편과 게임 패치, 이미지, 음악, 개인 리포트는 포함하지 않습니다.

**[설치 파일 받기](https://github.com/03gomm/artea-launcher/releases/latest) · [Code signing policy](CODE_SIGNING.md) · [Privacy policy](PRIVACY.md)**

## 1.0.15 · 런처 1.0.17

리포트를 작성하고 게임과 런처를 닫은 뒤 시작 메뉴에서 알테어를 다시 여세요. 1.0.14를 사용 중이면 변경된 게임 파일 32개와 런처 변경분을 받습니다. 새 전체 ZIP을 연결하면 같은 게임 파일은 다시 받지 않습니다. 게임 시작 후 이어하기에서 주인공 이름과 위치를 확인하세요.

## 1.0.14 · 런처 1.0.16

게임과 런처를 종료한 뒤 시작 메뉴에서 알테어를 다시 여세요. 1.0.13에서 오리진폼과 전용 Z크리스탈 관련 게임 파일 25개를 갱신합니다. 이미 1.0.14 전체 ZIP을 연결했다면 같은 파일은 다시 받지 않습니다. 기존 리포트는 이어하기에서 확인하세요.

## 1.0.13 · 런처 1.0.15

게임과 런처를 완전히 닫고 시작 메뉴에서 알테어를 다시 여세요. 1.0.12에서 변경된 게임 파일 17개를 갱신합니다. 이미 1.0.13 전체 ZIP을 연결했다면 같은 게임 파일은 다시 받지 않습니다. 기존 리포트는 이어하기에서 확인하세요.

## 1.0.12 · 런처 1.0.14

기존 사용자는 게임을 닫고 시작 메뉴에서 알테어를 다시 여세요. 1.0.11 원본과 수정판을 모두 지원합니다. 바뀐 맵과 그래픽은 묶음으로 받고 각 파일을 검증합니다. 1.0.12 전체 ZIP을 새로 연결하면 같은 파일을 다시 받지 않습니다.

## 1.0.11 수정판 · 런처 1.0.13

게임을 닫고 시작 메뉴에서 알테어를 다시 여세요. 기존 1.0.11을 연결한 경우에도 레쿠쟈 컷신과 더블배틀 화면 수정이 자동으로 적용됩니다. 처음 연결할 때는 1.0.11 원본과 수정판을 모두 지원합니다.

## 처음 설치할 때

1. Windows 64비트 PC에서 게임을 종료하세요. 알테어 1.0.15 또는 1.0.14 전체 ZIP을 준비하세요. 1.0.13, 1.0.12, 1.0.11, 1.0.10, 1.0.9, 1.0.8, 1.0.7, 1.0.6, 1.0.5, 1.0.4와 2026-12-18 원본도 연결할 수 있습니다. 런처만으로는 게임을 설치할 수 없습니다.
2. 릴리스의 **ArteaDesktop-win-Setup.exe**를 실행하세요. .NET Desktop Runtime 10(x64)이 필요합니다. 런처 1.0.17은 자체 서명돼 있어 Windows에서 게시자 경고가 나올 수 있습니다. 보안 프로그램이 차단하면 설치를 중지하고 표시된 내용을 확인하세요.
3. 시작 메뉴에서 **알테어 → 기존 게임 연결**을 누르세요. 배포 ZIP이나 원본을 푼 폴더의 Game.exe를 선택하세요. 변경분만 담긴 작은 ZIP은 연결할 수 없습니다.
4. **게임 시작 → 이어하기**를 누르세요. 처음 플레이하면 새 게임을 선택하세요.

## 이미 설치했다면

- 기존 1.0.1 이상 런처를 닫았다가 시작 메뉴에서 다시 여세요. 별도 설치 없이 자동으로 업데이트합니다. 이전 폴더의 Game.exe를 직접 열면 자동 업데이트가 동작하지 않습니다.
- 별명은 게임 메뉴에서 **포켓몬 → 원하는 포켓몬 → 별명 짓기** 순으로 바꿉니다. Enter로 결정하고 Esc로 취소합니다. Backspace로 한 글자, Del로 전체를 지웁니다. 빈칸에서 결정하면 원래 이름으로 돌아갑니다.
- 다운로드가 중단되면 인터넷 연결을 확인하고 다시 실행하세요. 최신 버전을 확인할 수 없을 때는 기존 설치 파일로 플레이할 수 있습니다.

## 저장 위치와 제거

게임은 같은 Windows 계정의 `%APPDATA%\Artea - Marmo\Game.rxdata`를 사용합니다. 다른 PC로 옮기기 전 게임을 종료하고 이 파일을 직접 백업하세요. 클라우드 세이브는 지원하지 않습니다.

- 설치 시 시작 메뉴 바로가기와 `%LOCALAPPDATA%\ArteaDesktop`이 생성됩니다. 연결한 게임은 `%LOCALAPPDATA%\ArteaLibrary\runtime`으로 따로 복사됩니다. 업데이트 전 백업은 `ArteaLibrary\backups`에 있습니다.
- 제거하려면 Windows 설정 → 앱 → 설치된 앱에서 알테어를 찾아 제거하세요. 게임 복사본 및 백업은 별도로 남습니다. 보관할 파일이 있는지 확인한 다음 필요할 때 직접 정리하세요.

## Build from source

Use Windows x64, .NET 10 SDK and PowerShell 7. Run `./Build.ps1` in a fresh checkout. The script restores locked NuGet packages, publishes the launcher and packages an unsigned installer with Velopack. No game or private key is needed to build. To verify a release, check out its matching tag. Only the publisher prepares the separate update feeds.

The launcher verifies signed update metadata and checks payload hashes. Its inventory contains SHA-256 fingerprints of file paths and contents only. The optional game installation and the game's runtime patches are distributed separately by the [game update channel](https://github.com/03gomm/artea-updates) and are outside the scope of this repository's license. The application is a new independent project. It is not endorsed by SignPath.

See [LICENSE](LICENSE) and [third-party notices](THIRD-PARTY-NOTICES.txt).

## 1.0.6 변경분 검증

1.0.5에서 달라진 리소스를 하나의 묶음으로 전송합니다. 이 중 일부만 복구할 때도 같은 묶음을 받습니다. 전송된 묶음과 그 안의 개별 파일을 검증하고 필요한 파일만 교체합니다. 게임 스크립트는 런처에 고정한 해시로 각각 검증합니다. 최신 상태에서는 파일 본문을 다시 받지 않습니다.


## 런처 1.0.12와 게임 1.0.11

게임을 종료하고 기존 런처를 다시 열면 변경분(스크립트·리소스·올림포 컷씬 영상)을 받습니다. 1.0.11 전체 ZIP과 기존 1.0.10 이하 배포본도 모두 연결할 수 있습니다.

## 런처 1.0.11과 게임 1.0.10

게임을 종료하고 기존 런처를 다시 열면 변경분을 받습니다. 1.0.9 정식판과 메뉴 수정판, 길 안내·도로·마르모 미리보기를 적용한 게임도 연결할 수 있습니다. 새 실내에서 저장한 리포트는 이전 버전에서 열지 마세요.

## 런처 1.0.10과 게임 1.0.9

알테어 1.0.9 전체 ZIP을 연결할 수 있습니다. 기존 1.0.8 사용자는 게임을 종료하고 런처를 다시 여세요. 트레이너 전투 관련 파일 세 개가 갱신됩니다. 리포트 위치는 그대로입니다.

## 런처 1.0.9와 게임 1.0.8

야외 길, 체육관 안내와 지하 탐험 지역 13곳의 변경분을 적용합니다. 1.0.7을 연결한 사용자는 기존 본편과 리포트를 계속 사용하면 됩니다.

## 런처 1.0.8과 게임 1.0.7

벤토 출항 조건과 배지 사건, 탐험 지형에 필요한 변경분을 적용합니다. 이미 연결된 본편은 다시 가져올 필요가 없습니다. 1.0.6 주민 보완판과 PWT 보완판도 계속 인식합니다.

## 런처 1.0.7과 게임 1.0.6 PWT 보완판

기존 런처 1.0.6에서 새 패치를 구분할 수 있도록 런처 버전을 올렸습니다. 게임은 1.0.6입니다. 기존 설치에서는 최초 ZIP을 다시 가져올 필요가 없습니다. 처음 연결할 때에는 기존 배포본 외에 1.0.6 주민 보완판과 PWT 보완판도 전체 파일을 검증해 인식합니다. 리포트 호환 코드와 새 대기실을 함께 적용합니다.
