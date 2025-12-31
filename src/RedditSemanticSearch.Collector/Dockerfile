FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/RedditSemanticSearch.Collector/RedditSemanticSearch.Collector.csproj", "src/RedditSemanticSearch.Collector/"]
COPY ["src/RedditSemanticSearch.Common/RedditSemanticSearch.Common.csproj", "src/RedditSemanticSearch.Common/"]

# Restore dependencies
RUN dotnet restore "src/RedditSemanticSearch.Collector/RedditSemanticSearch.Collector.csproj"

# Copy source code
COPY src/RedditSemanticSearch.Collector/ src/RedditSemanticSearch.Collector/
COPY src/RedditSemanticSearch.Common/ src/RedditSemanticSearch.Common/

# Build and publish
WORKDIR /src/src/RedditSemanticSearch.Collector
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV DOTNET_ENVIRONMENT=Docker

ENTRYPOINT ["dotnet", "RedditSemanticSearch.Collector.dll"]
