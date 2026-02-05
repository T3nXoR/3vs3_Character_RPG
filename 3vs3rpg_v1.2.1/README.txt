코드 실행 방법(2025.8.8 오후 9:20 v1.2.1 수정)

1. VSCode에서 실행하고 싶다면 확장팩 .NET Install Tool을 설치하고,
윈도우 터미널 앱(PowerShell)에서 실행하고 싶다면 아래 사이트에서 런타임(Windows)용 .NET SDK를 설치합니다.
https://dotnet.microsoft.com/ko-kr/download/visual-studio-sdks

2. 설치가 완료되면 터미널에서 다음 명령어를 입력하여 버전을 확인합니다.
dotnet --version

3. 다운받은 C# 소스파일이 포함된 폴더 디렉터리를 복사하고, cd 명령어 뒤에 붙여넣여 이동합니다.
cd C:Users\ ... \3vs3rpg_v1.2.1            (소스파일 포함된 폴더 위치로 이동)

4. 이동했으면 다음 명령어들을 차례대로 입력하여 실행합니다.
dotnet new console -n temp               (새 콘솔 프로젝트 폴더 temp 생성)
move Classes temp                           (클래스 파일을 temp 폴더로 이동)
cd temp                                          (temp 폴더로 이동)
cp ../3vs3rpg_v1.2.1.cs Program.cs         (코드 복사)
dotnet run                                       (실행)

5. 이미 폴더를 구성했고, 다시 실행하고 싶다면 프로젝트 폴더(temp)의 디렉터리(C:Users\ ... \3vs3rpg_v1.2.1\temp)를 복사하고,
터미널을 열어 cd 뒤에 붙여넣어 이동한 후, 실행합니다.
cd C:Users\ ... \3vs3rpg_v1.2.1\temp   (temp 폴더 있는 위치로 이동)
dotnet run                                       (실행)

프로그램에 오류가 뜨거나, 버그 등 문제가 발생하면 인스타 게시물 댓글 등으로 알려주세요.
추후에 저도 소스코드를 디버깅하거나 기능들을 몇 개 추가하여 업데이트 버전도 만들어 볼 예정입니다. ^^