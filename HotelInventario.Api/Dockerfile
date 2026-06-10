# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar csproj y restaurar dependencias
COPY ["HotelInventario.Api/HotelInventario.Api.csproj", "HotelInventario.Api/"]
RUN dotnet restore "HotelInventario.Api/HotelInventario.Api.csproj"

# Copiar todo el código y compilar
COPY . .
WORKDIR "/src/HotelInventario.Api"
RUN dotnet build "HotelInventario.Api.csproj" -c Release -o /app/build

# Etapa 2: Publicar
FROM build AS publish
RUN dotnet publish "HotelInventario.Api.csproj" -c Release -o /app/publish

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Copiar la publicación
COPY --from=publish /app/publish .

# Establecer variable de entorno para que use la URL del contenedor
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "HotelInventario.Api.dll"]