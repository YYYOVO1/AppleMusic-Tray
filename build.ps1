$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$refs=foreach($name in 'UIAutomationClient','UIAutomationTypes','WindowsBase'){
    $assembly=Get-ChildItem "$env:WINDIR\Microsoft.NET\assembly\GAC_MSIL\$name" -Filter "$name.dll" -Recurse | Select-Object -First 1
    if(!$assembly){throw "Missing $name"}
    "/r:"+$assembly.FullName
}
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /out:MusicTray.exe $refs MusicTray.cs
if($LASTEXITCODE){throw 'MusicTray build failed'}
