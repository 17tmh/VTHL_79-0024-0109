FROM mcr.microsoft.com/dotnet/runtime:6.0
COPY bin/publish/ App/
WORKDIR /App
ENTRYPOINT ["dotnet", "Vcon.dll"]