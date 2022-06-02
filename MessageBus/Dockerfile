FROM rabbitmq:3-management

ENV VOITH_VHOST Voith.VHost
ENV VCON_USER vcon_user
ENV VCON_PASS vcon_pw
ENV VCONCLIENT_USER vconclient_user
ENV VCONCLIENT_PASS vconclient_pw
ENV VCONLISTENER_USER vconlistener_user
ENV VCONLISTENER_PASS vconlistener_pw

ENV RABBITMQ_PID_FILE /var/lib/rabbitmq/mnesia/rabbitmq.pid

ADD StartScript/rabbitmq_init.sh /rabbitmq_init.sh
RUN chmod +x /rabbitmq_init.sh

# Make sure that the script has correct lineendings inside the container
RUN apt update
RUN apt install -y dos2unix
RUN dos2unix /rabbitmq_init.sh

ENTRYPOINT [ "/rabbitmq_init.sh" ]