# Stage 1 - Build
# (Full SDK Image - incl compilers, tools needed to build, but won't ship this)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file & restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy the rest of the source code
COPY . .

# Publish app
RUN dotnet publish -c Release -o /app/publish

# Stage 2 - Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copy the published output from the build stage
COPY --from=build /app/publish .

# Render listens on port 10000 by default
# ASP.NET Core should listen on that port
ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

# The command that runs when the container starts
ENTRYPOINT [ "dotnet", "dawalens.dll" ]
