# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# Base image for running the app
ARG APP_UID=0

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5001
EXPOSE 5133

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj and restore
#COPY cardano-ws-main.csproj ./

COPY Cardano-ws-main/ Cardano-ws-main/
COPY CtlDialogsCustomers/ CtlDialogsCustomers/
COPY CtlThermokeyDataIII/ CtlThermokeyDataIII/
COPY CtlThermokeyCondensers/ CtlThermokeyCondensers/
COPY FanNoiseMachine/ FanNoiseMachine/
COPY AdjustmentDialogs/ AdjustmentDialogs/
RUN dotnet restore "Cardano-ws-main/Cardano-ws-main.csproj"

# Copy all other files and build
COPY . .
WORKDIR "/src/Cardano-ws-main"
RUN dotnet build "Cardano-ws-main.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Cardano-ws-main.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime stage
FROM base AS final
WORKDIR /app

# Ensure root user so chown doesn't fail
USER root

COPY --from=publish /app/publish .

# ✅ Include runtime resources (e.g. Excel files)
COPY CtlDialogsCustomers/CustomerDialogFarPointLanguage.xlsx /app/

#Enable to access excel file.
RUN chown app:app /app/CustomerDialogFarPointLanguage.xlsx

# Switch back to non-root user
USER app

ENTRYPOINT ["dotnet", "Cardano-ws-main.dll"]
