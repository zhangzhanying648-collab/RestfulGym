# Stage 1: runtime basic image (.net 10 web api default port is 8080)
# pull official runtime basic image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
#switch user to be non-root user in docker, improve safty level in production environment
USER $APP_UID
#set default work dir in docker
WORKDIR /app
EXPOSE 8080

#Stage 2: sdk compile phase
#get .net sdk image (in compile stage, we use this more powerful sdk image)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
#define compile parameter
ARG BUILD_CONFIGURATION=Release
#set work dir in compile stage
WORKDIR /src

#copy project files and restore dependancies
# copy RestfulGym.csproj to /src
COPY ["RestfulGym.csproj","."]
#download dependant NuGet packages according to csproj file 
RUN dotnet restore "./RestfulGym.csproj"

#copy other source files and compile
#copy all remaining source files into docker
COPY . .
WORKDIR "/src/."
# run compile command with Release mode. output result to /app/build dir in docker
RUN dotnet build "./RestfulGym.csproj" -c $BUILD_CONFIGURATION -o /app/build

#Stage 3: publish phase
#publish based on build stage
FROM build AS publish
# declare build 

ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./RestfulGym.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

#Stage 4: finally generate compact runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet","RestfulGym.dll"]
