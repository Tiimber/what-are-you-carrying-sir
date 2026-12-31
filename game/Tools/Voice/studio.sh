#!/bin/zsh
# Opens the voice studio, http://127.0.0.1:8770. With --make it makes every missing line without the page.
here="$(cd "$(dirname "$0")" && pwd)"
[ -x "$here/.venv/bin/python" ] || { echo "Run Tools/Voice/setup.sh first." >&2; exit 1; }
# Offline: the models are already here, and nothing about the recordings leaves this computer.
export PYTORCH_ENABLE_MPS_FALLBACK=1 TRANSFORMERS_VERBOSITY=error PYTHONWARNINGS=ignore HF_HUB_OFFLINE=1
exec "$here/.venv/bin/python" "$here/studio.py" "$@"
