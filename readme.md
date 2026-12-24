# MédiLabo

Application web qui aide les médecins à repérer les patients exposés au diabète de type 2. Elle affiche la fiche d'un patient, l'historique de ses notes médicales et un niveau de risque calculé à partir des deux.

Projet réalisé en microservices avec ASP.NET Core, Blazor, Ocelot, SQL Server, MongoDB et Docker.

## Architecture

Le navigateur ne parle qu'au front. Le front ne connaît que la gateway, qui transmet chaque demande au bon service.

| Service | Rôle | Réseau Docker | Adresse depuis le PC |
|---|---|---|---|
| `front` | interface Blazor | `avant` | `http://localhost:8080` |
| `gateway` | passerelle Ocelot, entrée unique de l'API | `avant` et `arriere` | `http://localhost:8081` |
| `patients` | API des patients | `arriere` | aucune |
| `notes` | API des notes du médecin | `arriere` | aucune |
| `risque` | API du niveau de risque, sans base : interroge `patients` et `notes` | `arriere` | aucune |
| `sqlserver` | base des patients (SQL Server) | `arriere` | aucune |
| `mongo` | base des notes (MongoDB) | `arriere` | aucune |

La gateway est le seul service présent sur les deux réseaux : le front ne peut joindre directement ni les autres services, ni les bases. Les deux ports ouverts ne sont accessibles que depuis le PC qui lance l'application (`127.0.0.1`).

La bibliothèque `MediLabo.Authentification`, partagée par `patients`, `notes` et `risque`, vérifie le compte de l'utilisateur à chaque appel.

## Lancer l'application avec Docker

**Prérequis :** Docker Desktop démarré, un processeur x86-64 (l'image de SQL Server n'existe pas pour ARM), les ports 8080 et 8081 libres.

1. Récupérer le code :

   ```
   git clone https://github.com/domblocs-dev/Projet10-MediLabo.git
   cd Projet10-MediLabo
   ```

2. Créer le fichier des mots de passe à partir du modèle (commande valable dans PowerShell et dans Bash) :

   ```
   cp .env.exemple .env
   ```

3. Ouvrir `.env` et donner une valeur à ses cinq variables :

   | Règle | Détail |
   |---|---|
   | Longueur | 16 caractères au moins |
   | Contenu | au moins une majuscule, une minuscule et un chiffre |
   | Caractères permis | lettres et chiffres seulement |
   | Exception | `ORGANISATEUR_MOT_DE_PASSE` contient en plus au moins un `_` |

   Le fichier `.env` n'est jamais versionné.

4. Construire les images et démarrer les sept conteneurs :

   ```
   docker compose up -d
   ```

   Le premier lancement télécharge les images de base : il est nettement plus long que les suivants.

5. Ouvrir `http://localhost:8080` et se connecter avec le nom `organisateur` et le mot de passe choisi pour `ORGANISATEUR_MOT_DE_PASSE`.

Les tables, les quatre patients de test et leurs notes sont créés automatiquement au premier démarrage.

### Commandes utiles

| Commande | Effet |
|---|---|
| `docker compose ps` | affiche l'état des conteneurs |
| `docker compose logs patients` | affiche le journal d'un service |
| `docker compose up -d --build` | reconstruit les images après une modification du code |
| `docker compose stop` | arrête les conteneurs, les données restent |
| `docker compose down` | supprime les conteneurs, les données restent |
| `docker compose down -v` | supprime les conteneurs **et les données** |

**Si le premier démarrage échoue à cause d'un mot de passe refusé :** corriger `.env`, puis lancer `docker compose down -v` avant de recommencer. Les bases enregistrent leurs mots de passe une seule fois, à leur création.

## Vérifier que tout fonctionne

Les quatre patients de test doivent afficher ces niveaux de risque :

| Patient | Date de naissance | Genre | Risque affiché |
|---|---|---|---|
| TestNone | 31/12/1966 | F | None |
| TestBorderline | 24/06/1945 | M | Borderline |
| TestInDanger | 18/06/2004 | M | In Danger |
| TestEarlyOnset | 28/06/2002 | F | Early onset |

L'API se teste aussi sans le front, avec un outil comme Postman et une authentification de type Basic :

| Requête `GET` | Compte | Réponse attendue |
|---|---|---|
| `http://localhost:8081/api/patients` | aucun | 401 |
| `http://localhost:8081/api/patients/99` | `organisateur` | 404 |
| `http://localhost:8081/api/risques/4` | `organisateur` | 200, `{"patId":4,"niveau":"EarlyOnset"}` |

## Un piège rencontré : le script de Blazor absent de l'image

L'image du front se construisait sans erreur, mais le script `blazor.web.js` répondait 404. En .NET 10, ce script vient d'un paquet que le SDK n'ajoute que s'il voit des pages `.razor` au moment du `restore`. Or le Dockerfile copie d'abord le seul fichier `.csproj`, pour profiter du cache.

Solution : ne pas utiliser `--no-restore` dans la commande `dotnet publish`. La restauration est alors refaite, cette fois avec les pages.

## Limites de cette preuve de concept

| Aujourd'hui | En production |
|---|---|
| HTTP sans chiffrement, entre le navigateur et le front comme entre les services | HTTPS, avec de vrais certificats |
| Authentification Basic : le nom et le mot de passe voyagent à chaque requête ; le cookie du front les contient, chiffrés | un jeton signé, à durée limitée |
| La clé qui chiffre le cookie de connexion est rangée dans le conteneur du front : quand il est recréé, elle est perdue et il faut se reconnecter | une clé conservée hors du conteneur et protégée par un certificat |
| Mots de passe en variables d'environnement, lisibles avec `docker inspect` | un coffre de secrets |
| Mots de passe des bases fixés au premier démarrage : modifier `.env` ensuite ne les change pas | les changer dans la base, puis dans la configuration |
| SQL Server en édition Developer, réservée au développement et aux tests | l'édition Express, gratuite et limitée à 50 Go par base, ou PostgreSQL, libre : seul le service `patients` serait à adapter |
| Migrations de la base appliquées au démarrage de `patients` : prévu pour un seul exemplaire du service | une étape de déploiement séparée |
| Pendant les premières secondes, `risque` peut répondre 502, le temps que `patients` et `notes` démarrent | un contrôle de santé sur chaque service |

## Suggestions Green Code

Le Green Code consiste à rendre le même service avec moins de ressources : calcul, mémoire, données échangées. Les suggestions ci-dessous partent de mesures ; elles ne sont pas appliquées dans cette preuve de concept.

### Ce que l'application consomme

Mesures faites sur un seul PC, avec les sept conteneurs démarrés :

| Mesure | Résultat |
|---|---|
| Affichage d'une fiche patient, de l'envoi de la requête à la réception de la page | environ 0,5 s |
| Temps de processeur des cinq services .NET pour une fiche | environ 0,56 s, dont 0,5 s pour vérifier cinq fois le mot de passe |
| Contrôles de santé des deux bases, toutes les 30 s, même sans utilisateur | environ 1 s de processeur à chaque fois, soit 49 minutes par jour |
| Mémoire occupée | SQL Server 1,9 Go, MongoDB 0,4 Go, les cinq services .NET 0,5 Go au total |

### Suggestions, de la plus utile à la moins utile

| Suggestion | Gain | Contrepartie |
|---|---|---|
| Une fois les bases démarrées, contrôler leur santé toutes les 5 minutes au lieu de toutes les 30 secondes (`interval: 5m`) | environ 5 minutes de processeur par jour au lieu de 49 | une base en panne est signalée plus tard |
| Vérifier le mot de passe une seule fois, à la connexion, puis utiliser un jeton signé à durée limitée | environ 0,5 s de processeur en moins par fiche | un service qui délivre les jetons, à créer et à protéger |
| Lire le dossier une seule fois par fiche : aujourd'hui, la page lit le patient et ses notes, puis `risque` les relit. `risque` pourrait les renvoyer avec le niveau | 4 requêtes HTTP au lieu de 8 | `risque` ne renvoie plus seulement un niveau : les services sont plus liés |
| Afficher la liste des patients par pages de 50 | aucun avec 4 patients ; avec 10 000, une page d'environ 8 Ko au lieu de 1,5 Mo (estimation) | une navigation entre les pages |
| Publier `patients` pour Linux seulement, sans les bibliothèques prévues pour Windows et macOS | 53 Mo de fichiers au lieu de 81 Mo dans l'image | aucune ici : l'image ne fonctionne que sous Linux |
| Retirer le script `blazor.web.js` | 48 Ko en moins, à la première visite seulement : le navigateur le garde ensuite en cache | la page entière est rechargée à chaque clic |

Le hachage lent du mot de passe n'est pas un gaspillage : il protège les mots de passe si la base des comptes est volée. Le jeton signé évite seulement de le répéter.

### Déjà en place

- Les pages sont produites par le serveur, sans connexion permanente avec le navigateur.
- Les listes sont lues avec `AsNoTracking()` : pour 10 000 patients, 4,2 Mo de mémoire au lieu de 9,4 Mo (essai séparé, en mémoire).
- Un index sur `patId` évite de parcourir toutes les notes pour trouver celles d'un patient.
- Les images Docker sont construites en deux étapes : le SDK n'est pas dans l'image finale.
- La feuille de style pèse 1,8 Ko, sans bibliothèque graphique.
