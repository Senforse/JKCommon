
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\common.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\operate.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\publish.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\sys.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\sys_config.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\run_config.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\package.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\record.proto
protoc -I=%cd% --csharp_out=%cd%\..\Build\ %cd%\stat.proto

pause