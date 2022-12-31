FROM rabbitmq:3-management

ADD rabbitmq_start.sh /
RUN chmod +x /rabbitmq_start.sh

# Make sure that the script has correct lineendings inside the container
RUN apt update
RUN apt install -y dos2unix
RUN dos2unix /rabbitmq_start.sh

ENTRYPOINT [ "/rabbitmq_start.sh" ]