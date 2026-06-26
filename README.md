# 🚀 NorionAdvisorApp

> A dynamic, high-fidelity advisor application engineered with .NET 9.0 to streamline the user discovery process, matching enterprise clients with optimal hardware configurations and real-time pricing simulations.

[📂 Repository](https://github.com/dan-dealmeida/NorionAdvisorApp)

---

## 🧠 The Problem & Product Scope

In enterprise B2B hardware procurement, potential clients often struggle to identify the exact server, component, or technical architecture that fits their infrastructure constraints. Traditional static contact forms lead to high drop-off rates and long sales cycles.

**NorionAdvisorApp** solves this by turning complex procurement logic into an engaging, structured product experience:
1. **Dynamic Assessment Matrix:** Users go through an adaptive questionnaire that evaluates their technical needs in real time.
2. **Instant Pricing Simulation:** Embedded backend algorithms compute final price points dynamically based on user selections, reducing time-to-value.
3. **Local Continuity:** Integrates local storage persistence to save ongoing project configurations, ensuring users never lose their progress during long decision-making sessions.

---

## 🔒 Enterprise Architecture & Disclaimers

> ⚠️ **Note on Live Infrastructure:**  
> This application was originally designed to integrate directly with **Norion's enterprise structured database production environments** to pull live hardware catalogs, dependencies, and private pricing matrices.  
> 
> **Evaluation Mode:** To protect proprietary commercial logic, the current repository has been safely decoupled from the live corporate production network. It features an isolated local database and a robust fallback layer using local storage, allowing Tech Leads and recruiters to spin up the system locally and inspect the full-stack architecture, design patterns, and state evaluation flow seamlessly.

---

## 🛠️ Tech Stack & Architecture

This project is architected as a modern, high-performance web application utilizing the Microsoft enterprise ecosystem:

- **Backend Framework:** .NET 9.0 (C#) using a clean, decoupled MVC / Services pattern.
- **Frontend Architecture:** Razor Pages / Interactive HTML5, CSS3, and JavaScript for seamless client-side state interactions.
- **Persistence Layer:** Integrated local database for staging, paired with `LocalStorage` management for quick client-side model caching.

### Clean Code & Domain Design Patterns
- **Separation of Concerns:** Clearly organized into dedicated application layers:
  - `Controllers` / `Pages`: Orchestrating HTTP lifecycles and presentation state.
  - `Services`: Encapsulating pure business logic, such as the dynamic hardware price calculation algorithms.
  - `Models` / `Helpers`: Enforcing strict domain mapping (e.g., the `Projeto` matrix) and preventing code duplication.
- **Scalability for AI:** The service-oriented layout of this backend makes it exceptionally straightforward to plug in semantic search engines or LLM orchestration layers (like Semantic Kernel or Azure OpenAI SDKs) to drive smart hardware recommendations.

---

## ⚙️ Setup & Installation

To run this project locally and explore the full-stack .NET 9 pipeline:

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.

### Execution
```bash
# Clone the repository
git clone [https://github.com/dan-dealmeida/NorionAdvisorApp.git](https://github.com/dan-dealmeida/NorionAdvisorApp.git)

# Navigate into the project folder
cd NorionAdvisorApp

# Restore dependencies and build the solution
dotnet restore
dotnet build

# Run the application
dotnet run
