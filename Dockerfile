FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /build
COPY ["src/Doacao.Worker/Doacao.Worker.csproj", "build/Doacao.Worker/"]
COPY ["src/Doacao.Application/Doacao.Application.csproj", "build/Doacao.Application/"]
COPY ["src/Doacao.Domain/Doacao.Domain.csproj", "build/Doacao.Domain/"]
COPY ["src/Doacao.Infra/Doacao.Infra.csproj", "build/Doacao.Infra/"]
COPY ["src/Doacao.Logger/Doacao.Logger.csproj", "build/Doacao.Logger/"]
COPY ["src/submodule/Ong.Shared/Ong.Shared.csproj", "build/submodule/Ong.Shared/"]
COPY . .
RUN dotnet restore "build/Doacao.Worker/Doacao.Worker.csproj"
WORKDIR "/build/src/Doacao.Worker"
RUN dotnet build "Doacao.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Doacao.Worker.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet",  "Doacao.Worker.dll"]