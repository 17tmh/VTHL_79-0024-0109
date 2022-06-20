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

MESSAGEBUS_IMAGE_NAME = 'messagebus_image'
MESSAGEBUG_CONTAINER_NAME = 'messagebus_container'

if __name__ == '__main__':
    client = docker.from_env()
    formatLen = 33

    try:
        client.images.get(MESSAGEBUS_IMAGE_NAME)
        print('Using existing image:'.ljust(formatLen) + MESSAGEBUS_IMAGE_NAME)
    except docker.errors.ImageNotFound:
        print('Building image first:'.ljust(formatLen) + MESSAGEBUS_IMAGE_NAME)
        client.images.build(path='.', tag=MESSAGEBUS_IMAGE_NAME, rm=True)

    try:
        container = client.containers.get(MESSAGEBUG_CONTAINER_NAME)
        print('Container is already running:'.ljust(formatLen) + MESSAGEBUG_CONTAINER_NAME)
    except docker.errors.NotFound:
        print('Running container:'.ljust(formatLen) + MESSAGEBUG_CONTAINER_NAME)
        p = {'5672/tcp': 5672, '15672/tcp': 15672}
        hn = 'messagebus_hostname'
        client.containers.run(MESSAGEBUS_IMAGE_NAME, auto_remove=True, detach=True, hostname=hn, ports=p, name=MESSAGEBUG_CONTAINER_NAME)

    print('Closing in 5 seconds...')
    time.sleep(5.)

