# Étape 1 : Build (Construction)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["gitops-api/api-test.csproj", "gitops-api/"]
RUN dotnet restore "gitops-api/api-test.csproj"
COPY . .
WORKDIR "/src/gitops-api"
RUN dotnet publish "api-test.csproj" -c Release -o /app/publish
# Étape 2 : Runtime (Exécution)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "api-test.dll"]