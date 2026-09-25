Note : cette application est configurée pour utiliser SQLite uniquement.

Fichiers importants
- Base SQLite : app.db — créée automatiquement au premier lancement dans le dossier de sortie (ex : bin\Debug\net8.0-windows\app.db).

Ouvrir/inspecter la base (optionnel)
- Utilisez DB Browser for SQLite (https://sqlitebrowser.org/) pour ouvrir app.db.
- Ou utilisez sqlite3 en ligne de commande :

  sqlite3 "path\to\app.db" ".tables"

Lancement de l'application
- Depuis Visual Studio : ouvrez APPSAV.slnx et appuyez sur F5.
- Depuis PowerShell : dotnet run --project APPSAV\APPSAV.csproj

Gestion des comptes admin
- Par défaut un compte superadmin est créé si aucun admin n'existe : superadmin@local / admin123
- Utilisez le panneau administrateur pour promouvoir/démotionner des comptes, réinitialiser des mots de passe ou recréer un utilisateur.

Si vous souhaitez que j'ajoute appsettings.json pour centraliser la configuration SQLite, dites-le et je l'ajoute.
