FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY AuthentikJellyfinSync.sln .
COPY src/AuthentikJellyfinSync/AuthentikJellyfinSync.csproj src/AuthentikJellyfinSync/
COPY tests/AuthentikJellyfinSync.Tests/AuthentikJellyfinSync.Tests.csproj tests/AuthentikJellyfinSync.Tests/
RUN dotnet restore
COPY . .
RUN dotnet publish src/AuthentikJellyfinSync -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "AuthentikJellyfinSync.dll"]