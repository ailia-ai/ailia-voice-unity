# ailia Voice Unity Package

!! CAUTION !!
“ailia” IS NOT OPEN SOURCE SOFTWARE (OSS).
As long as user complies with the conditions stated in [License Document](https://ailia.ai/license/), user may use the Software for free of charge, but the Software is basically paid software.

## About ailia Voice

ailia AI Voice is a library for speech synthesis using AI. It provides APIs for C\# for Unity and for C for native applications. By using ailia AI Voice, it is possible to easily implement AI-based speech synthesis in applications.

ailia AI Voice can perform speech synthesis offline, only on edge devices, without the need for cloud connectivity. It also supports the latest GPT-SoVITS and Qwen3-TTS, enabling speech synthesis in any voice timbre.

## Dependencies

Add the following packages with the Unity Package Manager (Add package from git URL).

- ailia SDK : https://github.com/ailia-ai/ailia-sdk-unity.git (1.7.0 or later for Qwen3-TTS)
- ailia Audio : https://github.com/ailia-ai/ailia-audio-unity.git
- ailia Tokenizer : https://github.com/ailia-ai/ailia-tokenizer-unity.git (1.7.0 or later)

ailia Tokenizer is required on every platform, even when Qwen3-TTS is not used. On iOS and WebGL the native functions are linked statically, so building without ailia Tokenizer fails with undefined symbols such as `_ailiaTokenizerCreate`.

## API specification

https://github.com/ailia-ai/ailia-sdk

