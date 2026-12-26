Set-Location $PSScriptRoot
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -i Setup.sql
if($LASTEXITCODE){throw 'SQL setup failed'}
dotnet build ../SoumaPrinter.slnx
if($LASTEXITCODE){throw 'Build failed'}
$workers=@()
try{
 foreach($name in 'BankService','Service'){
 $workers+=Start-Process dotnet -ArgumentList "$name/bin/Debug/net11.0/SoumaPrinter.$name.dll" -WindowStyle Hidden -PassThru
 }
 Set-Location Web
 dotnet bin/Debug/net11.0/SoumaPrinter.Web.dll
}finally{foreach($worker in $workers){if(!$worker.HasExited){$worker.Kill()}}}

