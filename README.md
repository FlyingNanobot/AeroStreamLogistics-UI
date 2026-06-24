AeroStreamLogistics‑UI
AeroStreamLogistics‑UI is the frontend component of the AeroStream Logistics platform — a distributed, event‑driven cargo‑tracking system powered by Kafka, Redis, PostgreSQL, and OpenSearch.
The UI is built with ASP.NET Core Blazor, providing real‑time visibility into cargo movement, system health, and operational alerts.

📦 Features
Live Cargo Dashboard  
Displays real‑time aircraft and cargo telemetry streamed through Kafka and processed by backend services.

Historical Search & Audit  
Integrates with OpenSearch to retrieve past cargo events and flight states.

Role‑based Access  
Authenticates against Microsoft Entra ID (Azure AD) using OIDC.

Responsive Blazor Components  
Modular UI built under /Components for dashboards, tables, and visual widgets.

📁 Project Structure
Code
AeroStreamLogistics-UI/
│
├── wwwroot/            # Static assets
├── Components/         # Blazor UI components
├── Object/             # Shared DTOs
├── Services/           # API + OpenSearch client services
├── appsettings.json    # Environment configuration
└── Program.cs          # App bootstrap
(Based on the Solution Explorer view in the uploaded document:
“The solution is named 'AeroStreamLogistics‑UI' and contains folders such as wwwroot, Components, Object, Services…”)

⚙️ Configuration
The UI expects the following backend services to be reachable inside the cluster or local dev environment:

API Service → api.localdev.me

OpenSearch → opensearch:9200

Redis → redis:6379

Postgres → postgres:5432

Authentication is configured via Azure AD using redirect URIs such as:

Code
https://aerostreamlogistics-ui.dev.localhost:7018/signin-oidc
▶️ Running Locally
Ensure the infrastructure stack (Kafka, Redis, Postgres, OpenSearch) is running.
(Your uploaded container dashboard shows all these services running: “opensearch-d”, “postgres”, “redis”, “kafka”, etc.)

Update appsettings.Development.json with correct API + Auth endpoints.

Run the UI:

Code
dotnet run
The app will be available at:

Code
https://aerostreamlogistics-ui.dev.localhost:7018
🐳 Docker
A production‑ready Dockerfile is included. Build and run:

Code
docker build -t aerostream-ui .
docker run -p 7018:80 aerostream-ui
📡 Kubernetes Deployment
The UI is deployed via ui-deployment in the aerostream namespace.
Ingress routes traffic through:

Code
ui.localdev.me
(From your cluster status: “aerostream-ingress with hosts ui.localdev.me, api.localdev.me”.)

📝 License
Internal project — not licensed for external distribution.