FROM mcr.microsoft.com/dotnet/runtime:6.0

RUN apt update
RUN apt install -y iputils-ping
RUN apt install -y iproute2
RUN apt install -y python3
RUN apt install -y dos2unix

COPY GetLicenseInformation.py LicenseInfo/
RUN dos2unix /LicenseInfo/GetLicenseInformation.py
RUN chmod +x /LicenseInfo/GetLicenseInformation.py

COPY bin/publish/ App/
WORKDIR /App

ENTRYPOINT ["dotnet", "Vcon.dll"]