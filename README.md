# VCON

## 2022-05-30 Testing on real machine

- Export docker image as tar-file: `docker save --output vcon_image.tar vcon_image`
- Import docker image as tar-file: `docker load --input vcon_image.tar`
- Overwrite hostname environment variable as part of docker run command:
  - `-e TRUMPF_MESSAGE_BUS_HMI_HOST=VHOST`
- Is this a problem for us (in production mode)? Not yes discussed: "PID 1 zombie issue"

## Todo

- Check the `Task List` in Visual Studio to find TODOs in the code
- Getting rid of the question marks "???" at startup
- Implement proper semantic versioning (1.2.3)
- Proper exception handling!!!
- A lot more...

## Open-source licenses

- NuGet packages
  - Autofac 6.2.0 (MIT License)
  - JsonSchema.Net 1.11.3 (MIT License)
  - RabbitMQ.Client 6.2.2 (dual-licensed under the Apache License v2 and the Mozilla Public License v2.0)
  - Serilog 2.10.0 (Apache License v2)
  - Serilog.Sinks.Async 1.5.0 (Apache License v2)
  - Serilog.Sinks.Console 4.0.0 (Apache License v2)












