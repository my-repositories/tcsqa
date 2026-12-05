.PHONY: run test clean format install

run:
	dotnet run --project tcsqa.sln

test:
	dotnet test tcsqa.sln

format:
	csharpier format .
	dotnet format style .

install:
	dotnet tool install -g csharpier
	dotnet tool install -g dotnet-format
	dotnet restore Src/Src.csproj
	dotnet restore Tests/Tests.csproj

clean:
	dotnet clean
	dotnet nuget locals all --clear
