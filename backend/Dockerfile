# API'nin yayın imajı (Render tarafından kullanılır).
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/OnlineKurs.Api/OnlineKurs.Api.csproj src/OnlineKurs.Api/
RUN dotnet restore src/OnlineKurs.Api
COPY src/ src/
RUN dotnet publish src/OnlineKurs.Api -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "OnlineKurs.Api.dll"]
