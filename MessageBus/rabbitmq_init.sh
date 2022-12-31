#!/bin/sh

# This script is used as ENTRYPOINT for the docker container.
# The script starts up the rabbitmq-server. After it is running
# (checked by pid file; the & makes the first command run in the
# background), the script adds a dedicated virtual host and three
# users, that have permission to access the vhost. 

echo "Starting with rabbitmq_init.sh"

( rabbitmqctl wait --timeout 30 $RABBITMQ_PID_FILE ; \
rabbitmqctl add_vhost $VOITH_VHOST
rabbitmqctl add_user $VCON_USER $VCON_PASS ; \
rabbitmqctl add_user $VCONCLIENT_USER $VCONCLIENT_PASS ; \
rabbitmqctl add_user $VCONLISTENER_USER $VCONLISTENER_PASS ; \
rabbitmqctl set_permissions -p $VOITH_VHOST $VCON_USER  ".*" ".*" ".*" ; \
rabbitmqctl set_permissions -p $VOITH_VHOST $VCONCLIENT_USER  ".*" ".*" ".*" ; \
rabbitmqctl set_permissions -p $VOITH_VHOST $VCONLISTENER_USER  ".*" ".*" ".*" ; \
echo "Initialization done" ) &

rabbitmq-server

