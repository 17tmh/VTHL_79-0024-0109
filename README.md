# 79-0024-0109 VCON

## Tech Stack
- C#
- .NET 6
- JSON
- Docker
- RabbitMQ

## 2022-12-19
- Tested VCON with P0235 based on the same hardware as HS4-TC-NEO (Firmware = ???)
- P0235 is able to handle one req-res cycle per 1ms
- That is faster than HS4-TC-NEO, which (as far as I remember) took about 3ms for a req-res cycle 

## Todo
- Check the `Task List` in Visual Studio to find TODOs in the code
- Proper exception handling!!!
- Is the *PID 1 zombie issue* a problem for us (in production mode)? 
- A lot more...

## 2022-05-30 Tests with Trumpf on a real machine
- Import docker image as tar-file: `docker load --input vcon_image.tar`
- Run container with `-e TRUMPF_MESSAGE_BUS_HMI_HOST=VHOST` and a arbitrary path-argument for storing tmf-files
- Note: Due to the used virtual machine (Linux) running Docker (no use of Docker desktop as in our development environment), it was not (yet) possible to map the path (in the VM file system) to the host (in the Winin file system).

## How to use
- This repo contains three components:
  - VCON 
  - VCON-Client 
  - VCON-Listener
- Use the scripts `publish.ps1` in the respective directories to build the applications
- RabbitMQ (also called *MessageBus* here) is used for communication between those components
  - RabbitMQ is most easily used with Docker
  - The necessary RabbitMQ configuration (vHost, users, passwords) can be extracted from the files in the directory `MessageBus`
  - Execute `RabbitMqBuildAndRun.py` to start RabbitMQ
  - Execute `RabbitMqStop.py` to stop RabbitMQ
- VCON-Client and VCON-Listener are Windows executables with a GUI-Interface
- VCON itself is a platform independent (Windows *or* Docker) command line application
  - Starting VCON
    - VCON expects *exactly one* command line argument, namely the path for storing measurement files (tmf)
    - VCON expects that the environment variable `TRUMPF_MESSAGE_BUS_HMI_HOST` is set to the RabbitMQ host name
    - Example from docker dev environment (docker-desktop):
	```powershell
	docker run --rm --name vcon_container -e TRUMPF_MESSAGE_BUS_HMI_HOST=host.docker.internal -v $env:USERPROFILE\VconMeasurements:/VconMeasurements vcon_image /VconMeasurements
	```
  - VCON expects that the HS4 controller (external hardware) is reachable under ip address `172.29.108.41`

## Open-source licenses

- https://github.com/microsoft/containerregistry/blob/main/legal/Container-Images-Legal-Notice.md
- https://github.com/microsoft/containerregistry/blob/main/legal/Linux-Legal-Metadata.md
  - Write (python) script to automatically gather the information for debian (dpkg)
    - List all packages + versions `dpkg-query -l`
    - Get license information file (here for `apt`) `dpkg -L apt | grep copyright`
- From https://github.com/dotnet/dotnet-docker/blob/main/documentation/image-artifact-details.md
  - `docker run --rm mcr.microsoft.com/dotnet/runtime:6.0 cat ./usr/share/dotnet/LICENSE.txt > dotnet_license.txt`
  - `docker run --rm mcr.microsoft.com/dotnet/runtime:6.0 cat ./usr/share/dotnet/ThirdPartyNotices.txt > dotnet_3rdparty_license.txt`

- NuGet packages
  - Autofac 6.2.0 (MIT License)
  - JsonSchema.Net 1.11.3 (MIT License)
  - RabbitMQ.Client 6.2.2 (dual-licensed under the Apache License v2 and the Mozilla Public License v2.0)
  - Serilog 2.10.0 (Apache License v2)
  - Serilog.Sinks.Async 1.5.0 (Apache License v2)
  - Serilog.Sinks.Console 4.0.0 (Apache License v2)












