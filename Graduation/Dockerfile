FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Graduation.sln ./
COPY Graduation/Graduation.csproj                   Graduation/
COPY Graduation.Application/Graduation.Application.csproj   Graduation.Application/
COPY Graduation.Domain/Graduation.Domain.csproj             Graduation.Domain/
COPY Graduation.Infrastructure/Graduation.Infrastructure.csproj  Graduation.Infrastructure/
RUN dotnet restore Graduation/Graduation.csproj

COPY Graduation/                   Graduation/
COPY Graduation.Application/       Graduation.Application/
COPY Graduation.Domain/            Graduation.Domain/
COPY Graduation.Infrastructure/    Graduation.Infrastructure/

RUN dotnet publish Graduation/Graduation.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080
VOLUME ["/data"]

ENTRYPOINT ["dotnet", "Graduation.dll"]
