# Graph Report - CarSwipe  (2026-12-13)

## Corpus Check
- Corpus is ~4,260 words - fits in a single context window. You may not need a graph.

## Summary
- 219 nodes · 320 edges · 11 communities (9 shown, 2 thin omitted)
- Extraction: 98% EXTRACTED · 2% INFERRED · 0% AMBIGUOUS · INFERRED: 5 edges (avg confidence: 0.83)
- Token cost: 47,582 input · 0 output

## Community Hubs (Navigation)
- Car Entity Model
- Frontend Tooling & Deps
- EF Core DbContext
- Data Transfer Objects
- React App & Login
- API Controllers Layer
- Launch Settings
- Auth & Cars Endpoints
- Backend Project & Packages
- Model Files Namespace
- Vite Template Docs

## God Nodes (most connected - your core abstractions)
1. `Car` - 27 edges
2. `CarSwipeContext` - 18 edges
3. `User` - 18 edges
4. `Message` - 15 edges
5. `CarDTO` - 12 edges
6. `Swipe` - 12 edges
7. `CarSwipe.API.Models` - 9 edges
8. `CarImage` - 9 edges
9. `AuthController` - 8 edges
10. `CarsController` - 7 edges

## Surprising Connections (you probably didn't know these)
- `index.html (CarSwipe entry page)` --implements--> `React + Vite Template`  [INFERRED]
  Frontend/index.html → Frontend/README.md
- `AuthController` --references--> `CarSwipeContext`  [EXTRACTED]
  Backend/CarSwipe.API/CarSwipe.API/Controllers/AuthController.cs → Backend/CarSwipe.API/CarSwipe.API/Models/CarSwipeContext.cs
- `CarsController` --references--> `CarSwipeContext`  [EXTRACTED]
  Backend/CarSwipe.API/CarSwipe.API/Controllers/CarsController.cs → Backend/CarSwipe.API/CarSwipe.API/Models/CarSwipeContext.cs
- `Car` --references--> `CarImage`  [EXTRACTED]
  Backend/CarSwipe.API/CarSwipe.API/Models/Car.cs → Backend/CarSwipe.API/CarSwipe.API/Models/CarImage.cs
- `Car` --references--> `Message`  [EXTRACTED]
  Backend/CarSwipe.API/CarSwipe.API/Models/Car.cs → Backend/CarSwipe.API/CarSwipe.API/Models/Message.cs

## Import Cycles
- None detected.

## Communities (11 total, 2 thin omitted)

### Community 0 - "Car Entity Model"
Cohesion: 0.06
Nodes (34): Car, Ar, CarId, CarImages, Evjarat, Futasteljesitmeny, Karosszeria, Leiras (+26 more)

### Community 1 - "Frontend Tooling & Deps"
Cohesion: 0.09
Nodes (28): devDependencies, eslint@^10.14.0, @eslint/js@^10.0.1, eslint-plugin-react-hooks@^7.1.1, eslint-plugin-react-refresh@^0.5.7, globals@^17.13.0, @types/react@^19.3.0, @types/react-dom@^19.3.0 (+20 more)

### Community 2 - "EF Core DbContext"
Cohesion: 0.08
Nodes (22): CarImage, Car, CarId, FilePath, ImageId, SortOrder, CarSwipeContext, CarImages (+14 more)

### Community 3 - "Data Transfer Objects"
Cohesion: 0.09
Nodes (19): CarDTO, Ar, Evjarat, Futasteljesitmeny, Karosszeria, Leiras, Marka, Model (+11 more)

### Community 4 - "React App & Login"
Cohesion: 0.16
Nodes (12): index.html (CarSwipe entry page), #root mount div, dependencies, react@^19.3.1, react-dom@^19.3.1, API_URL, App(), CarSwipeIcon.png favicon (+4 more)

### Community 5 - "API Controllers Layer"
Cohesion: 0.17
Nodes (3): MessagesController, SwipesController, CarSwipe.API.Controllers

### Community 6 - "Launch Settings"
Cohesion: 0.12
Nodes (17): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, launchUrl, applicationUrl (+9 more)

### Community 8 - "Backend Project & Packages"
Cohesion: 0.18
Nodes (9): net10.0, BCrypt.Net-Next (4.2.0), Microsoft.AspNetCore.Authentication.JwtBearer (10.0.14), Microsoft.AspNetCore.OpenApi (10.0.14), Microsoft.EntityFrameworkCore.Tools (9.0.23), MySqlConnector (2.6.2), Pomelo.EntityFrameworkCore.MySql (9.0.0), Scalar.AspNetCore (3.2.0) (+1 more)

### Community 10 - "Vite Template Docs"
Cohesion: 0.40
Nodes (4): Frontend README (React + Vite), React + Vite Template, @vitejs/plugin-react (Oxc), @vitejs/plugin-react-swc (SWC)

## Knowledge Gaps
- **76 isolated node(s):** `net10.0`, `BCrypt.Net-Next (4.2.0)`, `Microsoft.AspNetCore.Authentication.JwtBearer (10.0.14)`, `Microsoft.AspNetCore.OpenApi (10.0.14)`, `Microsoft.EntityFrameworkCore.Tools (9.0.23)` (+71 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 111 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **2 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Car` connect `Car Entity Model` to `Model Files Namespace`, `EF Core DbContext`, `Auth & Cars Endpoints`?**
  _High betweenness centrality (0.126) - this node is a cross-community bridge._
- **What connects `net10.0`, `BCrypt.Net-Next (4.2.0)`, `Microsoft.AspNetCore.Authentication.JwtBearer (10.0.14)` to the rest of the system?**
  _76 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Car Entity Model` be split into smaller, more focused modules?**
  _Cohesion score 0.06190476190476191 - nodes in this community are weakly interconnected._
- **Why does `CarSwipeContext` connect `EF Core DbContext` to `Car Entity Model`, `Model Files Namespace`, `Auth & Cars Endpoints`?**
  _High betweenness centrality (0.097) - this node is a cross-community bridge._
- **Should `Frontend Tooling & Deps` be split into smaller, more focused modules?**
  _Cohesion score 0.09462365591397849 - nodes in this community are weakly interconnected._
- **Why does `User` connect `Car Entity Model` to `Model Files Namespace`, `EF Core DbContext`, `Auth & Cars Endpoints`?**
  _High betweenness centrality (0.070) - this node is a cross-community bridge._
- **Should `EF Core DbContext` be split into smaller, more focused modules?**
  _Cohesion score 0.082010582010582 - nodes in this community are weakly interconnected._