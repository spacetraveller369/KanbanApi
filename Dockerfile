FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["KanbanApi.csproj", "./"]
RUN dotnet restore "KanbanApi.csproj"
COPY . .
RUN dotnet build "KanbanApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "KanbanApi.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KanbanApi.dll"]