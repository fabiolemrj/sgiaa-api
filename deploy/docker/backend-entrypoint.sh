#!/bin/sh
set -e

if [ "$#" -gt 0 ]; then
  exec "$@"
fi

exec dotnet SGIAA.Api.dll --urls "http://+:${PORT:-8080}"
