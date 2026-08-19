FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Api/RBBH.TestAutomation.Api.csproj Api/
COPY src/Core/RBBH.TestAutomation.Core.csproj Core/
RUN dotnet restore Api/RBBH.TestAutomation.Api.csproj
COPY src/Api/ Api/
COPY src/Core/ Core/
RUN dotnet publish Api/RBBH.TestAutomation.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN chgrp -R 0 /app && chmod -R g=u /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "RBBH.TestAutomation.Api.dll"]
