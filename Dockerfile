FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["AlertManagementAPI.csproj", "."]
RUN dotnet restore "./AlertManagementAPI.csproj"
COPY . .
RUN dotnet build "AlertManagementAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AlertManagementAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AlertManagementAPI.dll"]