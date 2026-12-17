# Gestor de Campanyes de Màrqueting

API REST en .NET 10 i frontend en Angular per crear, activar, pausar i monitoritzar campanyes publicitàries amb control de pressupost.

## 🛠 Com executar el projecte

Guia completa per a un ordinador nou, des de la descàrrega fins a tenir l'aplicació funcionant.

### Pas 1. Instal·lar les eines

| Eina | Versió | Descàrrega | Comprovació |
|---|---|---|---|
| .NET SDK | 10 | https://dotnet.microsoft.com/es-es/download | ` Descarregar la versió 10 dotnet --version` |
| Node.js (inclou npm) | 22.22.3+ o 24.15+ | https://nodejs.org | `node --version` |
| Git (opcional) | Qualsevol | https://git-scm.com/downloads | `git --version` |

No cal instal·lar Angular CLI, SQLite ni cap base de dades. Després d'instal·lar les eines, obre una terminal nova.

### Pas 2. Descarregar el projecte

**Amb Git:**

```bash
git clone https://github.com/adriatech1/Campanyes-Marketing.git
cd Campanyes-Marketing
```

**Sense Git:** a https://github.com/adriatech1/Campanyes-Marketing clica **Code > Download ZIP**, descomprimeix-lo i obre una terminal dins de la carpeta on hi ha `backend` i `frontend`.

### Pas 3. Arrencar el backend

Des de la carpeta del projecte:

```bash
dotnet run --project backend/Campanyes.Api --urls http://localhost:5080
```

La primera vegada triga una mica perquè descarrega els paquets. Està llest quan apareix `Now listening on: http://localhost:5080`.

**No tanquis aquesta terminal.**

### Pas 4. Comprovar el backend

Obre http://localhost:5080/campaigns al navegador. Has de veure `[]` (cap campanya encara). La base de dades SQLite s'ha creat sola.

### Pas 5. Arrencar el frontend

Obre una **segona terminal** a la carpeta del projecte:

```bash
cd frontend
npm install
npm start
```

Està llest quan apareix `http://localhost:4200`. **No tanquis aquesta terminal.**

### Pas 6. Utilitzar l'aplicació

1. Obre http://localhost:4200
2. Omple el nom, el pressupost (per exemple `100`), una data d'inici **anterior a ara** i una data de fi **futura**
3. Clica **Crear campanya**: apareix en estat `ESBORRANY`
4. Clica **Activar**: passa a `ACTIVA`
5. Escriu `40` i clica **Consumir**: mostra `40 € / 100 €`
6. Escriu `60` i clica **Consumir**: arriba a `100 € / 100 €` i passa sola a `FINALITZADA`
7. Utilitza el desplegable per filtrar les campanyes per estat

### Pas 7. Aturar o reiniciar

- Per aturar l'aplicació, prem `Ctrl+C` a cada terminal.
- Per tornar-la a arrencar, repeteix els passos 3 i 5 (ja no cal `npm install`).
- Per buidar la base de dades, atura el backend, esborra el fitxer `campanyes.db` i torna'l a arrencar.

### Problemes habituals

| Problema | Solució |
|---|---|
| `dotnet` o `npm` no es reconeix | Instal·la l'eina i obre una terminal nova |
| La pàgina carrega però no es poden crear campanyes | El backend no està en marxa o no s'ha arrencat amb `--urls http://localhost:5080` |
| `address already in use` | Tanca el programa que ocupa el port 5080 o 4200 |
| Error de versió de Node en arrencar Angular | Actualitza Node a la 22.22.3+ o la 24.15+ |
| PowerShell diu que l'execució de scripts està deshabilitada | Utilitza `npm.cmd` en lloc de `npm`, o obre una terminal `cmd` |

### Endpoints

| Mètode | Ruta | Descripció | Exemple de cos |
|---|---|---|---|
| `POST` | `/campaigns` | Crea una campanya en estat `ESBORRANY` | `{ "nom": "Campanya Estiu 2027", "pressupostTotal": 1500, "dataInici": "2027-06-01T00:00:00Z", "dataFi": "2027-08-31T23:59:59Z" }` |
| `GET` | `/campaigns` | Llista totes les campanyes | |
| `GET` | `/campaigns?estat=ACTIVA` | Llista les campanyes filtrades per estat | |
| `PATCH` | `/campaigns/{id}/status` | Activa o pausa una campanya | `{ "estat": "ACTIVA" }` |
| `POST` | `/campaigns/{id}/consume` | Registra un consum de pressupost | `{ "import": 25.50 }` |

## 🧪 Com executar els tests

### Backend

Des de l'arrel del repositori:

```bash
dotnet test backend/Campanyes.Tests
```

La suite, feta amb xUnit, valida les regles de negoci a través del servei: creació, transicions d'estat, vigència, límits de pressupost, finalització automàtica i filtratge. Cada test utilitza una base de dades SQLite temporal i independent.

### Frontend

```bash
cd frontend
npm install
npm test -- --watch=false
```

## 🏛 Decisions d'arquitectura i disseny

### Estructura

```text
├── backend
│   ├── Campanyes.Api
│   │   ├── Controllers    # Capa HTTP: rutes, peticions i codis de resposta
│   │   ├── Serveis        # Regles de negoci
│   │   ├── Models         # Entitat Campanya, estats i DbContext
│   │   └── Program.cs     # Configuració i injecció de dependències
│   └── Campanyes.Tests    # Tests de les regles de negoci
└── frontend               # SPA en Angular
```

### Decisions principals

- **Separació de responsabilitats.** El controlador s'ocupa de l'HTTP i delega les regles de negoci a `ServeiCampanyes`, que es pot testejar sense aixecar l'API.
- **Injecció de dependències.** El servei i la configuració de la base de dades es registren a `Program.cs` i s'injecten on es necessiten.
- **SQLite amb Entity Framework Core.** Ofereix persistència real sense requerir infraestructura addicional.
- **Control de concurrència.** Les operacions d'escriptura se serialitzen amb un `lock` al servei (registrat com a singleton), per evitar que dos consums simultanis superin el pressupost. Aquesta solució està pensada per a una única instància.
- **Tipus adequats.** `decimal` per als imports, `DateTimeOffset` per a les dates i un `enum` per als estats.
- **Frontend senzill.** Angular amb `HttpClient`, signals per a l'estat i el nou control de flux (`@if`, `@for`).

### Regles i criteris

- Només es pot activar o pausar manualment. `FINALITZADA` s'assigna de forma automàtica en esgotar el pressupost.
- Només es pot pausar una campanya que estigui `ACTIVA`.
- Una campanya caducada no es pot activar ni admet consums, però conserva el seu estat.

### Gestió d'errors

| Codi | Situació |
|---|---|
| `400 Bad Request` | Dades d'entrada invàlides |
| `404 Not Found` | La campanya no existeix |
| `409 Conflict` | L'operació no és compatible amb l'estat, les dates o el pressupost disponible |

## 🚀 Millores futures

**Amb més temps**

- Finalització automàtica de les campanyes caducades.
- Excepcions de domini i un gestor global d'errors amb `ProblemDetails`.
- Injecció de `TimeProvider` per controlar el temps als tests.
- Separar les regles en tests unitaris purs i afegir tests d'integració HTTP i més tests de frontend.
- Dividir el frontend en components i extreure les crides a l'API a un servei.

**Per anar a producció amb un alt volum de trànsit**

- Migrar a PostgreSQL o SQL Server, amb migracions d'EF Core.
- Substituir el `lock` per control de concurrència a la base de dades (actualitzacions atòmiques o concurrència optimista) per poder escalar horitzontalment.
- Idempotència a `/consume` per evitar cobrar dues vegades en cas de reintent.
- Processament dels consums mitjançant una cua de missatges.
- Paginació i índexs per estat i dates.
- Autenticació, autorització i rate limiting.
- Observabilitat: logs estructurats, mètriques, traces i health checks.
- Contenidors Docker i pipeline de CI/CD.

## 💬 Prompts utilitzats

S'ha utilitzat Claude com a assistent durant tot el desenvolupament, treballant de forma iterativa: planificació, implementació pas a pas, resolució d'errors i comprensió del codi generat. Alguns prompts representatius, tal com es van escriure:

| Objectiu | Prompt |
|---|---|
| Planificació | "Et paso el context d'una petició del nostre equip de màrqueting: L'equip de màrqueting necessita una API REST per crear, activar i monitoritzar campanyes publicitàries. Cada campanya té un pressupost màxim i un període de validesa. A mesura que la campanya genera interaccions (clics o conversions), el pressupost es va consumint fins que s'esgota o la campanya caduca. Encara no vull que executis ni generis res, simplement enten bé el context i llavors anem pas a pas." |

Memória: A partir d'ara, i durant tot aquest projecte, aplica aquestes dues regles:
MEMÒRIA DEL PROJECTE: cada vegada que generis i analitzis codi desa-ho a la memòria d'AQUEST PROJECTE, no només en aquesta conversa. Així, si obro una altra conversa dins del projecte, ja tindràs tota la informació.
AUTOREVISIÓ: abans de lliurar-me qualsevol resultat, revisa un per un tots els requisits que t'he demanat (quantitat d'elements, extensió, estructura, format i estil). Si alguna cosa no es compleix, corregeix-ho abans de respondre'm. 

Àrea	Prompt
Concurrència	"Al servei s'utilitza lock (campanyes) campanyes.Add(campanya);. Explica'm quin problema resol el lock quan arriben peticions simultànies."
Disseny de l'API	"Per al PATCH s'ha definit record PeticioEstat(EstatCampanya Estat). És necessari aquest DTO per respectar el contracte { \"estat\": \"ACTIVA\" } de l'enunciat?"
Persistència	"Les campanyes es guarden en una List en memòria i es perden en reiniciar l'API. Valora passar-ho a SQLite i què implicaria."
Regles de negoci	"En quines condicions ha de passar una campanya a FINALITZADA? Revisa què fa la implementació actual."
Compliment de requisits	"L'enunciat exigeix filtrar opcionalment per estat amb query params (GET /campaigns?estat=ACTIVA). Verifica que controlador, servei i frontend ho compleixen."
Testing	"Necessito tests executables dins del projecte que cobreixin les regles de negoci. Explica'm també si, fent servir SQLite, es poden considerar unitaris."
Control de versions	"Vull versionar la integració amb SQLite. Què s'ha de pujar al repositori i què s'ha d'excloure?"
UX	"El pressupost es mostra com 121 / 123 €. Per evitar ambigüitat, l'import consumit i el total haurien de portar tots dos la unitat."
Entorn net	"Revisa el repositori assumint que l'avaluador el clonarà en un ordinador nou: dependències, ports, tests i documentació."

Els errors de compilació es van resoldre compartint la sortida del terminal amb l'assistent i aplicant les correccions de manera incremental.
