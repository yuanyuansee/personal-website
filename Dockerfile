# Stage 1: build the app using the .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

# Stage 2: run it with just the smaller ASP.NET runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
CMD ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet PersonalSite.dll