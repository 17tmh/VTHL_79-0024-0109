FROM mcr.microsoft.com/dotnet/runtime:6.0

RUN apt update
RUN apt install -y iputils-ping
RUN apt install -y iproute2

COPY bin/publish/ App/
WORKDIR /App

ENTRYPOINT ["dotnet", "Vcon.dll"]