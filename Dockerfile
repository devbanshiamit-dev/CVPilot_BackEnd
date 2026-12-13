FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .

RUN dotnet restore "CVPilotAPI.csproj"
RUN dotnet build "CVPilotAPI.csproj" -c Release -o /app

FROM build AS publish
RUN dotnet publish "CVPilotAPI.csproj" -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=publish /app .
ENTRYPOINT ["dotnet", "CVPilotAPI.dll"]