FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY TaskManagement.Api/TaskManagement.Api.csproj TaskManagement.Api/
RUN dotnet restore TaskManagement.Api/TaskManagement.Api.csproj

COPY TaskManagement.Api/ TaskManagement.Api/
RUN dotnet publish TaskManagement.Api/TaskManagement.Api.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__Default="Data Source=/app/data/tasks.db"

RUN mkdir -p /app/data
VOLUME ["/app/data"]

EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskManagement.Api.dll"]
