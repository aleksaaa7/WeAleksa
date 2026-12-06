FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Chat.Domain/Chat.Domain.csproj Chat.Domain/
COPY Chat.Application/Chat.Application.csproj Chat.Application/
COPY Chat.Infrastructure/Chat.Infrastructure.csproj Chat.Infrastructure/
COPY Chat.Api/Chat.Api.csproj Chat.Api/
RUN dotnet restore Chat.Api/Chat.Api.csproj
COPY . .
RUN dotnet publish Chat.Api/Chat.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Chat.Api.dll"]
