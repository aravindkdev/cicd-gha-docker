FROM postgres:16.16-alpine3.25

# Keep the upstream initialization and use Alpine's privilege-drop helper.
RUN grep -Fq 'exec gosu postgres' /usr/local/bin/docker-entrypoint.sh \
    && apk add --no-cache su-exec \
    && sed -i 's/exec gosu postgres/exec su-exec postgres/' /usr/local/bin/docker-entrypoint.sh \
    && rm /usr/local/bin/gosu
