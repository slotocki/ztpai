# MemoRise - Platforma do nauki fiszek

MemoRise to platforma edukacyjna do nauki przy użyciu fiszek. System umożliwia tworzenie klas, zarządzanie zestawami fiszek, śledzenie postępów w nauce oraz komunikację w czasie rzeczywistym.


## Główne funkcjonalności

### Dla uczniów
- Dołączanie do klas za pomocą kodu zaproszenia
- Nauka fiszek z wykorzystaniem systemu powtórek (algorytm: 2 poprawne odpowiedzi = opanowane)
- Przeglądanie zadań przypisanych przez nauczyciela
- Statystyki nauki z podziałem na zestawy

### Dla nauczycieli
- Tworzenie i zarządzanie klasami
- Automatyczne generowanie kodów zaproszeniowych dla klas
- Tworzenie własnych zestawów fiszek z kartami
- Przypisywanie zestawów do wielu klas jednocześnie
- Podgląd postępów uczniów w klasie (aktualizacje na żywo przez SignalR, oparte na architekturze Event-Driven z MassTransit + RabbitMQ)
- Panel zarządzania zestawami (edycja, usuwanie kart i zestawów)

### Dla administratorów
- Zarządzanie użytkownikami (zmiana roli, blokowanie/odblokowywanie kont)
- Przeglądanie wszystkich klas i użytkowników w systemie

## Technologie

### Backend
- **ASP.NET Core 9** — Web API
- **PostgreSQL** — baza danych (Npgsql)
- **JWT Bearer Authentication** — uwierzytelnianie i autoryzacja
- **SignalR** — komunikacja w czasie rzeczywistym
- **MassTransit + RabbitMQ** — architektura Event-Driven (asynchroniczne powiadomienia o postępach nauki)

### Frontend
- **Angular ** — standalone components, signals



- **Docker Compose** — konteneryzacja bazy danych
- **Moq** — mockowanie zależności w testach jednostkowych
- **xUnit** — framework testowy

## Architektura

```
ProjektZTPAI2/
├── docker-compose.yaml              # PostgreSQL + pgAdmin + RabbitMQ
├── ProjektZTPAI2.sln               
│
├── ProjektZTPAI2/                   # Backend ASP.NET Core
│   ├── Program.cs                   
│   ├── appsettings.json             
│   ├── Controllers/                 # Kontrolery REST API
│   │   ├── AuthController.cs        # Rejestracja, logowanie, profil
│   │   ├── ClassesController.cs     # Klasy, członkowie, zadania
│   │   ├── DecksController.cs       # Zestawy fiszek i karty
│   │   ├── StudyController.cs       # Nauka i postępy
│   │   └── AdminController.cs       # Panel administratora
│   ├── Services/                    # Warstwa logiki biznesowej
│   │   ├── IAuthService.cs / AuthService.cs
│   │   ├── IClassService.cs / ClassService.cs
│   │   ├── IDeckService.cs / DeckService.cs
│   │   ├── IStudyService.cs / StudyService.cs
│   │   └── IAdminService.cs / AdminService.cs
│   ├── Data/
│   │   ├── IMemoRiseDbContext.cs    
│   │   └── MemoRiseDbContext.cs     
│   ├── Entities/                    # Encje bazodanowe
│   │   ├── User.cs
│   │   ├── SchoolClass.cs
│   │   ├── ClassMember.cs
│   │   ├── Deck.cs
│   │   ├── ClassDeck.cs
│   │   ├── Card.cs
│   │   ├── Progress.cs
│   │   └── TaskEntity.cs
│   ├── Contracts/                   # Kontrakty zdarzeń (Event-Driven)
│   │   └── StudyCompletedEvent.cs   # Zdarzenie zakończenia sesji nauki
│   ├── Consumers/                   # Konsumenci MassTransit
│   │   └── StudyCompletedConsumer.cs # Odbiór zdarzeń i powiadomień SignalR
│   ├── DTOs/                        # Data Transfer Objects
│   ├── Hubs/
│   │   └── ClassProgressHub.cs      # SignalR hub (postępy na żywo)
│   ├── Middleware/                   # Globalna obsługa błędów
│   ├── Exceptions/                   # Własne wyjątki
│   └── Migrations/                  
│
├── memorise-frontend/               # Frontend Angular 
│   ├── angular.json
│   └── src/app/
│       ├── app.routes.ts            # Definicje tras
│       ├── guards.ts                
│       ├── models/models.ts         
│       ├── services/               
│       │   ├── auth.service.ts
│       │   ├── class.service.ts
│       │   ├── deck.service.ts
│       │   ├── study.service.ts
│       │   ├── admin.service.ts
│       │   ├── signalr.service.ts
│       │   └── auth.interceptor.ts
│       └── pages/                   
│           ├── dashboard/           # Pulpit (uczeń / nauczyciel)
│           ├── login/               # Logowanie
│           ├── register/            # Rejestracja
│           ├── study/               # Interfejs nauki fiszek
│           ├── stats/               # Statystyki postępów
│           ├── class-detail/        # Szczegóły klasy
│           ├── teacher/             # Panel nauczyciela
│           └── admin/               # Panel administratora
│
└── ProjektZTPAI2.Tests/             # Testy jednostkowe 
    ├── Services/
    │   └── ClassServiceTests.cs     # 7 testów (zarządzanie klasami)
    └── MockDbSetExtensions.cs       
```

## Uruchomienie

### Wymagania
- **.NET 9 SDK**
- **Node.js 20+** i **npm**
- **Angular CLI** (`npm install -g @angular/cli`)
- **Docker Desktop**

### 1. Baza danych (Docker)

```bash
docker compose up -d
```

- **PostgreSQL 16** dostępny na `localhost:5433`
- **pgAdmin** dostępny na `http://localhost:5050`
- **RabbitMQ Management UI** dostępny na `http://localhost:15672` (login: `guest`, hasło: `guest`)

### 2. Backend (ASP.NET Core)

```bash
cd ProjektZTPAI2
dotnet run
```

- API: `https://localhost:7003` lub `http://localhost:5129`
- Swagger UI: `https://localhost:7003/swagger`

Przy pierwszym uruchomieniu baza zostanie **automatycznie zmigrowana** i zasilona danymi testowymi.

### 3. Frontend (Angular)

```bash
cd memorise-frontend
npm install
ng serve
```

Frontend dostępny pod: `http://localhost:4200`

### Testy

Testy jednostkowe wykorzystują **Moq** do mockowania `IMemoRiseDbContext` — nie wymagają uruchomionej bazy danych.

```bash
dotnet test
```


## Konta testowe

| Email | Hasło | Rola |
|---|---|---|
| jan.kowalski@example.com | Password123 | Uczeń |
| anna.nowak@example.com | Password123 | Nauczyciel |
| admin@memorise.pl | Password123 | Admin |

Kod klasy testowej: **ABC12345** (Klasa 4a - niemiecki)

## Baza danych

### Schemat

| Tabela | Opis |
|---|---|
| `users` | Użytkownicy (uczniowie, nauczyciele, admini) |
| `classes` | Klasy tworzone przez nauczycieli |
| `class_members` | Relacja uczeń ↔ klasa |
| `decks` | Zestawy fiszek należące do nauczycieli |
| `class_decks` | Przypisania zestawów do klas |
| `cards` | Fiszki (przód/tył, opcjonalny obrazek) |
| `progress` | Postępy nauki użytkowników (status, streak) |
| `tasks` | Zadania dla uczniów |


## API Endpoints

### Uwierzytelnianie (`/api/auth`)
| Metoda | Endpoint | Auth | Opis |
|---|---|---|---|
| POST | `/api/auth/register` | Nie | Rejestracja nowego konta |
| POST | `/api/auth/login` | Nie | Logowanie, zwraca JWT |
| GET | `/api/auth/me` | Bearer | Profil zalogowanego użytkownika |
| POST | `/api/auth/password` | Bearer | Zmiana hasła |
| POST | `/api/auth/profile` | Bearer | Edycja profilu (imię, nazwisko, bio) |

### Klasy (`/api/classes`)
| Metoda | Endpoint | Role | Opis |
|---|---|---|---|
| GET | `/api/classes` | Wszyscy | Lista klas użytkownika |
| POST | `/api/classes` | teacher, admin | Utworzenie klasy |
| GET | `/api/classes/{id}` | Z dostępem | Szczegóły klasy |
| DELETE | `/api/classes/{id}` | teacher, admin | Usunięcie klasy |
| POST | `/api/classes/join` | student | Dołączenie do klasy kodem |
| GET | `/api/classes/{id}/members` | teacher, admin | Członkowie klasy |
| DELETE | `/api/classes/{id}/members/{studentId}` | teacher, admin | Usunięcie członka |
| GET | `/api/classes/{id}/tasks` | Z dostępem | Lista zadań |
| POST | `/api/classes/{id}/tasks` | teacher, admin | Utworzenie zadania |
| DELETE | `/api/classes/{id}/tasks/{taskId}` | teacher, admin | Usunięcie zadania |
| GET | `/api/classes/{id}/student-progress` | teacher, admin | Postępy uczniów w klasie |
| GET | `/api/classes/{id}/decks` | Z dostępem | Zestawy przypisane do klasy |
| POST | `/api/classes/{id}/decks` | teacher, admin | Przypisanie zestawu do klasy |

### Zestawy fiszek (`/api/teacher/decks`, `/api/decks`)
| Metoda | Endpoint | Role | Opis |
|---|---|---|---|
| GET | `/api/teacher/decks` | teacher, admin | Zestawy nauczyciela |
| POST | `/api/teacher/decks` | teacher, admin | Utworzenie zestawu |
| GET | `/api/decks/{id}` | Z dostępem | Szczegóły zestawu |
| PUT | `/api/decks/{id}` | teacher, admin | Edycja zestawu |
| DELETE | `/api/decks/{id}` | teacher, admin | Usunięcie zestawu |
| GET | `/api/decks/{id}/cards` | Z dostępem | Fiszki w zestawie |
| POST | `/api/decks/{id}/cards` | teacher, admin | Dodanie fiszki |
| PUT | `/api/decks/{id}/cards/{cardId}` | teacher, admin | Edycja fiszki |
| DELETE | `/api/decks/{id}/cards/{cardId}` | teacher, admin | Usunięcie fiszki |

### Nauka i postępy
| Metoda | Endpoint | Auth | Opis |
|---|---|---|---|
| GET | `/api/study/next?deckId={id}` | Bearer | Następna fiszka do nauki |
| POST | `/api/progress/answer` | Bearer | Zapisanie odpowiedzi (know/dont_know) |
| GET | `/api/progress/stats` | Bearer | Ogólne statystyki nauki |
| GET | `/api/progress/deck/{id}` | Bearer | Postęp dla konkretnego zestawu |
| POST | `/api/progress/reset/{id}` | Bearer | Reset postępu dla zestawu |

### Admin (`/api/admin`)
| Metoda | Endpoint | Role | Opis |
|---|---|---|---|
| GET | `/api/admin/users` | admin | Wszyscy użytkownicy |
| GET | `/api/admin/classes` | admin | Wszystkie klasy |
| PUT | `/api/admin/users/{id}/role` | admin | Zmiana roli użytkownika |
| PUT | `/api/admin/users/{id}/status` | admin | Blokowanie/odblokowanie konta |

### SignalR
| Endpoint | Opis |
|---|---|
| `/hubs/class-progress` | WebSocket — aktualizacje postępów uczniów w czasie rzeczywistym |

## Architektura Event-Driven (MassTransit + RabbitMQ)

System powiadomień o postępach nauki został zaimplementowany w oparciu o architekturę zdarzeniową:

### Flow zdarzenia
1. **Student** odpowiada na fiszkę (`POST /api/progress/answer`)
2. **StudyService** publikuje zdarzenie `StudyCompletedEvent` przez `IPublishEndpoint` (MassTransit)
3. **RabbitMQ** odbiera wiadomość i kolejkuje ją w kolejce `study-completed`
4. **StudyCompletedConsumer** przetwarza zdarzenie:
   - Aktualizuje encje `Progress` w bazie danych (`LastReviewed`)
   - Wysyła powiadomienie SignalR do grupy `class-{ClassId}`

### Kontrakt zdarzenia
```csharp
public record StudyCompletedEvent(
    int UserId,           // ID ucznia
    int ClassId,          // ID klasy
    int DeckId,           // ID zestawu fiszek
    int CardId,           // ID fiszki
    bool Correct,         // Czy odpowiedź była poprawna
    string Status,        // Status postępu (new/learning/known)
    int CorrectStreak,    // Seria poprawnych odpowiedzi
    int WrongStreak,      // Seria błędnych odpowiedzi
    double Score,         // Procent opanowanych kart w decku
    DateTime CompletionTime // Czas zdarzenia
);
```

### Retry Policy
Konsument posiada politykę ponowień: **3 próby** w odstępach **5 sekund**.

```csharp
cfg.ReceiveEndpoint("study-completed", e =>
{
    e.ConfigureConsumer<StudyCompletedConsumer>(context);
    e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
});
```

### Konfiguracja RabbitMQ
Sekcja `MessageBus` w `appsettings.json`:
```json
"MessageBus": {
  "Host": "localhost",
  "Port": 5672,
  "Username": "guest",
  "Password": "guest"
}
```

## Bezpieczeństwo

- Hasła hashowane BCrypt 
- Autentykacja JWT 
- Autoryzacja oparta na rolach (student / teacher / admin)
- Walidacja danych wejściowych 
