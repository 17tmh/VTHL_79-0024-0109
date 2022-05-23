#!/bin/sh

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

