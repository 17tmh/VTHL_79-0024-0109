FROM mcr.microsoft.com/dotnet/runtime:6.0

RUN apt update
RUN apt install -y iputils-ping
RUN apt install -y iproute2

COPY bin/publish/ App/
WORKDIR /App

ENV TRUMPF_MESSAGE_BUS_HMI_HOST="host.docker.internal"

ENTRYPOINT ["dotnet", "Vcon.dll"]