# GameStore API

A simple REST API for managing games and genres built with .NET 9 and SQLite.

## Tech Stack

- .NET 9.0
- Entity Framework Core
- SQLite Database
- Minimal APIs

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Code editor (Visual Studio, VS Code, etc.)


The API will be available at `https://localhost:5001` or `http://localhost:5000`.

## 📚 API Endpoints

### Games

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/games` | Get all games |
| GET | `/games/{id}` | Get game by ID |
| POST | `/games` | Create a new game |
| PUT | `/games/{id}` | Update an existing game |
| DELETE | `/games/{id}` | Delete a game |

### Genres

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/genres` | Get all genres |

### Example Requests

#### Get all games
```http
GET /games
```

#### Create a new game
```http
POST /games
Content-Type: application/json

{
  "name": "The Legend of Zelda",
  "genreId": 1,
  "price": 59.99,
  "releaseDate": "2023-05-12"
}
```

#### Update a game
```http
PUT /games/1
Content-Type: application/json

{
  "name": "The Legend of Zelda: Updated",
  "genreId": 1,
  "price": 49.99,
  "releaseDate": "2023-05-12"
}
```

## 🔧 Configuration

The application uses `appsettings.json` for configuration:

```json
{
  "ConnectionStrings": {
    "GameStore": "Data Source=GameStore.db"
  }
}