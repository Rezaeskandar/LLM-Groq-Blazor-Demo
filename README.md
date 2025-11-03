# LLM-Groq-Blazor-Demo

## Beskrivning
Detta projekt är en **Blazor Server-applikation** som demonstrerar integration med **Groqs LLM API (llama-3.1-8b-instant)**.  
Applikationen visar två huvudsakliga användningsfall:
1. **Textgenerering:** Sammanfatta text på svenska (max 3 meningar).
2. **Kodgenerering:** Skapa C#-funktioner inklusive XML-kommentarer och felhantering.

Projektet innehåller även **säkerhetsåtgärder mot prompt injection**, inklusive:
- Input-validering i frontend.
- Output-filtrering i backend.

---

## Funktioner
- Interaktiv Blazor Server UI med formulär för text- och kodpromptar.
- Integration med Groq LLM via `HttpClient`.
- Säker hantering av API-nyckel via `appsettings.Development.json`.
- Error handling med vänliga felmeddelanden i UI.
- Skydd mot prompt injection:
  - Input-validering (svartlistning av farliga ord/fraser)
  - Output-filtrering (maskerar potentiellt skadlig text)
- Skalbart och modulärt upplägg med `GroqService`.

---

## Teknisk stack
- **Språk:** C# (.NET 8)
- **Frontend:** Blazor Server (Interactive Server Components)
- **Backend:** GroqService.cs som wrapper mot Groq API
- **API:** Groq LLM (`llama-3.1-8b-instant`)
- **Övrigt:** JSON-konfiguration, HTTPClient, Regex

---

## Installation & körning
1. **Kopiera exempel på konfigurationsfil:**
```bash
cp appsettings.Example.json appsettings.Development.json

Fyll i din Groq API-nyckel i appsettings.Development.json:

{
  "Groq": {
    "ApiKey": "DIN_API_NYCKEL_HÄR"
  }
}


Restore och bygg projektet:

dotnet restore
dotnet build


Starta applikationen:

dotnet run


Öppna webbläsaren:
http://localhost:5000/llm

Användning

Välj use case: Textgenerering eller Kodgenerering.

Skriv in text eller beskriv funktionalitet.

Klicka på Skicka till Groq.

Se sammanfattning eller genererad kod i UI.

Om en farlig prompt detekteras visas ett varningsmeddelande istället.

Säkerhet

Input-validering blockerar kända prompt injection-fraser.

Output-filtrering maskerar potentiellt skadliga ord.

API-nyckeln lagras säkert och inkluderas inte i Git.

Filstruktur
LLM-Groq-Blazor-Demo/
├── Services/GroqService.cs
├── Pages/LLM.razor
├── Program.cs
├── appsettings.Example.json
├── appsettings.Development.json   (SKA EJ checkas in)
├── wwwroot/
├── README.md
└── Uppgift2_Groq_Blazor_Demo.sln


Källor

Groq API Documentation – https://console.groq.com/docs

OWASP Top 10 for LLM Applications – https://owasp.org/www-project-top-10-for-large-language-model-applications/

Meta AI: Llama 3.1 License – https://ai.meta.com/llama/license/

EU AI Act Summary – https://digital-strategy.ec.europa.eu/en/policies/european-ai-strategy


