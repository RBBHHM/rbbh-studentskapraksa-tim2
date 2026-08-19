.PHONY: restore build test run-api run-web

restore:
	dotnet restore RBBH.TestAutomation.slnx
	cd src/Web && pnpm install

build:
	dotnet build RBBH.TestAutomation.slnx -c Release --no-restore
	cd src/Web && pnpm build

test:
	dotnet test RBBH.TestAutomation.slnx --no-restore
	cd src/Web && pnpm test

run-api:
	dotnet run --project src/Api/RBBH.TestAutomation.Api.csproj

run-web:
	cd src/Web && pnpm dev
