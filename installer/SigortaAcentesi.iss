; Sigorta Acentesi Poliçe Takip Otomasyonu - Inno Setup 6 kurulum betiği
;
; Derleme (depo kök klasöründe):
;   dotnet publish src/SigortaAcentesi.UI/SigortaAcentesi.UI.csproj -c Release -r win-x64 --self-contained true -o installer/yayin
;   ISCC.exe installer/SigortaAcentesi.iss
; Çıktı: installer/cikti/SigortaAcentesi-Kurulum-1.0.exe (depoya gönderilmez)
;
; LocalDB uyarı sayfasını LocalDB kurulu bir bilgisayarda denemek için: ISCC.exe /DLOCALDB_YOK_DENEMESI ...

#define UygulamaAdi "Sigorta Acentesi"
#define Surum "1.0"
#define Yayinci "Muhammed Ali Yücesu"
#define ProjeAdresi "https://github.com/yucesuali/SigortaAcentesi"
#define ExeAdi "SigortaAcentesi.UI.exe"
#define YayinKlasoru "yayin"

#if !FileExists(AddBackslash(SourcePath) + YayinKlasoru + "\" + ExeAdi)
  #error Önce dotnet publish komutunu çalıştırın (installer/yayin klasörü bulunamadı).
#endif

[Setup]
AppId={{7C1B0E52-3A64-4D0B-9F0E-5A2D61C8B7F4}
AppName={#UygulamaAdi}
AppVersion={#Surum}
AppVerName={#UygulamaAdi} {#Surum}
AppPublisher={#Yayinci}
AppPublisherURL={#ProjeAdresi}
AppSupportURL={#ProjeAdresi}
VersionInfoVersion={#Surum}
; Kullanıcıya özel kurulum: LocalDB veritabanı ve API anahtarı da kullanıcıya özeldir, yönetici izni gerekmez.
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#UygulamaAdi}
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=cikti
#ifdef LOCALDB_YOK_DENEMESI
OutputBaseFilename=SigortaAcentesi-Kurulum-LocalDbYokDenemesi
#else
OutputBaseFilename=SigortaAcentesi-Kurulum-{#Surum}
#endif
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#ExeAdi}

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Messages]
; Inno Setup'ın Türkçe dil dosyasındaki iki metin düğme adı ve durumla uyuşsun.
ReadyLabel2a=Kuruluma başlamak için Kur üzerine, ayarları gözden geçirip değiştirmek için Önceki üzerine tıklayın.
FinishedHeadingLabel=[name] kurulumu tamamlandı

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; appsettings.json ASLA pakete girmez (gerçek API anahtarı içerebilir); dosyayı kurulum sihirbazı yazar.
Source: "{#YayinKlasoru}\*"; DestDir: "{app}"; Excludes: "appsettings*.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; WorkingDir: "{app}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Sihirbazın yazdığı ayar dosyası (API anahtarını içerir) kaldırmada silinir.
Type: files; Name: "{app}\appsettings.json"

[Code]
const
  LocalDbAdresi = 'https://learn.microsoft.com/tr-tr/sql/database-engine/configure-windows/sql-server-express-localdb';
  AnahtarAdresi = 'https://aistudio.google.com/apikey';
  LocalDbAnahtari = 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions';

var
  LocalDbSayfasi: TWizardPage;
  AnahtarSayfasi: TInputQueryWizardPage;

function LocalDbKuruluMu: Boolean;
#ifndef LOCALDB_YOK_DENEMESI
var
  Surumler: TArrayOfString;
#endif
begin
#ifdef LOCALDB_YOK_DENEMESI
  Result := False;
#else
  Result := RegGetSubkeyNames(HKLM64, LocalDbAnahtari, Surumler) and (GetArrayLength(Surumler) > 0);
#endif
end;

procedure BaglantiyiAc(Sender: TObject);
var
  Sonuc: Integer;
begin
  ShellExecAsOriginalUser('open', TNewStaticText(Sender).Hint, '', '', SW_SHOWNORMAL, ewNoWait, Sonuc);
end;

function MetinEkle(Sayfa: TWizardPage; Ust: Integer; Metin: String): TNewStaticText;
begin
  Result := TNewStaticText.Create(Sayfa);
  Result.Parent := Sayfa.Surface;
  Result.Left := 0;
  Result.Top := Ust;
  Result.AutoSize := False;
  Result.WordWrap := True;
  Result.Width := Sayfa.SurfaceWidth;
  Result.Caption := Metin;
  Result.AdjustHeight;
end;

function BaglantiEkle(Sayfa: TWizardPage; Ust: Integer; Metin, Adres: String): TNewStaticText;
begin
  Result := TNewStaticText.Create(Sayfa);
  Result.Parent := Sayfa.Surface;
  Result.Left := 0;
  Result.Top := Ust;
  Result.Caption := Metin;
  Result.Hint := Adres;
  Result.ShowHint := True;
  Result.Cursor := crHand;
  Result.Font.Color := clBlue;
  Result.Font.Style := [fsUnderline];
  Result.OnClick := @BaglantiyiAc;
end;

procedure InitializeWizard;
var
  Metin: TNewStaticText;
begin
  LocalDbSayfasi := CreateCustomPage(wpWelcome, 'SQL Server LocalDB bulunamadı',
    'Uygulamanın veritabanı için SQL Server Express LocalDB gerekir.');
  Metin := MetinEkle(LocalDbSayfasi, 0,
    'Bu bilgisayarda SQL Server Express LocalDB kurulu görünmüyor. Uygulama, LocalDB kurulmadan ' +
    'veritabanını oluşturamaz ve açılmaz.' + #13#10#13#10 +
    'LocalDB ücretsizdir. Aşağıdaki Microsoft sayfasından indirip kurabilirsiniz:');
  Metin := BaglantiEkle(LocalDbSayfasi, Metin.Top + Metin.Height + ScaleY(12),
    'SQL Server Express LocalDB indirme sayfasını aç', LocalDbAdresi);
  MetinEkle(LocalDbSayfasi, Metin.Top + Metin.Height + ScaleY(16),
    'Kuruluma şimdi devam edip LocalDB''yi sonra da kurabilirsiniz. Uygulamayı ilk kez açmadan önce ' +
    'LocalDB kurulumunun tamamlanmış olması yeterlidir.');

  AnahtarSayfasi := CreateInputQueryPage(wpSelectDir, 'Yapay Zeka Ayarı',
    'Google Gemini API anahtarınızı girin (isteğe bağlı).',
    'Bu anahtar, doğal dille poliçe arama ve yenileme hatırlatma mesajı özelliklerinde kullanılır. ' +
    'Boş bırakırsanız uygulamanın diğer bütün özellikleri çalışır; anahtarı daha sonra kurulum ' +
    'klasöründeki appsettings.json dosyasına ekleyebilirsiniz.' + #13#10#13#10 +
    'Anahtar yalnızca bu bilgisayardaki appsettings.json dosyasına yazılır.');
  AnahtarSayfasi.Add('Gemini API anahtarı (boş bırakılabilir):', True);
  BaglantiEkle(AnahtarSayfasi, AnahtarSayfasi.Edits[0].Top + AnahtarSayfasi.Edits[0].Height + ScaleY(12),
    'Ücretsiz API anahtarı al (Google AI Studio)', AnahtarAdresi);
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := (PageID = LocalDbSayfasi.ID) and LocalDbKuruluMu;
end;

{ Anahtar yalnızca harf, rakam, nokta, tire ve alt çizgi içerir; JSON dosyası bozulmasın diye denetlenir. }
function AnahtarGecerliMi(Anahtar: String): Boolean;
var
  I: Integer;
begin
  Result := True;
  for I := 1 to Length(Anahtar) do
    if Pos(Lowercase(Anahtar[I]), 'abcdefghijklmnopqrstuvwxyz0123456789-_.') = 0 then
      Result := False;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if (CurPageID = AnahtarSayfasi.ID) and not AnahtarGecerliMi(Trim(AnahtarSayfasi.Values[0])) then
  begin
    MsgBox('API anahtarı yalnızca harf, rakam, nokta, tire ve alt çizgi içerebilir.' + #13#10 +
      'Anahtarı boşluk bırakmadan yeniden yapıştırın ya da alanı boş bırakın.', mbError, MB_OK);
    Result := False;
  end;
end;

procedure AyarDosyasiniYaz;
var
  Yol, Anahtar: String;
  Satirlar: TArrayOfString;
begin
  Yol := ExpandConstant('{app}\appsettings.json');
  Anahtar := Trim(AnahtarSayfasi.Values[0]);

  { Üzerine yeniden kurulumda anahtar boş bırakıldıysa mevcut ayarlar korunur. }
  if (Anahtar = '') and FileExists(Yol) then
    Exit;

  Satirlar := [
    '{',
    '  "ConnectionStrings": {',
    '    "SigortaDb": "Server=(localdb)\\MSSQLLocalDB;Database=SigortaAcentesiDb;Trusted_Connection=True;TrustServerCertificate=True"',
    '  },',
    '  "YapayZeka": {',
    '    "Saglayici": "gemini",',
    '    "ApiAnahtari": "' + Anahtar + '",',
    '    "Model": "gemini-3.5-flash-lite",',
    '    "BaseUrl": "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions",',
    '    "ZamanAsimiSaniye": "45"',
    '  }',
    '}'];

  if not SaveStringsToUTF8File(Yol, Satirlar, False) then
    MsgBox('Ayar dosyası yazılamadı:' + #13#10 + Yol, mbError, MB_OK);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    AyarDosyasiniYaz;
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo, MemoComponentsInfo,
  MemoGroupInfo, MemoTasksInfo: String): String;
var
  Durum: String;
begin
  if Trim(AnahtarSayfasi.Values[0]) <> '' then
    Durum := 'API anahtarı girildi'
  else
    Durum := 'API anahtarı girilmedi (sonradan eklenebilir)';

  Result := MemoDirInfo + NewLine + NewLine + 'Yapay zeka:' + NewLine + Space + Durum;
  if MemoTasksInfo <> '' then
    Result := Result + NewLine + NewLine + MemoTasksInfo;
end;
