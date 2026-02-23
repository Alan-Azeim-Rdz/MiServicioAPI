# Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["MiServicioAPI.csproj", "./"]
RUN dotnet restore "MiServicioAPI.csproj"
COPY . .
RUN dotnet publish "MiServicioAPI.csproj" -c Release -o /app/publish

# Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MiServicioAPI.dll"]