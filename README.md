# Can You Repeat, Please? (CYRP)

CYRP is an AI-powered meeting assistant designed to turn meeting recordings and live conversations into useful, searchable notes.

## Planned features

- Upload audio or video recordings, with support for live transcription.
- Transcribe conversations and identify individual speakers.
- Generate meeting summaries, action items, and sentiment analysis with AI.
- Receive real-time processing updates in the application.

## Planned technology   

- **Backend:** C# and ASP.NET Core Web API, with SignalR for real-time updates and background processing.
- **Frontend:** React, Vite, and Tailwind CSS.
- **AI:** OpenAI API or a local language model.

## Project structure

- `cyrp.core/` — Schemas, models, limits and interfaces. No external dependencies.
- `cyrp.infrastructure/` — OpenAI integration.
- `cyrp.api/` — ASP.NET Core API.
- `cyrp.ui/` — React frontend.
- `docs/` — Project documentation and design materials.

The project is under development; features and architecture may change.

## Delivery plan

The [four-week MVP sprint plan](docs/sprints/README.md) prioritizes browser-side file storage and AI workflows. The backend handles AI processing without authentication, middleware, or permanent file storage.

## Architecture Decision Records

Check [CYRP_ADRs](docs/adr) for this project ADRs.