FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

COPY . ./

WORKDIR /app/API

RUN dotnet publish API.csproj -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build-env /app/out ./


EXPOSE 8080

CMD ["dotnet", "API.dll", "--environment", "Development"]