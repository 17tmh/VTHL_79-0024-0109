#!/usr/bin/python3

import docker
import time
import RabbitMqBuildAndRun
'''
Docker-CLI:
docker stop messagebus_container
'''

client = docker.from_env()
formatLen = 22

try:
    container = client.containers.get(RabbitMqBuildAndRun.MESSAGEBUG_CONTAINER_NAME)
    print('Stopping container:'.ljust(formatLen) + RabbitMqBuildAndRun.MESSAGEBUG_CONTAINER_NAME)
    container.stop()
    print('Done!')
except docker.errors.NotFound:
    print('Container not found:'.ljust(formatLen) + RabbitMqBuildAndRun.MESSAGEBUG_CONTAINER_NAME)

print('Closing in 2 seconds...')
time.sleep(2.)


