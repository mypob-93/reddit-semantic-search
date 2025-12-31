# Reddit Semantic Search

A .NET 9 application that collects Reddit posts, generates vector embeddings using local AI models (Ollama), and enables semantic search through a vector database (Qdrant).

## ?? Overview

This project demonstrates a complete RAG (Retrieval-Augmented Generation) pipeline:

1. **Data Collection**: Fetches posts from any subreddit using Reddit's public JSON API
2. **Storage**: Persists posts in PostgreSQL for durability and tracking
3. **Embedding Generation**: Creates vector embeddings using Ollama with the `nomic-embed-text` model
4. **Vector Search**: Stores embeddings in Qdrant for fast similarity search
5. **Semantic Search**: Interactive CLI to search posts by meaning, not just keywords

## ??? Architecture

```
???????????????????     ???????????????????     ???????????????????
?    Collector    ???????   PostgreSQL    ???????    Embedder     ?
? (Fetch Posts)   ?     ?  (Post Storage) ?     ? (Generate Emb.) ?
???????????????????     ???????????????????     ???????????????????
                                                         ?
                        ???????????????????     ???????????????????
                        ?   Search CLI    ???????     Qdrant      ?
                        ? (Semantic Search)     ?  (Vector DB)    ?
                        ???????????????????     ???????????????????
                                                         ?
                                                ???????????????????
                                                ?     Ollama      ?
                                                ?  (Embeddings)   ?
                                                ???????????????????
```

## ?? Projects

| Project | Description |
|---------|-------------|
| `RedditSemanticSearch.Collector` | Console app that fetches posts from Reddit and stores them in PostgreSQL |
| `RedditSemanticSearch.Embedder` | Console app that generates embeddings for unprocessed posts and stores them in Qdrant |
| `RedditSemanticSearch.Cli` | Interactive CLI for semantic search across embedded posts |
| `RedditSemanticSearch.Common` | Shared library with models, repositories, and services |

## ?? Getting Started

### Prerequisites

- [Docker](https://www.docker.com/get-started) and Docker Compose
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (for local development)

### Quick Start with Docker

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/reddit-semantic-search.git
   cd reddit-semantic-search
   ```

2. **Start infrastructure services**
   ```bash
   docker-compose up -d
   ```
   This starts:
   - PostgreSQL (port 5433)
   - Qdrant (ports 6333, 6334)
   - Ollama (port 11434)
   - pgAdmin (port 5050)
   - **ollama-init** - Automatically pulls the `nomic-embed-text` embedding model

   > **Note:** The first startup will take a few minutes while the embedding model (~274MB) is downloaded. You can monitor the progress with:
   > ```bash
   > docker logs -f semantic-search-ollama-init
   > ```

3. **Run the Collector** (fetch posts from Reddit)
   ```bash
   docker-compose --profile collector up --build
   ```

4. **Run the Embedder** (generate embeddings)
   ```bash
   docker-compose --profile embedder up --build
   ```

5. **Run the Search CLI**
   ```bash
   docker-compose run --rm search-cli
   ```

### Local Development

1. **Start only infrastructure**
   ```bash
   docker-compose up -d postgres qdrant ollama ollama-init
   ```

   > **Note:** Wait for `ollama-init` to finish downloading the model. Check progress with:
   > ```bash
   > docker logs -f semantic-search-ollama-init
   > ```

2. **Run projects locally**
   ```bash
   # Terminal 1: Fetch posts
   cd src/RedditSemanticSearch.Collector
   dotnet run

   # Terminal 2: Generate embeddings
   cd src/RedditSemanticSearch.Embedder
   dotnet run

   # Terminal 3: Search
   cd src/RedditSemanticSearch.Cli
   dotnet run
   ```

   > **Manual model pull (if needed):** If the model wasn't pulled automatically, you can do it manually:
   > ```bash
   > docker exec -it semantic-search-ollama ollama pull nomic-embed-text
   > ```

## ?? Configuration

Each project has its own `appsettings.json`. Key settings:

### Collector
```json
{
  "Reddit": {
    "Subreddit": "programming",
    "PostCount": 1500
  }
}
```

### Embedder
```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "EmbeddingModel": "nomic-embed-text"
  },
  "Qdrant": {
    "Host": "localhost",
    "Port": 6334,
    "CollectionName": "reddit_posts"
  },
  "Processing": {
    "BatchSize": 50
  }
}
```

### Search CLI
```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "EmbeddingModel": "nomic-embed-text"
  },
  "Qdrant": {
    "Host": "localhost",
    "Port": 6334,
    "CollectionName": "reddit_posts"
  }
}
```

## ?? Docker Compose Profiles

Run specific components using profiles:

```bash
# Run all applications
docker-compose --profile apps up

# Run only the Collector
docker-compose --profile collector up

# Run only the Embedder  
docker-compose --profile embedder up

# Run the Search CLI interactively
docker-compose run --rm search-cli
```

## ?? Admin UIs

- **pgAdmin**: http://localhost:5050 (admin@local.com / admin)
- **Qdrant Dashboard**: http://localhost:6333/dashboard

## ??? Tech Stack

- **.NET 9** - Runtime and SDK
- **PostgreSQL 16** - Relational database for post storage
- **Qdrant** - Vector database for similarity search
- **Ollama** - Local LLM inference for embeddings
- **nomic-embed-text** - Embedding model (768 dimensions)
- **Entity Framework Core** - ORM for PostgreSQL
- **Docker Compose** - Container orchestration

## ?? How It Works

### 1. Collecting Posts
The Collector uses Reddit's public JSON API (`/r/{subreddit}/hot.json`) to fetch posts. No authentication required, but respects rate limits.

### 2. Generating Embeddings
The Embedder:
- Reads unprocessed posts from PostgreSQL
- Sends post titles to Ollama for embedding generation
- Uses `nomic-embed-text` with proper prefixes (`search_document:` for indexing)
- Stores vectors in Qdrant with metadata (title, subreddit, author, URL, etc.)
- Marks posts as processed

### 3. Semantic Search
The Search CLI:
- Takes a natural language query
- Generates query embedding with `search_query:` prefix
- Performs cosine similarity search in Qdrant
- Returns top matching posts with scores

## ?? Example Search

```
????????????????????????????????????????????????????????????????
?          Reddit Semantic Search - Search Console             ?
????????????????????????????????????????????????????????????????

?? Embedding Provider: Ollama (http://localhost:11434)
?? Vector DB Provider: Qdrant (localhost:6334)
?? Collection: reddit_posts
?? Model: nomic-embed-text

?? Enter search query (or 'exit' to quit): best practices for error handling

? Searching...

?? Found 5 results:
?????????????????????????????????????????????????????????????????
  Score: 0.8234
  Title: Exception Handling Best Practices in Modern C#
  Subreddit: r/programming
  Author: u/developer123
  URL: https://reddit.com/r/programming/...
?????????????????????????????????????????????????????????????????
```

## ?? Project Structure

```
reddit-semantic-search/
??? src/
?   ??? RedditSemanticSearch.Collector/   # Reddit post fetcher
?   ?   ??? Services/                     # Fetching and storage services
?   ?   ??? Models/                       # Reddit API response models
?   ?   ??? appsettings.json
?   ??? RedditSemanticSearch.Embedder/    # Embedding generator
?   ?   ??? Services/                     # Embedding and processing services
?   ?   ??? appsettings.json
?   ??? RedditSemanticSearch.Cli/         # Search interface
?   ?   ??? Services/                     # Search service
?   ?   ??? appsettings.json
?   ??? RedditSemanticSearch.Common/      # Shared library
?       ??? Configuration/                # Settings classes
?       ??? Data/                         # DbContext
?       ??? Models/                       # Domain models
?       ??? Repositories/                 # Data access
?       ??? Services/                     # Embedding & Vector DB services
??? docker-compose.yml                    # Infrastructure & app services
??? RedditSemanticSearch.sln              # Solution file
??? README.md
```

## ?? License

MIT License - feel free to use this project for learning and experimentation.

## ?? Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
