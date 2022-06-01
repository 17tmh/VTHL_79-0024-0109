#!/usr/bin/python3

import docker
import time

client = docker.from_env()

messagebusImageName = 'messagebus_image'
messagebusContainerName = 'messagebus_container'
formatLen = 33

try:
    image = client.images.get(messagebusImageName)
    print('Using existing image: '.ljust(formatLen) + messagebusImageName)
except docker.errors.ImageNotFound:
    print('Building image first: '.ljust(formatLen) + messagebusImageName)
    # docker build -t messagebus_image -f Dockerfile .
    image = client.images.build(path='.', tag=messagebusImageName, rm=True)[0]

try:
    container = client.containers.get(messagebusContainerName)
    print('Container is already running: '.ljust(formatLen) + messagebusContainerName)
except docker.errors.NotFound:
    print('Running container: '.ljust(formatLen) + messagebusContainerName)
    # docker run -d --rm --hostname messagebus_hostname -p 5672:5672 -p 15672:15672 --name messagebus_container messagebus_image
    p = {'5672/tcp': 5672, '15672/tcp': 15672}
    hn = 'messagebus_hostname'
    client.containers.run(image, auto_remove=True, detach=True, hostname=hn, ports=p, name=messagebusContainerName)

print('Closing in 5 seconds...')
time.sleep(5.)