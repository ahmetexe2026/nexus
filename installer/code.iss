; NEXUS kurulum mantığı.
; Orijinal [Code] bölümü kayboldu (yalnızca derlenmiş hâli vardı); bu dosya, derlenmiş koddaki
; fonksiyon adları, mesaj anahtarları ve komutlar esas alınarak aynı davranışla yeniden yazıldı.

[Code]
const
  UNINST_OLD = 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\GHOST';
  CPU_KEY = 'HARDWARE\DESCRIPTION\System\CentralProcessor\0';
  BIOS_KEY = 'HARDWARE\DESCRIPTION\System\BIOS';
  GPU_CLASS = 'SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}';

var
  CpuName, Maker, Model, Board, GpuList, Aile, OldDir: String;
  SmuSet: Integer;
  SmuVerified, IsHp, IsOmen, HasNv, PawnInstalled: Boolean;
  CompatPage: TOutputMsgMemoWizardPage;
  CompDesc, TaskDesc: TNewStaticText;
  TaskWant, TaskOk: Boolean;
  UndoRc: Integer;

function RegStr(Key, Name: String): String;
begin
  if not RegQueryStringValue(HKLM, Key, Name, Result) then
    Result := '';
  Result := Trim(Result);
end;

function NumAfter(S, Tag: String): Integer;
var
  P: Integer;
  T: String;
begin
  Result := -1;
  P := Pos(Tag + ' ', S);
  if P = 0 then
    Exit;
  T := Copy(S, P + Length(Tag) + 1, 12);
  P := Pos(' ', T);
  if P > 0 then
    T := Copy(T, 1, P - 1);
  Result := StrToIntDef(T, -1);
end;

function Has(S, Sub: String): Boolean;
begin
  Result := Pos(Uppercase(Sub), Uppercase(S)) > 0;
end;

function RunHidden(FileName, Params: String): Integer;
var
  Rc: Integer;
begin
  // Klasörsüz ad verilirse yalnızca Windows'un kendi klasöründeki dosya çalışır.
  if Pos('\', FileName) = 0 then
    FileName := ExpandConstant('{sys}\') + FileName;
  if Exec(FileName, Params, '', SW_HIDE, ewWaitUntilTerminated, Rc) then
    Result := Rc
  else
    Result := -1;
end;

function ServiceExists(Name: String): Boolean;
begin
  Result := RunHidden(ExpandConstant('{sys}\sc.exe'), 'query ' + Name) = 0;
end;

procedure DetectHw;
var
  Vendor, Ident, D: String;
  Fam, Mdl, I: Integer;
  Keys: TArrayOfString;
begin
  CpuName := RegStr(CPU_KEY, 'ProcessorNameString');
  Vendor := RegStr(CPU_KEY, 'VendorIdentifier');
  Ident := RegStr(CPU_KEY, 'Identifier');
  Fam := NumAfter(Ident, 'Family');
  Mdl := NumAfter(Ident, 'Model');
  Maker := RegStr(BIOS_KEY, 'SystemManufacturer');
  Model := RegStr(BIOS_KEY, 'SystemProductName');
  Board := RegStr(BIOS_KEY, 'BaseBoardProduct');

  GpuList := '';
  HasNv := False;
  if RegGetSubkeyNames(HKLM, GPU_CLASS, Keys) then
    for I := 0 to GetArrayLength(Keys) - 1 do
      if Length(Keys[I]) = 4 then
      begin
        D := RegStr(GPU_CLASS + '\' + Keys[I], 'DriverDesc');
        if (D <> '') and not Has(D, 'Basic') and not Has(D, 'Remote') and (Pos(D, GpuList) = 0) then
        begin
          if GpuList <> '' then
            GpuList := GpuList + ' + ';
          GpuList := GpuList + D;
          if Has(D, 'NVIDIA') or Has(D, 'GEFORCE') or Has(D, 'RTX') or Has(D, 'QUADRO') then
            HasNv := True;
        end;
      end;

  IsHp := Has(Maker, 'HP') or Has(Maker, 'HEWLETT');
  IsOmen := IsHp and (Has(Model, 'OMEN') or Has(Model, 'VICTUS'));

  // İşlemci ailesi: NEXUS.exe içindeki HwInfo.Detect ile aynı tablo.
  SmuSet := 0;
  SmuVerified := False;
  Aile := '';
  if Vendor = 'GenuineIntel' then
    Aile := 'Intel'
  else if Vendor = 'AuthenticAMD' then
  begin
    if (Fam = 25) and (Mdl >= 112) and (Mdl <= 127) then
    begin
      SmuSet := 2; SmuVerified := True;
      if Mdl >= 117 then Aile := 'Hawk Point' else Aile := 'Phoenix';
    end
    else if (Fam = 25) and (Mdl >= 64) and (Mdl <= 79) then begin SmuSet := 2; Aile := 'Rembrandt'; end
    else if (Fam = 23) and (Mdl = 144) then begin SmuSet := 2; Aile := 'Van Gogh'; end
    else if (Fam = 23) and (Mdl = 160) then begin SmuSet := 2; Aile := 'Mendocino'; end
    else if (Fam = 25) and (Mdl = 80) then begin SmuSet := 1; Aile := 'Cezanne'; end
    else if (Fam = 23) and ((Mdl = 96) or (Mdl = 104)) then
    begin
      SmuSet := 1;
      if Mdl = 96 then Aile := 'Renoir' else Aile := 'Lucienne';
    end
    else if (Fam = 23) and ((Mdl = 17) or (Mdl = 24) or (Mdl = 32)) then
    begin
      SmuSet := 1;
      if Mdl = 17 then Aile := 'Raven Ridge'
      else if Mdl = 32 then Aile := 'Dali'
      else Aile := 'Picasso';
    end
    else
      Aile := Format('AMD (%xh / %xh)', [Fam, Mdl]);
  end;
  PawnInstalled := ServiceExists('PawnIO');
end;

function HwSummary: String;
begin
  Result := CustomMessage('HwCpu') + ': ' + CpuName;
  if Aile <> '' then
    Result := Result + ' · ' + Aile;
  Result := Result + #13#10 + CustomMessage('HwPc') + ': ' + Trim(Maker + ' ' + Model);
  if Board <> '' then
    Result := Result + ' (' + Board + ')';
  Result := Result + #13#10 + CustomMessage('HwGpu') + ': ' + GpuList;
end;

function CompatText: String;
var
  S, Part: String;
begin
  S := HwSummary + #13#10#13#10;
  if SmuSet = 0 then
    S := S + '- ' + FmtMessage(CustomMessage('CmpSmuNo'), [Aile]) + #13#10
  else if SmuVerified then
    S := S + '- ' + FmtMessage(CustomMessage('CmpSmuOk'), [Aile]) + #13#10
  else
    S := S + '- ' + FmtMessage(CustomMessage('CmpSmuExp'), [Aile]) + #13#10;
  if HasNv then
    S := S + '- ' + CustomMessage('CmpNv') + #13#10
  else
    S := S + '- ' + CustomMessage('CmpNoNv') + #13#10;
  if IsOmen then
    S := S + '- ' + CustomMessage('CmpHp') + #13#10
  else if IsHp then
  begin
    Part := CustomMessage('CmpHpPart');
    S := S + '- ' + CustomMessage('CmpHp') + Part + #13#10;
  end
  else
    S := S + '- ' + CustomMessage('CmpNoHp') + #13#10;
  S := S + '- ' + CustomMessage('CmpAll') + #13#10#13#10 + CustomMessage('CompatHead');
  Result := S;
end;

function PawnStatusText: String;
begin
  if PawnInstalled then
    Result := CustomMessage('PawnAlready')
  else
  begin
    Result := FmtMessage(CustomMessage('PawnThisPc'), [Aile]) + ' ';
    if SmuSet = 0 then
      Result := Result + CustomMessage('PawnNotNeeded')
    else if SmuVerified then
      Result := Result + CustomMessage('PawnSupported')
    else
      Result := Result + CustomMessage('PawnExperimental');
  end;
end;

function SettingsDir: String;
begin
  Result := ExpandConstant('{userappdata}\NEXUS');
end;

function SettingsFile: String;
begin
  Result := SettingsDir + '\ayarlar.ini';
end;

function HasSettings: Boolean;
begin
  Result := FileExists(SettingsFile) or FileExists(ExpandConstant('{userappdata}\GHOST\ayarlar.ini'));
end;

function BackupDir: String;
begin
  Result := ExpandConstant('{commonappdata}\NEXUS');
end;

// Sistem yedeği henüz alınmamış: ilk kurulum.
function FirstBackup: Boolean;
begin
  Result := not FileExists(BackupDir + '\sistem_yedegi.txt');
end;

function FindOldDir: String;
var
  S: String;
begin
  Result := '';
  if (RegQueryStringValue(HKLM, UNINST_OLD, 'InstallLocation', S) or
      RegQueryStringValue(HKLM, UNINST_OLD + '_is1', 'InstallLocation', S) or
      RegQueryStringValue(HKLM32, UNINST_OLD, 'InstallLocation', S) or
      RegQueryStringValue(HKLM32, UNINST_OLD + '_is1', 'InstallLocation', S)) and (S <> '') and DirExists(S) then
    Result := RemoveBackslashUnlessRoot(S)
  else if FileExists(ExpandConstant('{commonpf64}\GHOST\GHOST.exe')) then
    Result := ExpandConstant('{commonpf64}\GHOST');
  // Yeni kurulum klasörüyle aynıysa taşınacak bir şey yok.
  if (Result <> '') and (CompareText(Result, RemoveBackslashUnlessRoot(WizardDirValue)) = 0) then
    Result := '';
end;

// ---- Sihirbaz ----

procedure UpdateCompDesc(Sender: TObject);
var
  I: Integer;
  Names: array[0..3] of String;
begin
  Names[0] := 'DescCore';
  Names[1] := 'DescPawnIO';
  Names[2] := 'DescLangs';
  Names[3] := 'DescAnime';
  I := WizardForm.ComponentsList.ItemIndex;
  if (I >= 0) and (I <= 3) then
  begin
    CompDesc.Caption := CustomMessage(Names[I]);
    if I = 1 then
      CompDesc.Caption := CompDesc.Caption + #13#10 + PawnStatusText;
  end
  else
    CompDesc.Caption := CustomMessage('DescPick');
end;

function DescForCaption(C: String): String;
begin
  Result := '';
  if C = CustomMessage('TaskAutostart') then Result := CustomMessage('DescAutostart')
  else if C = CustomMessage('TaskOmenKey') then Result := CustomMessage('DescOmenKey')
  else if C = CustomMessage('TaskDesktop') then Result := CustomMessage('DescDesktop')
  else if C = CustomMessage('TaskStartMenu') then Result := CustomMessage('DescStartMenu')
  else if C = CustomMessage('TaskKeep') then Result := CustomMessage('DescKeep');
end;

procedure UpdateTaskDesc(Sender: TObject);
var
  I: Integer;
  S: String;
begin
  I := WizardForm.TasksList.ItemIndex;
  S := '';
  if I >= 0 then
    S := DescForCaption(WizardForm.TasksList.ItemCaption[I]);
  if S = '' then
    S := CustomMessage('DescPick');
  TaskDesc.Caption := S;
end;

function MakeDesc(Parent: TWinControl; Below: TControl): TNewStaticText;
begin
  Result := TNewStaticText.Create(WizardForm);
  Result.Parent := Parent;
  Result.Left := Below.Left;
  Result.Width := Below.Width;
  Below.Height := Below.Height - ScaleY(64);
  Result.Top := Below.Top + Below.Height + ScaleY(8);
  Result.Height := ScaleY(56);
  Result.AutoSize := False;
  Result.WordWrap := True;
  Result.Anchors := [akLeft, akRight, akBottom];
  Result.Caption := CustomMessage('DescPick');
end;

function InitializeSetup: Boolean;
begin
  DetectHw;
  OldDir := '';
  Result := True;
  if not IsHp and not WizardSilent then
    Result := MsgBox(FmtMessage(CustomMessage('NotHpWarn'), [Trim(Maker + ' ' + Model)]), mbConfirmation, MB_YESNO) = IDYES;
end;

procedure InitializeWizard;
begin
  CompatPage := CreateOutputMsgMemoPage(wpLicense, CustomMessage('CompatTitle'), CustomMessage('CompatSub'), '', CompatText);
  CompDesc := MakeDesc(WizardForm.SelectComponentsPage, WizardForm.ComponentsList);
  WizardForm.ComponentsList.OnClick := @UpdateCompDesc;
  TaskDesc := MakeDesc(WizardForm.SelectTasksPage, WizardForm.TasksList);
  WizardForm.TasksList.OnClick := @UpdateTaskDesc;
end;

procedure CurPageChanged(CurPageID: Integer);
var
  I: Integer;
begin
  if CurPageID = wpSelectComponents then
  begin
    // PawnIO: desteklenmeyen işlemcide ya da zaten kuruluysa seçilemez.
    for I := 0 to WizardForm.ComponentsList.Items.Count - 1 do
      if WizardForm.ComponentsList.ItemCaption[I] = CustomMessage('CompPawnIO') then
      begin
        if (SmuSet = 0) or PawnInstalled then
        begin
          WizardForm.ComponentsList.Checked[I] := False;
          WizardForm.ComponentsList.ItemEnabled[I] := False;
        end;
      end;
    UpdateCompDesc(nil);
  end
  else if CurPageID = wpSelectTasks then
    UpdateTaskDesc(nil);
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo,
  MemoComponentsInfo, MemoGroupInfo, MemoTasksInfo: String): String;
var
  S: String;
begin
  OldDir := FindOldDir;
  S := MemoDirInfo + NewLine + NewLine;
  if MemoTypeInfo <> '' then S := S + MemoTypeInfo + NewLine + NewLine;
  if MemoComponentsInfo <> '' then S := S + MemoComponentsInfo + NewLine + NewLine;
  if MemoTasksInfo <> '' then S := S + MemoTasksInfo + NewLine + NewLine;
  S := S + CustomMessage('ReadyHw') + NewLine + Space + CpuName + NewLine + Space + Trim(Maker + ' ' + Model) + NewLine + NewLine;
  if OldDir <> '' then
    S := S + CustomMessage('ReadyMig') + NewLine + Space + OldDir + NewLine + NewLine;
  if HasSettings then
  begin
    S := S + CustomMessage('ReadySettings') + NewLine + Space;
    if WizardIsTaskSelected('keepsettings') then
      S := S + CustomMessage('ReadyKeep')
    else
      S := S + CustomMessage('ReadyReset');
    S := S + NewLine;
  end;
  Result := S;
end;

// ---- Kurulum adımları ----

procedure Status(Key: String);
begin
  WizardForm.StatusLabel.Caption := CustomMessage(Key);
end;

function OpenEventW(Access: LongWord; Inherit: LongInt; Name: String): THandle;
  external 'OpenEventW@kernel32.dll stdcall setuponly';
function SetEventH(H: THandle): LongInt;
  external 'SetEvent@kernel32.dll stdcall setuponly';
function CloseHandleH(H: THandle): LongInt;
  external 'CloseHandle@kernel32.dll stdcall setuponly';
function UnOpenEventW(Access: LongWord; Inherit: LongInt; Name: String): THandle;
  external 'OpenEventW@kernel32.dll stdcall uninstallonly';
function UnSetEventH(H: THandle): LongInt;
  external 'SetEvent@kernel32.dll stdcall uninstallonly';
function UnCloseHandleH(H: THandle): LongInt;
  external 'CloseHandle@kernel32.dll stdcall uninstallonly';

// NEXUS'a "düzgün kapan" de (fan, CPU/GPU sınırı, OC ve güç planı geri alınır), en çok 20 sn bekle.
// Olay yoksa NEXUS çalışmıyor ya da eski sürümdür; o zaman beklemeden dönülür.
function SignalExit(Send: Boolean): Boolean;
var
  H: THandle;
begin
  // $100002 = SYNCHRONIZE + EVENT_MODIFY_STATE
  if IsUninstaller then H := UnOpenEventW($100002, 0, 'NEXUS_Exit_v1')
  else H := OpenEventW($100002, 0, 'NEXUS_Exit_v1');
  Result := H <> 0;
  if not Result then Exit;
  if IsUninstaller then begin
    if Send then UnSetEventH(H);
    UnCloseHandleH(H);
  end else begin
    if Send then SetEventH(H);
    CloseHandleH(H);
  end;
end;

procedure CloseApp;
var
  I: Integer;
begin
  if not SignalExit(True) then begin
    Log('NEXUS cikis olayi yok (calismiyor ya da eski surum)');
    Exit;
  end;
  for I := 1 to 80 do begin
    Sleep(250);
    if not SignalExit(False) then begin
      Log('NEXUS duzgun kapandi (' + IntToStr(I * 250) + ' ms)');
      Exit;
    end;
  end;
  Log('NEXUS 20 sn icinde kapanmadi, zorla kapatilacak');
end;

procedure KillApp;
begin
  CloseApp;
  RunHidden('taskkill.exe', '/F /T /IM NEXUS.exe');
  RunHidden('taskkill.exe', '/F /T /IM GHOST.exe');
  RunHidden('taskkill.exe', '/F /T /IM OmenPerformans.exe');
  Sleep(800);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Status('StKill');
  KillApp;
  Result := '';
end;

procedure DelFile(F: String);
begin
  if FileExists(F) then
    DeleteFile(F);
end;

procedure RemoveOldShortcuts;
begin
  DelFile(ExpandConstant('{userdesktop}\GHOST.lnk'));
  DelFile(ExpandConstant('{userdesktop}\OMEN Performans.lnk'));
  DelFile(ExpandConstant('{commondesktop}\GHOST.lnk'));
  DelFile(ExpandConstant('{commondesktop}\OMEN Performans.lnk'));
  DelFile(ExpandConstant('{commonprograms}\GHOST.lnk'));
  DelFile(ExpandConstant('{commonprograms}\OMEN Performans.lnk'));
  // Eski kurulumun kullanıcı masaüstüne koyduğu kısayol; yenisi ortak masaüstüne konuyor.
  DelFile(ExpandConstant('{userdesktop}\NEXUS.lnk'));
end;

procedure MigrateOld;
begin
  RunHidden('schtasks.exe', '/delete /tn "OmenPerformans_Baslangic" /f');
  DelFile(ExpandConstant('{commonappdata}\NEXUS_kurulum_sid.txt'));
  // Aynı klasördeki eski adlı program dosyası (GHOST.exe -> NEXUS.exe).
  DelFile(ExpandConstant('{app}\GHOST.exe'));
  RemoveOldShortcuts;
  if OldDir = '' then
    OldDir := FindOldDir;
  if OldDir = '' then
    Exit;
  Status('StMig');
  if DelTree(OldDir, True, True, True) then
    Log('Eski kurulum silindi: ' + OldDir)
  else
    Log('Eski kurulum silinemedi: ' + OldDir);
  RegDeleteKeyIncludingSubkeys(HKLM, UNINST_OLD);
end;

// "anahtar=değer" satırlarından oluşan (bölümsüz) ayarlar.ini için.
procedure IniSet(var Lines: TArrayOfString; Key, Value: String);
var
  I, N: Integer;
begin
  N := GetArrayLength(Lines);
  for I := 0 to N - 1 do
    if CompareText(Copy(Trim(Lines[I]), 1, Length(Key) + 1), Key + '=') = 0 then
    begin
      Lines[I] := Key + '=' + Value;
      Exit;
    end;
  SetArrayLength(Lines, N + 1);
  Lines[N] := Key + '=' + Value;
end;

function B(V: Boolean): String;
begin
  if V then Result := '1' else Result := '0';
end;

procedure PrepareSettings;
var
  Lines: TArrayOfString;
  OldSet: String;
  Keep, Had: Boolean;
begin
  Status('StSettings');
  // Sessiz güncelleme (NEXUS_Guncelle) her zaman ayarları korur.
  Keep := WizardSilent or WizardIsTaskSelected('keepsettings');
  // Eski ad (GHOST) ile duran ayarları yeni klasöre taşı.
  OldSet := ExpandConstant('{userappdata}\GHOST');
  if DirExists(OldSet) and not DirExists(SettingsDir) then
    if RenameFile(OldSet, SettingsDir) then
      Log('Ayarlar GHOST klasorunden NEXUS klasorune tasindi')
    else
      Log('Ayarlar tasinamadi; program ilk acilista tasir');
  ForceDirectories(SettingsDir);
  // Klasör taşınamadıysa (ör. NEXUS klasörü zaten vardı) en azından ayar dosyası alınsın.
  if not FileExists(SettingsFile) and FileExists(OldSet + '\ayarlar.ini') then
    if CopyFile(OldSet + '\ayarlar.ini', SettingsFile, True) then
      Log('ayarlar.ini GHOST klasorunden kopyalandi');
  Had := FileExists(SettingsFile);
  if Had and not Keep then
  begin
    if RenameFile(SettingsFile, SettingsFile + '.yedek-' + GetDateTimeString('yyyymmdd-hhnnss', #0, #0)) then
    begin
      Log('Ayarlar yedeklendi ve sifirlandi');
      Had := False;
      // Programın kendi yedeği de kenara alınır; yoksa sıfırlanan ayarlar oradan geri gelebilir.
      if FileExists(SettingsDir + '\ayarlar.onceki') then
        RenameFile(SettingsDir + '\ayarlar.onceki', SettingsDir + '\ayarlar.onceki.yedek-' + GetDateTimeString('yyyymmdd-hhnnss', #0, #0));
    end
    else
      Log('Ayarlar yedeklenemedi');
  end;
  if not LoadStringsFromFile(SettingsFile, Lines) then
    SetArrayLength(Lines, 0);
  // Program ayar dosyasını UTF-8 BOM ile yazıyor; ilk satırdaki BOM anahtarı bozmasın.
  if (GetArrayLength(Lines) > 0) and (Copy(Lines[0], 1, 3) = #$EF#$BB#$BF) then
    Lines[0] := Copy(Lines[0], 4, Length(Lines[0]));
  // Sessiz güncellemede kullanıcının uygulamada seçtiği dil ve OMEN tuşu ayarına dokunulmaz.
  if not (Had and WizardSilent) then
  begin
    if WizardIsComponentSelected('langs') or (CustomMessage('AppLang') = 'tr') or (CustomMessage('AppLang') = 'en') then
      IniSet(Lines, 'lang', CustomMessage('AppLang'));
    IniSet(Lines, 'omenkey', B(WizardIsTaskSelected('omenkey')));
  end;
  // v2 / v4 işaretleri: başlangıç görevini kurulum hallettiyse program zorla kurmasın.
  // Görev kurulamadıysa v4=0 bırakılır; program ilk açılışta görevi kendisi kurar.
  IniSet(Lines, 'v2', '1');
  if TaskOk or not TaskWant then
    IniSet(Lines, 'v4', '1')
  else
    IniSet(Lines, 'v4', '0');
  if not SaveStringsToUTF8File(SettingsFile, Lines, False) then
    Log('ayarlar.ini yazilamadi');
end;

procedure InstallPawnIO;
var
  Rc: Integer;
begin
  if not WizardIsComponentSelected('pawnio') then
    Exit;
  if SmuSet = 0 then
  begin
    Log('PawnIO bu islemcide gerekmiyor (' + Aile + '): kurulmadi');
    Exit;
  end;
  if ServiceExists('PawnIO') then
  begin
    Log('PawnIO zaten kurulu');
    Exit;
  end;
  Status('StPawn');
  ExtractTemporaryFile('PawnIO_setup.exe');
  Rc := RunHidden(ExpandConstant('{tmp}\PawnIO_setup.exe'), '-install -silent');
  if (Rc = 0) or ServiceExists('PawnIO') then
  begin
    Log('PawnIO kuruldu');
    // Sürücüyü NEXUS kurdu: kaldırırken o da kaldırılır.
    SaveStringToFile(BackupDir + '\pawnio_nexus.flag', 'NEXUS', False);
  end
  else
  begin
    Log('PawnIO kurulamadi (' + IntToStr(Rc) + ')');
    if not WizardSilent then
      MsgBox(CustomMessage('PawnFail'), mbError, MB_OK);
  end;
end;

function XmlEsc(S: String): String;
begin
  Result := S;
  StringChangeEx(Result, '&', '&amp;', True);
  StringChangeEx(Result, '<', '&lt;', True);
  StringChangeEx(Result, '>', '&gt;', True);
  StringChangeEx(Result, '"', '&quot;', True);
end;

// Kurulum yönetici olarak çalışır; görev, oturumu açan asıl kullanıcının SID'iyle kaydedilmeli.
function CurrentUserSid: String;
var
  Rc, P: Integer;
  F, S: AnsiString;
  Path: String;
begin
  Result := '';
  Path := ExpandConstant('{tmp}\sid.txt');
  ExecAsOriginalUser(ExpandConstant('{cmd}'), '/c whoami /user /fo csv /nh > "' + Path + '"', '', SW_HIDE, ewWaitUntilTerminated, Rc);
  if not LoadStringFromFile(Path, F) then
    Exit;
  S := Trim(F);
  // "bilgisayar\kullanici","S-1-5-21-..."
  P := Pos('"S-1-', S);
  if P > 0 then
  begin
    S := Copy(S, P + 1, Length(S));
    P := Pos('"', S);
    if P > 0 then
      S := Copy(S, 1, P - 1);
    Result := S;
  end;
end;

procedure CreateStartupTask;
var
  Sid, Xml, XmlPath, Ps: String;
  Lines: TArrayOfString;
  Rc: Integer;
  Existed: Boolean;
begin
  Existed := (RunHidden('schtasks.exe', '/query /tn "NEXUS_Baslangic"') = 0) or
             (RunHidden('schtasks.exe', '/query /tn "GHOST_Baslangic"') = 0);
  TaskWant := WizardIsTaskSelected('autostart');
  // Sessiz güncellemede kullanıcının uygulamadaki "Windows ile başlat" seçimi korunur.
  if WizardSilent and HasSettings then
    TaskWant := Existed;
  TaskOk := False;
  if not TaskWant then
  begin
    RunHidden('schtasks.exe', '/delete /tn "NEXUS_Baslangic" /f');
    RunHidden('schtasks.exe', '/delete /tn "GHOST_Baslangic" /f');
    Exit;
  end;
  Status('StTask');
  Sid := CurrentUserSid;
  if Sid = '' then
    Sid := GetUserNameString;
  Xml :=
    '<Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">' + #13#10 +
    '  <RegistrationInfo><Description>NEXUS - oturum acilisinda tepside baslar</Description></RegistrationInfo>' + #13#10 +
    '  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>' + XmlEsc(Sid) + '</UserId><Delay>PT5S</Delay></LogonTrigger></Triggers>' + #13#10 +
    '  <Principals><Principal id="Author"><UserId>' + XmlEsc(Sid) + '</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>' + #13#10 +
    '  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>false</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings><AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><Hidden>false</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>4</Priority></Settings>' + #13#10 +
    '  <Actions Context="Author"><Exec><Command>' + XmlEsc(ExpandConstant('{app}\NEXUS.exe')) + '</Command><Arguments>--tray</Arguments></Exec></Actions>' + #13#10 +
    '</Task>';
  XmlPath := ExpandConstant('{tmp}\NEXUS_task.xml');
  SetArrayLength(Lines, 1);
  Lines[0] := Xml;
  SaveStringsToUTF8File(XmlPath, Lines, False);
  Ps := ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe');
  Rc := RunHidden(Ps, '-NoProfile -ExecutionPolicy Bypass -Command "try { Register-ScheduledTask -TaskName ''NEXUS_Baslangic'' -Xml (Get-Content -Raw -Encoding UTF8 -LiteralPath ''' + XmlPath + ''') -Force -ErrorAction Stop | Out-Null; exit 0 } catch { exit 1 }"');
  if Rc <> 0 then
    // Yedek yol: schtasks UTF-16 XML ister.
    Rc := RunHidden(Ps, '-NoProfile -ExecutionPolicy Bypass -Command "$x = [IO.File]::ReadAllText(''' + XmlPath + ''', [Text.Encoding]::UTF8); [IO.File]::WriteAllText(''' + XmlPath + '.u16'', $x, [Text.Encoding]::Unicode); schtasks.exe /create /tn ''NEXUS_Baslangic'' /xml ''' + XmlPath + '.u16'' /f; exit $LASTEXITCODE"');
  Log('NEXUS_Baslangic schtasks sonucu: ' + IntToStr(Rc));
  TaskOk := Rc = 0;
  // Eski adlı görev yalnızca yenisi kurulduktan sonra silinir.
  if TaskOk then
    RunHidden('schtasks.exe', '/delete /tn "GHOST_Baslangic" /f');
  if (Rc <> 0) and not WizardSilent then
    MsgBox(CustomMessage('TaskFail'), mbError, MB_OK);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
  begin
    // Dosyalar kopyalanmadan önce. Sistem koruması kapalıysa hemen başarısız olur ve kurulum sürer.
    if FirstBackup and (not WizardSilent) and WizardIsTaskSelected('restorepoint') then
    begin
      Status('StRestorePoint');
      Log('Geri yukleme noktasi: ' + IntToStr(RunHidden(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'),
        '-NoProfile -ExecutionPolicy Bypass -Command "try { Checkpoint-Computer -Description ''NEXUS kurulumu oncesi'' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop; exit 0 } catch { exit 1 }"')));
    end;
  end
  else if CurStep = ssPostInstall then
  begin
    // NEXUS ilk kez çalışmadan önceki sistem ayarları (güç planları, kayıt defteri, NVIDIA...).
    if FirstBackup then
    begin
      Status('StBackup');
      Log('Sistem yedegi: ' + IntToStr(RunHidden(ExpandConstant('{app}\NEXUS.exe'), '--yedek-al')));
    end;
    MigrateOld;
    CreateStartupTask;
    PrepareSettings;
    InstallPawnIO;
    // Kısayol simgelerini yenile.
    RunHidden(ExpandConstant('{sys}\ie4uinit.exe'), '-show');
  end;
end;

// ---- Kaldırma ----

// NEXUS güç planlarını sil; hâlâ etkinse önce Windows Dengeli'ye geç (etkin plan silinemez).
procedure RemovePlans;
var
  Active, Base: String;
  I: Integer;
begin
  Base := '6f4a1c00-0d1e-4b7a-9c3a-00000000000';
  if RegQueryStringValue(HKLM, 'SYSTEM\CurrentControlSet\Control\Power\User\PowerSchemes', 'ActivePowerScheme', Active) then
    if Pos(Base, Lowercase(Active)) = 1 then
      RunHidden('powercfg.exe', '/setactive 381b4222-f694-41f0-9685-ff5bb260df2e');
  for I := 1 to 9 do
    if (I <= 4) or (I = 9) then
      RunHidden('powercfg.exe', '/delete ' + Base + IntToStr(I));
end;

// NEXUS'un bütün sistem değişikliklerini kendi yedeğinden geri aldırır (uygulama dosyaları silinmeden önce).
procedure UndoSystem;
begin
  UndoRc := -1;
  if FileExists(ExpandConstant('{app}\NEXUS.exe')) then
  begin
    UninstallProgressForm.StatusLabel.Caption := CustomMessage('UnUndo');
    UndoRc := RunHidden(ExpandConstant('{app}\NEXUS.exe'), '--geri-al');
    Log('Geri alma sonucu: ' + IntToStr(UndoRc));
  end;
end;

function ManualText: String;
var
  Lines: TArrayOfString;
  I: Integer;
  F: String;
begin
  Result := '';
  F := ExpandConstant('{%TEMP}\NEXUS_elle.txt');
  if LoadStringsFromFile(F, Lines) then
    for I := 0 to GetArrayLength(Lines) - 1 do
      Result := Result + '- ' + Lines[I] + #13#10;
  DelFile(F);
end;

procedure RemovePawnIO;
var
  Exe: String;
  Mine: Boolean;
begin
  Exe := ExpandConstant('{commonpf}\PawnIO\uninstall.exe');
  if not FileExists(Exe) then
    Exit;
  Mine := FileExists(BackupDir + '\pawnio_nexus.flag');
  // NEXUS kurmadıysa (ya da bilinmiyorsa) başka programlar kullanıyor olabilir: sorulur, sessiz kaldırmada dokunulmaz.
  if not Mine then
  begin
    if UninstallSilent then
      Exit;
    if MsgBox(CustomMessage('UnPawn'), mbConfirmation, MB_YESNO or MB_DEFBUTTON2) <> IDYES then
      Exit;
  end;
  Log('PawnIO kaldirma: ' + IntToStr(RunHidden(Exe, '-uninstall -silent')));
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Manual: String;
begin
  if CurUninstallStep = usUninstall then
  begin
    CloseApp;
    RunHidden('taskkill.exe', '/F /T /IM NEXUS.exe');
    RunHidden('taskkill.exe', '/F /T /IM GHOST.exe');
    RunHidden('schtasks.exe', '/delete /tn "NEXUS_Baslangic" /f');
    RunHidden('schtasks.exe', '/delete /tn "GHOST_Baslangic" /f');
    RunHidden('schtasks.exe', '/delete /tn "OmenPerformans_Baslangic" /f');
    Sleep(500);
    UndoSystem;
    // Yedek: NEXUS.exe çalışamadıysa planlar yine de silinir.
    RemovePlans;
  end
  else if CurUninstallStep = usPostUninstall then
  begin
    DelFile(ExpandConstant('{commondesktop}\NEXUS.lnk'));
    DelFile(ExpandConstant('{commonprograms}\NEXUS.lnk'));
    DelFile(ExpandConstant('{commonappdata}\NEXUS_kurulum_sid.txt'));
    RegDeleteKeyIncludingSubkeys(HKLM, UNINST_OLD);
    DelFile(ExpandConstant('{%TEMP}\NEXUS_task.xml'));
    DelFile(ExpandConstant('{%TEMP}\NEXUS_guncelle.log'));
    RemovePawnIO;
    Manual := ManualText;
    if not UninstallSilent then
    begin
      if MsgBox(CustomMessage('UnDelAll'), mbConfirmation, MB_YESNO) = IDYES then
      begin
        DelTree(ExpandConstant('{userappdata}\NEXUS'), True, True, True);
        DelTree(ExpandConstant('{userappdata}\GHOST'), True, True, True);
      end;
      if Manual <> '' then
        MsgBox(CustomMessage('UnManual') + #13#10#13#10 + Manual, mbInformation, MB_OK);
    end;
    // Geri alma başarılıysa yedeğe artık gerek yok; değilse elle geri yüklenebilsin diye kalır.
    if UndoRc = 0 then
    begin
      DelTree(BackupDir, True, True, True);
      DelFile(ExpandConstant('{%TEMP}\NEXUS_geri_alma.txt'));
    end
    else if not UninstallSilent then
      MsgBox(CustomMessage('UnFail') + #13#10 + ExpandConstant('{%TEMP}\NEXUS_geri_alma.txt'), mbInformation, MB_OK);
  end;
end;
