# Imagen para hostings con Docker (Railway, Render, Fly.io, un VPS...).
#   docker build -t analiticacritica .
#   docker run -p 8080:8080 -v ac_datos:/app/datos -e Admin__Password="frase de 12+ caracteres" analiticacritica
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilar
WORKDIR /src
COPY src/AnaliticaCritica.Web/AnaliticaCritica.Web.csproj src/AnaliticaCritica.Web/
RUN dotnet restore src/AnaliticaCritica.Web/AnaliticaCritica.Web.csproj
COPY src/ src/
RUN dotnet publish src/AnaliticaCritica.Web -c Release -o /app/publicar --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=compilar /app/publicar .
# La base SQLite, las claves y los correos van en /app/datos: montá ahí un volumen para no perderlos.
RUN mkdir -p /app/datos /app/App_Data && chown -R $APP_UID /app/datos /app/App_Data
VOLUME ["/app/datos"]
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__Default="Data Source=/app/datos/analiticacritica.db"
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "AnaliticaCritica.Web.dll"]
