# CineStore

Projet ASP.NET Core MVC 8.0 réalisé dans le cadre du TP Frameworks de développement web.

## Fonctionnalités
L'application permet de gérer un catalogue de films et de genres, ainsi qu'une base de clients avec leurs abonnements. Un système de panier est intégré pour simuler des achats. Les données sont persistées dans SQL Server avec un historique d'audit automatique et une initialisation via fichiers JSON. L'authentification est gérée par Identity.

## Installation
1. Lancer la base de données : `docker-compose up -d`
2. Appliquer les migrations : `dotnet ef database update`
3. Lancer l'application : `dotnet run --project CineStore`

## Remarques
Pour ce projet, si vous examinez les services, vous remarquerez qu'ils ne font que déléguer les appels aux repositories. Il serait plus intelligent de les supprimer alors, non ? Non, il est normal de les voir de cette façon aux premiers stades du développement, mais si l'on progresse, les potentielles fonctionnalités de caching et de logging seront facilement injectées dans les services.

Une meilleure conception serait une qui combine le Customer et l'ApplicationUser, car ils représentent la même chose. Une référence de l'un vers l'autre peut suffire, mais d'un point de vue architectural, il serait mieux, à mon avis, de les fusionner.