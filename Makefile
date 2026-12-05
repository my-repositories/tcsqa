.PHONY: run test clean

run:
	dotnet run --project Src/Src.csproj

test:
	dotnet test Tests/Tests.csproj

clean:
	dotnet clean
	dotnet nuget locals all --clear
