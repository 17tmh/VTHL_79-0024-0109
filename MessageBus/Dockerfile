FROM rabbitmq:3-management

ADD rabbitmq_init.sh /rabbitmq_init.sh
RUN chmod +x /rabbitmq_init.sh

# Make sure that the script has correct lineendings inside the container
RUN apt update
RUN apt install -y dos2unix
RUN dos2unix /rabbitmq_init.sh

ENTRYPOINT [ "/rabbitmq_init.sh" ]