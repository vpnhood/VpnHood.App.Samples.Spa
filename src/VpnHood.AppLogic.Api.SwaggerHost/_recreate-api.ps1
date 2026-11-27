$curDir = $PSScriptRoot;

# variables
$projectFile="$curDir/VpnHood.AppLogic.Api.SwaggerHost.csproj";
$namespace = "VpnHood.Client.Api";
$nswagFile = "$curDir/VpnHood.Client.Api.nswag";
$noBuild = $false;

# the SPA beside this host is the one consumer of the client, so NSwag writes it there
$outputFile = [System.IO.Path]::GetFullPath("$curDir/../VpnHood.AppUi.Presentation.Classic.Spa/src/services/VpnHood.Client.Api.ts");

# run; nswag is a local dotnet tool, so it must run from the manifest root (./.config)
$variables="/variables:namespace=$namespace,output=$outputFile,projectFile=$projectFile,nobuid=$noBuild";
Push-Location $curDir;
try {
	dotnet tool restore;
	if ($LASTEXITCODE -ne 0) { throw "dotnet tool restore failed."; }
	# NSwag's own build reports no failure: it reads the host's last build and says Done, so a client
	# made after a pin that broke the host is the old one. Build here, and stop on a failure.
	dotnet build $projectFile;
	if ($LASTEXITCODE -ne 0) { throw "The Swagger host does not build."; }
	dotnet tool run nswag run $nswagFile $variables;
	if ($LASTEXITCODE -ne 0) { throw "nswag generation failed."; }
}
finally {
	Pop-Location;
}

# NSwag copies the C# doc comments as they are, so a */ in one, as in the automatic location's */*, ends
# its comment early and the client does not parse: within a comment's line, such a */ is written *\/.
$client = [System.IO.File]::ReadAllText($outputFile);
$client = [regex]::Replace($client, '(?m)^(?<open>[ \t]*/\*\*)(?<body>.*)(?<close>\*/\r?)$', {
	param($m)
	$m.Groups['open'].Value + $m.Groups['body'].Value.Replace('*/', '*\/') + $m.Groups['close'].Value
});
[System.IO.File]::WriteAllText($outputFile, $client, [System.Text.UTF8Encoding]::new($false));
Write-Host "The SPA's client is made. $outputFile";
