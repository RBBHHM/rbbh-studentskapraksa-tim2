FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/GIT.TransactionIdempotency/GIT.TransactionIdempotency.csproj GIT.TransactionIdempotency/
RUN dotnet restore GIT.TransactionIdempotency/GIT.TransactionIdempotency.csproj
COPY src/GIT.TransactionIdempotency/ GIT.TransactionIdempotency/
RUN dotnet publish GIT.TransactionIdempotency/GIT.TransactionIdempotency.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN chgrp -R 0 /app && chmod -R g=u /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "GIT.TransactionIdempotency.dll"]
