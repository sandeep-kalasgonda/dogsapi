# Use .NET 10 SDK for build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY DogsApi/DogsApi.csproj DogsApi/
RUN dotnet restore DogsApi/DogsApi.csproj

# Copy everything else and build
COPY DogsApi/ DogsApi/
WORKDIR /src/DogsApi
RUN dotnet build -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Expose port 80 for AWS (Elastic Beanstalk, App Runner, ECS)
EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "DogsApi.dll"]
