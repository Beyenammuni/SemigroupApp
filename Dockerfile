FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["src/SemigroupApp.Api/SemigroupApp.Api.csproj", "src/SemigroupApp.Api/"]
COPY ["src/SemigroupApp.Application/SemigroupApp.Application.csproj", "src/SemigroupApp.Application/"]
COPY ["src/SemigroupApp.Domain/SemigroupApp.Domain.csproj", "src/SemigroupApp.Domain/"]
COPY ["src/SemigroupApp.Infrastructure/SemigroupApp.Infrastructure.csproj", "src/SemigroupApp.Infrastructure/"]

RUN dotnet restore "src/SemigroupApp.Api/SemigroupApp.Api.csproj"

COPY . .

WORKDIR "/src/src/SemigroupApp.Api"

RUN dotnet publish "SemigroupApp.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SemigroupApp.Api.dll"]