#!/bin/zsh
# Installs what the voice studio needs, on this Mac only. Safe to run again: what is already there is kept.
#   Tools/Voice/.venv       Python with Chatterbox (speaks) and Whisper (listens), about 1.3 GB
#   ~/.cache/huggingface    their models, about 5 GB, shared with other projects
#   private/speakers        twenty seconds each of the voices that lines are converted to
#   Homebrew                uv, ffmpeg and rubberband
set -e
cd "$(dirname "$0")"
command -v brew >/dev/null || { echo "Homebrew is needed: https://brew.sh" >&2; exit 1; }
for tool in uv ffmpeg rubberband; do command -v $tool >/dev/null || brew install $tool; done
[ -x .venv/bin/python ] || uv venv -q -p 3.11 .venv
# setuptools < 81: the watermarker in Chatterbox still imports pkg_resources.
uv pip install -q -p .venv/bin/python chatterbox-tts==0.1.7 mlx-whisper==0.4.3 soundfile "setuptools<81"
PYTORCH_ENABLE_MPS_FALLBACK=1 TRANSFORMERS_VERBOSITY=error PYTHONWARNINGS=ignore .venv/bin/python - <<'EOF'
from huggingface_hub import snapshot_download
from chatterbox.mtl_tts import ChatterboxMultilingualTTS
ChatterboxMultilingualTTS.from_pretrained(device="cpu")
snapshot_download("mlx-community/whisper-large-v3-turbo")
EOF
.venv/bin/python speakers.py
echo "Ready. Start it with Tools/Voice/studio.sh"
