; Inno Setup script — "Dictionary" програмын суулгагч
; Ашиглах: 1) Visual Studio-д Release горимоор Build хийнэ
;          2) Inno Setup (https://jrsoftware.org/isdl.php) дээр энэ файлыг нээж Compile (Ctrl+F9)
;          3) Гарсан суулгагч: C:\dictionary\Output\DictionarySetup.exe

#define MyAppName "Dictionary"
#define MyAppExe "dictionary.exe"
#define BuildDir "dictionary\bin\Release\net48"

[Setup]
AppId={{B3F1C2A4-6D5E-4F70-9A18-2C7D8E4B5A91}
AppName={#MyAppName}
AppVersion=1.0
; 64 битийн горимд суулгаснаар {autopf} = C:\Program Files (x86 биш)
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir=Output
OutputBaseFilename=DictionarySetup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\dict.ico
SetupIconFile=dictionary\dict.ico

[Files]
; exe, dll болон SQLite-ийн x86/x64 хавтсууд
Source: "{#BuildDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.vshost.*,*.db"; Flags: ignoreversion recursesubdirs createallsubdirs
; өгөгдлийн сангууд: C:\Program Files\Dictionary\toli.db, saved.db
; onlyifdoesntexist — дахин суулгахад хэрэглэгчийн нэмсэн, санасан үгс дарагдахгүй
Source: "dictionary\dict.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\toli.db"; DestDir: "{app}"; Flags: onlyifdoesntexist
Source: "{#BuildDir}\saved.db"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Dirs]
; Програм үг нэмэх/засах/устгахын тулд энгийн хэрэглэгч энэ хавтсанд бичих эрхтэй байх ёстой
; (SQLite нь .db файлын хажууд түр файл үүсгэдэг тул хавтас бүхэлдээ эрх авна)
Name: "{app}"; Permissions: users-modify

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; IconFilename: "{app}\dict.ico"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; IconFilename: "{app}\dict.ico"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Ширээний холбоос үүсгэх"; GroupDescription: "Нэмэлт холбоос:"; Flags: checkedonce

[Run]
Filename: "{app}\{#MyAppExe}"; Description: "Dictionary-г ажиллуулах"; Flags: nowait postinstall skipifsilent
