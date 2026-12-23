# LIVETROPOVHF web server — build from the repository root:  docker build -f server/Dockerfile -t livetropovhf-server .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish TropoVHF/TropoVHF.csproj -c Release -r linux-x64 --self-contained true -p:DebugType=none -o /app

FROM mcr.microsoft.com/dotnet/runtime-deps:10.0
WORKDIR /app
COPY --from=build /app .
COPY server/server.json /etc/livetropovhf/server.json
EXPOSE 8080
VOLUME ["/data"]
ENTRYPOINT ["/app/LIVETROPOVHF", "--server", "/etc/livetropovhf/server.json"]
