Plan d'implémentation — Orders Management App

Objectif : créer une API .NET (`OrdersManager`) et une UI React (frontend) pour gérer des commandes en mémoire.

Étapes (ordre d'exécution recommandé) :

- 1. Préparation et conventions
- Créer deux dossiers racines : `OrdersManager` et `frontend`.
- Documenter rapidement l'arborescence et les commandes d'exécution dans `README.md`.

2. Backend (.NET)
- Initialiser le projet Web API : `dotnet new web -o OrdersManager` (Target: net10.0).
- Ajouter le package `FluentValidation.AspNetCore`.
- Créer le modèle `Order` avec les champs : `Id` (Guid), `ClientName` (string), `Amount` (decimal), `Status` (enum: Pending, Completed, Canceled).
- Implémenter un repository en mémoire `IOrderRepository` + `InMemoryOrderRepository` (CRUD minimal : GetAll, Add, UpdateStatus, Delete, Get).
- Ajouter `OrderValidator` (FluentValidation) : valider `ClientName` non vide, `Amount > 0`.
- Implémenter `OrdersController` avec endpoints :
  - `GET /api/orders` -> liste
  - `POST /api/orders` -> ajoute (valider via FluentValidation)
  - `PUT /api/orders/{id}` -> modifie le statut (payload minimal `{ "status": "Completed" }`)
  - `DELETE /api/orders/{id}` -> supprime
- Configurer CORS pour permettre le frontend local.
- Ajouter des réponses HTTP correctes : 201 pour POST, 204 pour PUT/DELETE, 404 si id non trouvé, 400 pour validation.

3. Tests unitaires (Backend)
- Créer un projet de tests `OrdersManager.Tests` (xUnit).
- Tester le `OrderValidator` : cas valides et invalides.
- (Optionnel) Tests pour `InMemoryOrderRepository` comportements CRUD.

4. Frontend (React + Vite)
- Initialiser un projet Vite React dans `frontend`.
- Installer dépendances : `axios`, `bootstrap` (ou Material UI si préféré).
- Structure minimale : `src/App.jsx`, `src/main.jsx`, `src/components/OrderForm.jsx`, `src/components/OrdersTable.jsx`.
- Fonctions requises :
  - Récupérer et afficher la liste (`useEffect`, `useState`).
  - Ajouter une commande via formulaire (validation côté client basique : nom non vide, montant > 0).
  - Changer le statut (boutons) en appelant `PUT /api/orders/{id}`.
  - Supprimer une commande (appel `DELETE`).
  - Afficher les erreurs d'API et de validation.
- Utiliser `useMemo` pour mémoriser la liste transformée si nécessaire.

5. Intégration et variables
- Documenter la variable d'environnement `VITE_API_URL` pour la base de l'API (ex : `http://localhost:5000/api`).
- Vérifier que `OrdersManager` écoute sur un port cohérent (documenter), et que CORS autorise le frontend.

6. Documentation & instructions
- `README.md` à la racine : instructions pour lancer `OrdersManager` et `frontend`.
- `OrdersManager/README.md` et `frontend/README.md` détaillant étapes spécifiques (`dotnet restore`, `dotnet run`, `npm install`, `npm run dev`).
- Indiquer comment lancer les tests (`dotnet test` dans `OrdersManager.Tests`).

7. Livraison & checklist
- Vérifier que :
  - Tous les endpoints fonctionnent avec Postman/curl.
  - La validation empêche l'ajout de commandes invalides.
  - Les actions UI déclenchent les appels API attendus.
  - Les tests unitaires passent localement.

- Livrables attendus
- Dossier `OrdersManager` (code source Web API + tests)
- Dossier `frontend` (code source React + package.json)
- `README.md` racine avec instructions d'exécution

Important : 
- Développe l'UI avec la librairie `Material UI` pour l'UI.
- Préfère le port par défaut de Kestrel.
- I would like you to respect the rule one class = one file. 
- The project has to be developed in the spirit of Domain Driven Development for code architecture.