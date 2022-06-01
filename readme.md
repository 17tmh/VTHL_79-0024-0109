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












