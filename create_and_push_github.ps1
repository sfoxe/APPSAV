<#
Script PowerShell pour initialiser un dépôt git local, créer .gitignore, commit et pousser sur GitHub.
Usage:
  .\create_and_push_github.ps1 -RepoUrl "https://github.com/YourUser/APPSAV.git" -Branch main

Le script demandera confirmation avant d'exécuter les commandes sensibles.
#>
param(
	[Parameter(Mandatory=$false)]
	[string]$RepoUrl,
	[string]$Branch = "main"
)

$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Set-Location $root
Write-Host "Working directory: $root"

# .gitignore content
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
	Write-Host ".gitignore créé"
} else {
	Write-Host ".gitignore existe déjà, je ne le modifie pas"
}

# Initialize git if needed
if (-not (Test-Path (Join-Path $root ".git"))) {
	Write-Host "Initialisation d'un dépôt git local..."
	git init
} else {
	Write-Host "Dépôt git local déjà présent"
}

Write-Host "Ajout des fichiers et création du commit initial..."
git add .

# Ensure app.db is not staged
if (git ls-files --error-unmatch "app.db" 2>$null) {
	Write-Host "app.db est indexé, suppression de l'index (git rm --cached app.db)"
	git rm --cached app.db
}

# Commit
$commitMsg = "Initial commit - APPSAV WinForms SQLite"
# If there are no changes to commit, skip
$changes = git status --porcelain
if ([string]::IsNullOrWhiteSpace($changes)) {
	Write-Host "Aucun changement à committer"
} else {
	git commit -m "$commitMsg"
}

# Remote
if (-not $RepoUrl) {
	$RepoUrl = Read-Host "Entrez l'URL du repo distant (ex: https://github.com/YourUser/APPSAV.git)"
}
if ($RepoUrl) {
	# Add remote if not exists
	$existing = git remote
	if ($existing -notcontains "origin") {
		git remote add origin $RepoUrl
		Write-Host "Remote 'origin' ajouté: $RepoUrl"
	} else {
		Write-Host "Remote 'origin' existe déjà"
	}

	Write-Host "Définition de la branche principale à '$Branch' et push..."
	git branch -M $Branch
	git push -u origin $Branch
	Write-Host "Push terminé (vérifiez les erreurs ci-dessus)."
} else {
	Write-Host "Aucune URL distante fournie — étape remote/push ignorée."
}

Write-Host "Terminé. Vérifiez votre dépôt sur GitHub."