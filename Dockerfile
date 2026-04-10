FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY ./Publish .

ENTRYPOINT ["dotnet", "Test-Api.dll"]