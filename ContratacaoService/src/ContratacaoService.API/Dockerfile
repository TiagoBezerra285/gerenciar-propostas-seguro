FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ContratacaoService.API/ContratacaoService.API.csproj", "ContratacaoService.API/"]
COPY ["ContratacaoService.Application/ContratacaoService.Application.csproj", "ContratacaoService.Application/"]
COPY ["ContratacaoService.Domain/ContratacaoService.Domain.csproj", "ContratacaoService.Domain/"]
COPY ["ContratacaoService.Infrastructure/ContratacaoService.Infrastructure.csproj", "ContratacaoService.Infrastructure/"]

RUN dotnet restore "ContratacaoService.API/ContratacaoService.API.csproj"
COPY . .
WORKDIR "/src/ContratacaoService.API"
RUN dotnet build "ContratacaoService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ContratacaoService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ContratacaoService.API.dll"]

