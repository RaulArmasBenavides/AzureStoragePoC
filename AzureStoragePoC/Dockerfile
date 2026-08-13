FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AzureStoragePoC.csproj", "./"]
RUN dotnet restore "AzureStoragePoC.csproj"

COPY . .
RUN dotnet build "AzureStoragePoC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AzureStoragePoC.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AzureStoragePoC.dll"]
