#!/usr/bin/python3

import docker
import time
from RabbitMqBuildAndRun import messagebusContainerName as containerName

'''
Docker-CLI:
docker stop messagebus_container
'''

client = docker.from_env()
formatLen = 22

try:
    container = client.containers.get(containerName())
    print('Stopping container:'.ljust(formatLen) + containerName())
    container.stop()
    print('Done!')
except docker.errors.NotFound:
    print('Container not found:'.ljust(formatLen) + containerName())

print('Closing in 2 seconds...')
time.sleep(2.)


