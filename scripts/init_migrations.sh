#!/usr/bin/env bash
# Copyright (c) Microsoft Corporation.
# SPDX-License-Identifier: MIT
#
# init_migrations.sh
# Creates the initial EF Core migration and applies it to the Postgres database.

set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT="${REPO_ROOT}/src/DevMesh.Src.DataEngine"

main() {
  local migrations_dir="${PROJECT}/Migrations"

  if [[ -d "${migrations_dir}" ]]; then
    echo "Removing existing migrations at ${migrations_dir}..."
    rm -rf "${migrations_dir}"
  fi

  dotnet ef migrations add InitialCreate --project "${PROJECT}"
  dotnet ef database update --project "${PROJECT}"
}

main "$@"
