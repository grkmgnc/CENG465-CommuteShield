FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/CommuteShield.Domain/CommuteShield.Domain.csproj src/CommuteShield.Domain/
COPY src/CommuteShield.Application/CommuteShield.Application.csproj src/CommuteShield.Application/
COPY src/CommuteShield.Infrastructure/CommuteShield.Infrastructure.csproj src/CommuteShield.Infrastructure/
COPY src/CommuteShield.Poller/CommuteShield.Poller.csproj src/CommuteShield.Poller/
RUN dotnet restore src/CommuteShield.Poller/CommuteShield.Poller.csproj
COPY src/ src/
RUN dotnet publish src/CommuteShield.Poller/CommuteShield.Poller.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CommuteShield.Poller.dll"]
