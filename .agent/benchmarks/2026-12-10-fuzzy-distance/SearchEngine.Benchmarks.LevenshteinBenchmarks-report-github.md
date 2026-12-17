```

BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Core2 Quad CPU Q6600 2.40GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 10.0.405
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v1
  .NET 10 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v1

Job=.NET 10  Runtime=.NET 10.0  

```
| Method              | Length | Scenario          | Mean           | Error         | StdDev        | Ratio | RatioSD | Allocated | Alloc Ratio |
|-------------------- |------- |------------------ |---------------:|--------------:|--------------:|------:|--------:|----------:|------------:|
| **FullDistance**        | **4**      | **Equal**             |      **13.753 ns** |     **0.0027 ns** |     **0.0024 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | Equal             |      13.748 ns |     0.0027 ns |     0.0023 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 4      | Equal             |      13.757 ns |     0.0031 ns |     0.0026 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 4      | Equal             |      13.740 ns |     0.0015 ns |     0.0014 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **4**      | **ReplaceOne**        |   **3,395.409 ns** |    **16.5898 ns** |    **15.5181 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | ReplaceOne        |   2,433.763 ns |    18.3272 ns |    17.1432 ns |  0.72 |    0.01 |         - |          NA |
| BoundedDistanceMax2 | 4      | ReplaceOne        |   3,431.543 ns |    10.9066 ns |    10.2020 ns |  1.01 |    0.01 |         - |          NA |
| BoundedDistanceMax3 | 4      | ReplaceOne        |   3,422.212 ns |    11.5734 ns |    10.8257 ns |  1.01 |    0.01 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **4**      | **InsertOne**         |   **4,592.959 ns** |    **19.4889 ns** |    **17.2764 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | InsertOne         |   3,287.190 ns |    12.9133 ns |    11.4473 ns |  0.72 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 4      | InsertOne         |   4,565.730 ns |    12.9727 ns |    10.1282 ns |  0.99 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 4      | InsertOne         |   4,590.011 ns |    13.6335 ns |    12.0857 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **4**      | **DeleteOne**         |   **2,396.471 ns** |    **11.4227 ns** |    **10.6848 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | DeleteOne         |   1,795.065 ns |     7.2413 ns |     6.7735 ns |  0.75 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 4      | DeleteOne         |   2,449.510 ns |    12.0132 ns |    11.2372 ns |  1.02 |    0.01 |         - |          NA |
| BoundedDistanceMax3 | 4      | DeleteOne         |   2,440.680 ns |     6.9255 ns |     6.4781 ns |  1.02 |    0.01 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **4**      | **TransposeNearEnd**  |   **3,308.882 ns** |     **7.2268 ns** |     **6.4063 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | TransposeNearEnd  |   2,313.241 ns |    16.4887 ns |    15.4236 ns |  0.70 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 4      | TransposeNearEnd  |   3,339.569 ns |    10.0857 ns |     9.4342 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 4      | TransposeNearEnd  |   3,341.478 ns |     9.9840 ns |     8.8506 ns |  1.01 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **4**      | **Different**         |   **4,128.668 ns** |    **30.8894 ns** |    **28.8939 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | Different         |     589.519 ns |     3.7972 ns |     3.1708 ns |  0.14 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 4      | Different         |   2,872.408 ns |    12.5643 ns |    11.7527 ns |  0.70 |    0.01 |         - |          NA |
| BoundedDistanceMax3 | 4      | Different         |   2,862.399 ns |    12.6343 ns |    11.2000 ns |  0.69 |    0.01 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **4**      | **LengthGapTooLarge** |   **8,244.116 ns** |    **19.0176 ns** |    **16.8586 ns** | **1.000** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 4      | LengthGapTooLarge |       8.727 ns |     0.0046 ns |     0.0038 ns | 0.001 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 4      | LengthGapTooLarge |       8.738 ns |     0.0043 ns |     0.0038 ns | 0.001 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 4      | LengthGapTooLarge |       8.710 ns |     0.0100 ns |     0.0088 ns | 0.001 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **Equal**             |      **15.884 ns** |     **0.0029 ns** |     **0.0027 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | Equal             |      15.780 ns |     0.0028 ns |     0.0025 ns |  0.99 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | Equal             |      22.009 ns |     0.4468 ns |     0.4179 ns |  1.39 |    0.03 |         - |          NA |
| BoundedDistanceMax3 | 8      | Equal             |      15.964 ns |     0.0018 ns |     0.0015 ns |  1.01 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **ReplaceOne**        |  **19,049.843 ns** |    **33.9998 ns** |    **31.8035 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | ReplaceOne        |  11,131.063 ns |    36.4926 ns |    34.1352 ns |  0.58 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | ReplaceOne        |  19,310.994 ns |    26.1328 ns |    24.4446 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 8      | ReplaceOne        |  19,084.149 ns |    47.0370 ns |    43.9984 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **InsertOne**         |  **22,107.524 ns** |    **34.1912 ns** |    **31.9825 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | InsertOne         |  15,894.870 ns |    42.0103 ns |    39.2965 ns |  0.72 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | InsertOne         |  22,284.194 ns |    45.6010 ns |    42.6552 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 8      | InsertOne         |  22,331.970 ns |    29.0783 ns |    27.1999 ns |  1.01 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **DeleteOne**         |  **16,134.995 ns** |    **40.5439 ns** |    **37.9248 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | DeleteOne         |   9,404.028 ns |    34.5571 ns |    32.3248 ns |  0.58 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | DeleteOne         |  16,529.997 ns |    28.5985 ns |    26.7510 ns |  1.02 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 8      | DeleteOne         |  16,428.715 ns |    34.6343 ns |    32.3970 ns |  1.02 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **TransposeNearEnd**  |  **19,332.172 ns** |    **41.7383 ns** |    **39.0421 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | TransposeNearEnd  |  19,618.349 ns |    30.5269 ns |    27.0613 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | TransposeNearEnd  |  19,630.567 ns |    52.6042 ns |    49.2060 ns |  1.02 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 8      | TransposeNearEnd  |  19,702.033 ns |    18.4521 ns |    17.2601 ns |  1.02 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **Different**         |  **19,940.432 ns** |    **32.9778 ns** |    **29.2340 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | Different         |     897.640 ns |     0.9384 ns |     0.8318 ns |  0.05 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | Different         |   3,518.510 ns |    12.7097 ns |    11.8887 ns |  0.18 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 8      | Different         |   3,737.874 ns |    17.7386 ns |    16.5927 ns |  0.19 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **8**      | **LengthGapTooLarge** |  **29,530.119 ns** |    **77.3278 ns** |    **72.3325 ns** | **1.000** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 8      | LengthGapTooLarge |       8.737 ns |     0.0048 ns |     0.0045 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 8      | LengthGapTooLarge |       8.728 ns |     0.0181 ns |     0.0169 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 8      | LengthGapTooLarge |       8.710 ns |     0.0043 ns |     0.0038 ns | 0.000 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **Equal**             |      **30.283 ns** |     **0.0052 ns** |     **0.0044 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | Equal             |      28.375 ns |     0.0427 ns |     0.0399 ns |  0.94 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | Equal             |      28.342 ns |     0.0036 ns |     0.0030 ns |  0.94 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | Equal             |      28.348 ns |     0.0039 ns |     0.0035 ns |  0.94 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **ReplaceOne**        |  **85,135.180 ns** |    **38.6680 ns** |    **36.1701 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | ReplaceOne        |  46,356.241 ns |    44.2635 ns |    41.4041 ns |  0.54 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | ReplaceOne        |  84,804.089 ns |    47.9744 ns |    44.8753 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | ReplaceOne        |  84,615.556 ns |    48.8558 ns |    43.3094 ns |  0.99 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **InsertOne**         |  **90,189.904 ns** |    **53.0928 ns** |    **47.0654 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | InsertOne         |  49,830.649 ns |    21.6340 ns |    20.2365 ns |  0.55 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | InsertOne         |  89,992.471 ns |    38.9938 ns |    36.4748 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | InsertOne         |  90,206.658 ns |    40.0045 ns |    35.4630 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **DeleteOne**         |  **79,491.211 ns** |    **65.1167 ns** |    **60.9102 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | DeleteOne         |  43,966.172 ns |    56.3606 ns |    52.7197 ns |  0.55 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | DeleteOne         |  79,894.680 ns |    38.3061 ns |    35.8315 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | DeleteOne         |  79,524.745 ns |    29.6447 ns |    27.7297 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **TransposeNearEnd**  |  **84,199.174 ns** |    **30.3543 ns** |    **26.9083 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | TransposeNearEnd  |  79,492.214 ns |    44.7397 ns |    39.6605 ns |  0.94 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | TransposeNearEnd  |  84,663.767 ns |    43.0745 ns |    38.1844 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | TransposeNearEnd  |  84,402.216 ns |    48.2089 ns |    45.0946 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **Different**         |  **85,449.826 ns** |    **46.6700 ns** |    **38.9716 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | Different         |   2,350.836 ns |     5.8785 ns |     5.4988 ns |  0.03 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | Different         |   7,438.842 ns |    47.9032 ns |    44.8086 ns |  0.09 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | Different         |  13,142.160 ns |    31.3109 ns |    26.1460 ns |  0.15 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **16**     | **LengthGapTooLarge** | **105,740.902 ns** |    **43.1749 ns** |    **40.3858 ns** | **1.000** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 16     | LengthGapTooLarge |       9.924 ns |     0.0011 ns |     0.0009 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 16     | LengthGapTooLarge |       8.736 ns |     0.0037 ns |     0.0031 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 16     | LengthGapTooLarge |       8.712 ns |     0.0067 ns |     0.0059 ns | 0.000 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **Equal**             |      **34.468 ns** |     **0.0075 ns** |     **0.0059 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | Equal             |      30.710 ns |     0.0116 ns |     0.0097 ns |  0.89 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | Equal             |      30.712 ns |     0.0103 ns |     0.0081 ns |  0.89 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | Equal             |      30.708 ns |     0.0088 ns |     0.0074 ns |  0.89 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **ReplaceOne**        | **333,210.622 ns** |   **121.4959 ns** |   **113.6474 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | ReplaceOne        | 175,597.859 ns |    42.2243 ns |    39.4967 ns |  0.53 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | ReplaceOne        | 331,897.863 ns |    61.7015 ns |    51.5235 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | ReplaceOne        | 334,111.803 ns | 1,268.6258 ns | 1,059.3600 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **InsertOne**         | **344,267.898 ns** |   **136.8793 ns** |   **128.0369 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | InsertOne         | 190,569.659 ns |    46.3536 ns |    43.3592 ns |  0.55 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | InsertOne         | 347,814.852 ns |    95.3779 ns |    79.6449 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | InsertOne         | 344,330.405 ns |   115.5770 ns |   102.4560 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **DeleteOne**         | **323,119.137 ns** |   **172.6567 ns** |   **161.5032 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | DeleteOne         | 167,594.046 ns |   132.3963 ns |   117.3659 ns |  0.52 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | DeleteOne         | 326,240.074 ns |    94.3551 ns |    83.6433 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | DeleteOne         | 319,828.037 ns |    55.4686 ns |    49.1714 ns |  0.99 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **TransposeNearEnd**  | **334,393.786 ns** |    **59.2424 ns** |    **46.2525 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | TransposeNearEnd  | 327,288.700 ns |   114.0087 ns |   106.6438 ns |  0.98 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | TransposeNearEnd  | 333,495.121 ns |    67.6109 ns |    63.2433 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | TransposeNearEnd  | 337,352.107 ns |    84.5948 ns |    79.1300 ns |  1.01 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **Different**         | **352,652.565 ns** |   **126.0015 ns** |    **98.3737 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | Different         |   4,658.085 ns |    23.3025 ns |    21.7972 ns |  0.01 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | Different         |  14,223.621 ns |    19.5123 ns |    18.2518 ns |  0.04 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | Different         |  14,100.064 ns |    22.4173 ns |    20.9691 ns |  0.04 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **32**     | **LengthGapTooLarge** | **377,493.919 ns** |    **85.2820 ns** |    **79.7728 ns** | **1.000** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 32     | LengthGapTooLarge |       8.713 ns |     0.0057 ns |     0.0053 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 32     | LengthGapTooLarge |       8.714 ns |     0.0077 ns |     0.0069 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 32     | LengthGapTooLarge |       8.742 ns |     0.0045 ns |     0.0042 ns | 0.000 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **Equal**             |      **55.295 ns** |     **0.2905 ns** |     **0.2717 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | Equal             |      49.252 ns |     0.1622 ns |     0.1518 ns |  0.89 |    0.01 |         - |          NA |
| BoundedDistanceMax2 | 48     | Equal             |      49.618 ns |     0.0032 ns |     0.0025 ns |  0.90 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | Equal             |      44.881 ns |     0.0190 ns |     0.0148 ns |  0.81 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **ReplaceOne**        | **751,465.778 ns** |   **166.5763 ns** |   **139.0987 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | ReplaceOne        | 386,685.460 ns |    61.4546 ns |    57.4846 ns |  0.51 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 48     | ReplaceOne        | 750,746.523 ns |   164.9020 ns |   146.1813 ns |  1.00 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | ReplaceOne        | 754,083.215 ns |   202.8702 ns |   189.7649 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **InsertOne**         | **785,204.401 ns** | **3,265.8154 ns** | **3,054.8457 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | InsertOne         | 416,526.090 ns |   135.0766 ns |   119.7419 ns |  0.53 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 48     | InsertOne         | 770,762.168 ns |   193.5418 ns |   171.5698 ns |  0.98 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | InsertOne         | 776,414.141 ns |   134.5930 ns |   119.3131 ns |  0.99 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **DeleteOne**         | **748,604.116 ns** |   **171.8990 ns** |   **143.5434 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | DeleteOne         | 377,016.095 ns |    96.4909 ns |    90.2576 ns |  0.50 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 48     | DeleteOne         | 734,415.595 ns |   150.2508 ns |   133.1934 ns |  0.98 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | DeleteOne         | 746,814.799 ns |   186.7301 ns |   174.6675 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **TransposeNearEnd**  | **756,276.999 ns** |   **204.9549 ns** |   **191.7149 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | TransposeNearEnd  | 750,973.592 ns |   169.1218 ns |   158.1966 ns |  0.99 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 48     | TransposeNearEnd  | 767,178.969 ns |   206.4359 ns |   193.1003 ns |  1.01 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | TransposeNearEnd  | 755,174.412 ns |   123.8061 ns |   115.8083 ns |  1.00 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **Different**         | **766,126.935 ns** |   **241.3748 ns** |   **225.7821 ns** | **1.000** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | Different         |   6,500.568 ns |    18.9599 ns |    16.8075 ns | 0.008 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 48     | Different         |  21,689.865 ns |    45.1991 ns |    40.0678 ns | 0.028 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | Different         |  35,124.880 ns |   112.9158 ns |   105.6215 ns | 0.046 |    0.00 |         - |          NA |
|                     |        |                   |                |               |               |       |         |           |             |
| **FullDistance**        | **48**     | **LengthGapTooLarge** | **813,454.256 ns** |   **280.0079 ns** |   **218.6117 ns** | **1.000** |    **0.00** |         **-** |          **NA** |
| BoundedDistanceMax1 | 48     | LengthGapTooLarge |       8.741 ns |     0.0127 ns |     0.0113 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax2 | 48     | LengthGapTooLarge |       8.711 ns |     0.0180 ns |     0.0168 ns | 0.000 |    0.00 |         - |          NA |
| BoundedDistanceMax3 | 48     | LengthGapTooLarge |       8.712 ns |     0.0043 ns |     0.0036 ns | 0.000 |    0.00 |         - |          NA |
