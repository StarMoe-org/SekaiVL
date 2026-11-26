@echo off
rem Builds vltex.dll. Run in a "x64 Native Tools" prompt with the two sources checked out next to this file:
rem   git clone -b 5.3.0 https://github.com/ARM-software/astc-encoder.git astcenc
rem   git clone https://github.com/richgel999/bc7enc.git
setlocal enabledelayedexpansion
set SRC=
for %%f in (astcenc\Source\astcenc_*.cpp) do set SRC=!SRC! %%f
cl /nologo /c /O2 /MT /Ibc7enc bc7enc\bc7enc.c /Fobc7enc.obj || exit /b 1
cl /nologo /LD /O2 /MT /EHsc /std:c++17 /DASTCENC_SSE=41 /DASTCENC_AVX=0 /DASTCENC_POPCNT=1 /DASTCENC_F16C=0 /DASTCENC_NEON=0 /DASTCENC_SVE=0 /DASTCENC_DECOMPRESS_ONLY /DNDEBUG /Iastcenc\Source /Ibc7enc vltex.cpp !SRC! bc7enc.obj /Fe:vltex.dll /link /NOIMPLIB || exit /b 1
copy /y vltex.dll ..\..\Assets\Plugins\x86_64\vltex.dll
