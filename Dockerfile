FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

COPY ["CallTranscriber.API/CallTranscriber.API.csproj", "CallTranscriber.API/"]
RUN dotnet restore "CallTranscriber.API/CallTranscriber.API.csproj"

COPY . .
RUN dotnet build "CallTranscriber.API/CallTranscriber.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CallTranscriber.API/CallTranscriber.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "CallTranscriber.API.dll"]
