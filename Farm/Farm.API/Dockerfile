# «·„—Õ·… 1: «·»‰«¡
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# ‰”Œ „·›«  «·„‘«—Ì⁄ (csproj) ›ﬁÿ √Ê·« ·«” €·«· «·‹ caching ›Ì Docker
COPY ["Farm.API/Farm.API.csproj", "Farm.API/"]
COPY ["Farm.App/Farm.App.csproj", "Farm.App/"]
COPY ["Farm.Domain/Farm.Domain.csproj", "Farm.Domain/"]
COPY ["Farm.Infrastructure/Farm.Infrastructure.csproj", "Farm.Infrastructure/"]

# «” ⁄«œ… «·Õ“„ (Restore)
RUN dotnet restore "Farm.API/Farm.API.csproj"

# ‰”Œ »«ﬁÌ «·„·›«  Ê»‰«¡ «·„‘—Ê⁄
COPY . .
WORKDIR "/src/Farm.API"
RUN dotnet publish "Farm.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# «·„—Õ·… 2: «· ‘€Ì· (’Ê—… Œ›Ì›…)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

#  ⁄ÌÌ‰ «·„‰›– «·«› —«÷Ì œ«Œ· «·Õ«ÊÌ…
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# √„— «· ‘€Ì·
ENTRYPOINT ["dotnet", "Farm.API.dll"]