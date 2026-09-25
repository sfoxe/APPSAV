<#
Simple PowerShell script to init git, create .gitignore, commit and push to GitHub.
Usage:
  .\create_and_push_github_fixed.ps1 -RepoUrl "https://github.com/YourUser/APPSAV.git" -Branch main
#>
param(
	[string]$RepoUrl,
	[string]$Branch = "main"
)

$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Set-Location $root
Write-Host "Working directory: $root"

$gitignorePath = Join-Path $root ".gitignore"
if (-not (Test-Path $gitignorePath)) {
	$gitignore = @(
		"bin/",
		"obj/",
		"*.user",
		"*.suo",
		".vs/",
		"app.db",
		"*.log",
		".vscode/"
	) -join "`n"
	Set-Content -Path $gitignorePath -Value $gitignore -Encoding UTF8
	Write-Host ".gitignore created"
} else {
	Write-Host ".gitignore already exists"
}

if (-not (Test-Path (Join-Path $root ".git"))) {
	Write-Host "Initializing local git repository..."
	# will call git via resolved path below
} else {
	Write-Host "Local git repository already present"
}

Write-Host "Adding files..."
# locate git executable
function Get-GitExePath {
	$cmd = Get-Command git -ErrorAction SilentlyContinue
	if ($cmd) { return $cmd.Source }
	try {
		$where = (where.exe git 2>$null)
		if ($where) { return $where -split "\r?\n" | Select-Object -First 1 }
	} catch {}
	$candidates = @(
		"C:\\Program Files\\Git\\cmd\\git.exe",
		"C:\\Program Files\\Git\\bin\\git.exe",
		"C:\\Program Files (x86)\\Git\\cmd\\git.exe"
	)
	foreach ($p in $candidates) { if (Test-Path $p) { return $p } }
	return $null
}

$gitExe = Get-GitExePath
if (-not $gitExe) {
	Write-Host "git not found in PATH. Please install Git for Windows or provide the path to git.exe."
	$provided = Read-Host "Enter full path to git.exe or press Enter to abort"
	if ([string]::IsNullOrWhiteSpace($provided)) { Write-Error "No git available. Aborting."; exit 1 }
	if (-not (Test-Path $provided)) { Write-Error "Provided path not found. Aborting."; exit 1 }
	$gitExe = $provided
}
Write-Host "Using git at: $gitExe"

& $gitExe init

& $gitExe add .

# Ensure app.db is not staged
try {
	$ls = & $gitExe ls-files --error-unmatch "app.db" 2>$null
	if ($ls) {
		Write-Host "app.db is staged; removing from index"
		& $gitExe rm --cached app.db
	}
} catch {}

$commitMsg = "Initial commit - APPSAV WinForms SQLite"
try {
	$changes = & $gitExe status --porcelain
} catch { $changes = $null }
if ([string]::IsNullOrWhiteSpace($changes)) {
	Write-Host "No changes to commit"
} else {
	& $gitExe commit -m $commitMsg
}

if (-not $RepoUrl) {
	$RepoUrl = Read-Host "Enter remote repo URL (e.g. https://github.com/YourUser/APPSAV.git)"
}

if ($RepoUrl) {
	try { $existing = & $gitExe remote } catch { $existing = @() }
	if ($existing -notcontains "origin") {
		& $gitExe remote add origin $RepoUrl
		Write-Host "Added remote origin: $RepoUrl"
	} else {
		Write-Host "Remote origin already exists"
	}

	Write-Host "Setting main branch to '$Branch' and pushing..."
	& $gitExe branch -M $Branch
	& $gitExe push -u origin $Branch
	Write-Host "Push finished"
} else {
	Write-Host "No remote URL provided; skipping push"
}

Write-Host "Done. Check your GitHub repository."
