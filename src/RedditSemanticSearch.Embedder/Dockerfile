FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/RedditSemanticSearch.Embedder/RedditSemanticSearch.Embedder.csproj", "src/RedditSemanticSearch.Embedder/"]
COPY ["src/RedditSemanticSearch.Common/RedditSemanticSearch.Common.csproj", "src/RedditSemanticSearch.Common/"]

# Restore dependencies
RUN dotnet restore "src/RedditSemanticSearch.Embedder/RedditSemanticSearch.Embedder.csproj"

# Copy source code
COPY src/RedditSemanticSearch.Embedder/ src/RedditSemanticSearch.Embedder/
COPY src/RedditSemanticSearch.Common/ src/RedditSemanticSearch.Common/

# Build and publish
WORKDIR /src/src/RedditSemanticSearch.Embedder
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV DOTNET_ENVIRONMENT=Docker

ENTRYPOINT ["dotnet", "RedditSemanticSearch.Embedder.dll"]
