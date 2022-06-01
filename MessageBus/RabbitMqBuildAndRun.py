#!/usr/bin/python3

import docker
import time

'''
Build messagebus_image if it does not exist:
Docker-CLI:
docker build -t messagebus_image -f Dockerfile .

Run messagebus_container if it is not running already.
Docker-CLI:
docker run -d --rm --hostname messagebus_hostname -p 5672:5672 -p 15672:15672 --name messagebus_container messagebus_image
'''

def messagebusImageName():
    return 'messagebus_image'

def messagebusContainerName():
    return 'messagebus_container'


if __name__ == '__main__':
    client = docker.from_env()
    formatLen = 33

    try:
        client.images.get(messagebusImageName())
        print('Using existing image:'.ljust(formatLen) + messagebusImageName())
    except docker.errors.ImageNotFound:
        print('Building image first:'.ljust(formatLen) + messagebusImageName())
        client.images.build(path='.', tag=messagebusImageName(), rm=True)

    try:
        container = client.containers.get(messagebusContainerName())
        print('Container is already running:'.ljust(formatLen) + messagebusContainerName())
    except docker.errors.NotFound:
        print('Running container:'.ljust(formatLen) + messagebusContainerName())
        p = {'5672/tcp': 5672, '15672/tcp': 15672}
        hn = 'messagebus_hostname'
        client.containers.run(messagebusImageName(), auto_remove=True, detach=True, hostname=hn, ports=p, name=messagebusContainerName())

    print('Closing in 5 seconds...')
    time.sleep(5.)

