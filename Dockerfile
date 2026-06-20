# ---- build: restore + publish the API (pulls in all referenced projects) ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish ContactsService.Presentation -c Release -o /app

# ---- run: lightweight ASP.NET runtime, listens on 8080 ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ContactsService.Presentation.dll"]
