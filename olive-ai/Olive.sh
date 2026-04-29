olive auto-opt \
  --model_name_or_path google/gemma-2-2b-it \
  --trust_remote_code \
  --output_path models/gemma \
  --device cpu \
  --provider CPUExecutionProvider \
  --use_ort_genai \
  --use_model_builder \
  --precision int4 \
  --log_level 1